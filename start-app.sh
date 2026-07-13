#!/usr/bin/env bash
# Starts the Origin application via .NET Aspire, after verifying prerequisites:
#   1. .NET SDK is installed.
#   2. A container runtime (Docker or Podman) is installed and running - starting it if it
#      isn't - since .NET Aspire needs one to provision the Postgres container.
#   3. 'dotnet ef' tool is installed.
#   4. No pending EF Core model changes (entity changes with no matching migration - the
#      most common reason "the app starts fine but every API call throws"). If found, offers
#      to scaffold a new migration before continuing.
#   5. Runs 'dotnet run --project aspire/Origin.AppHost'.
set -uo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
INFRA_PROJECT="$REPO_ROOT/src/Origin.Infrastructure"
STARTUP_PROJECT="$REPO_ROOT/src/Origin.API"
APPHOST_PROJECT="$REPO_ROOT/aspire/Origin.AppHost"
MIGRATIONS_OUTPUT_DIR="Persistence/Migrations"
CONTAINER_START_TIMEOUT_SECONDS=90
POLL_INTERVAL_SECONDS=3

# shellcheck source=./scripts-common.sh
source "$REPO_ROOT/scripts-common.sh"

# --- 1. .NET SDK -------------------------------------------------------------

assert_dotnet_installed

# --- 2. Container runtime (Docker or Podman) ----------------------------------

get_container_tool() {
    if command -v docker >/dev/null 2>&1; then
        echo "docker"
    elif command -v podman >/dev/null 2>&1; then
        echo "podman"
    fi
}

container_tool_running() {
    "$1" info >/dev/null 2>&1
}

start_container_tool() {
    local tool="$1"
    echo "$tool does not appear to be running. Attempting to start it..."

    if [[ "$tool" == "docker" ]]; then
        if command -v systemctl >/dev/null 2>&1; then
            echo "Trying 'sudo systemctl start docker' (may prompt for your password)..."
            sudo systemctl start docker
        elif [[ "$(uname)" == "Darwin" ]]; then
            open -a Docker
        else
            echo "Could not determine how to start Docker automatically - please start it yourself." >&2
        fi
    else
        if [[ "$(uname)" == "Darwin" ]]; then
            podman machine start
        elif command -v systemctl >/dev/null 2>&1; then
            echo "Trying 'sudo systemctl start podman.socket' (may prompt for your password)..."
            sudo systemctl start podman.socket
        else
            echo "Could not determine how to start Podman automatically - please start it yourself." >&2
        fi
    fi
}

CONTAINER_TOOL="$(get_container_tool)"
if [[ -z "$CONTAINER_TOOL" ]]; then
    echo "No container runtime (Docker or Podman) was found on your PATH." >&2
    echo "Origin uses .NET Aspire, which needs one to provision the Postgres container." >&2
    echo "Install Docker: https://docs.docker.com/engine/install/" >&2
    echo "or Podman: https://podman.io/docs/installation" >&2
    exit 1
fi

echo "Using container runtime: $CONTAINER_TOOL"

if ! container_tool_running "$CONTAINER_TOOL"; then
    start_container_tool "$CONTAINER_TOOL"

    elapsed=0
    while ! container_tool_running "$CONTAINER_TOOL" && [[ "$elapsed" -lt "$CONTAINER_START_TIMEOUT_SECONDS" ]]; do
        sleep "$POLL_INTERVAL_SECONDS"
        elapsed=$((elapsed + POLL_INTERVAL_SECONDS))
        echo "Waiting for $CONTAINER_TOOL to start... (${elapsed}s)"
    done

    if ! container_tool_running "$CONTAINER_TOOL"; then
        echo "$CONTAINER_TOOL did not start within ${CONTAINER_START_TIMEOUT_SECONDS}s." >&2
        echo "Start it manually, then re-run this script." >&2
        exit 1
    fi
fi

echo "$CONTAINER_TOOL is running."

# --- 3. dotnet ef tool ---------------------------------------------------------

assert_dotnet_ef_installed

# --- 4. Pending model changes ---------------------------------------------------

echo "Checking for pending EF Core model changes..."
if dotnet ef migrations has-pending-model-changes --project "$INFRA_PROJECT" --startup-project "$STARTUP_PROJECT" >/dev/null 2>&1; then
    HAS_PENDING_CHANGES=false
else
    HAS_PENDING_CHANGES=true
fi

if [[ "$HAS_PENDING_CHANGES" == true ]]; then
    echo ""
    echo "Pending model changes detected: your Domain entities have changed since the last"
    echo "migration was added. Running the app now would start fine but fail on the first"
    echo "API call that touches the changed table(s)."
    read -r -p "Add a new migration now? (y/N) " ANSWER

    if [[ "$ANSWER" =~ ^[Yy]$ ]]; then
        read -r -p "Enter migration name: " MIGRATION_NAME
        while ! is_valid_migration_name "$MIGRATION_NAME"; do
            echo "Invalid migration name. Must start with a letter and contain only letters, digits, and underscores (no spaces)." >&2
            read -r -p "Enter migration name: " MIGRATION_NAME
        done

        echo "Adding migration '$MIGRATION_NAME'..."
        if ! dotnet ef migrations add "$MIGRATION_NAME" \
            --project "$INFRA_PROJECT" \
            --startup-project "$STARTUP_PROJECT" \
            --output-dir "$MIGRATIONS_OUTPUT_DIR"; then
            echo "Failed to add migration. Stopping." >&2
            exit 1
        fi

        echo "Migration '$MIGRATION_NAME' added."
    else
        echo "Stopping without adding a migration - the app was not started." >&2
        exit 1
    fi
fi

# --- 5. Run the app --------------------------------------------------------------

echo "Starting Origin via .NET Aspire..."
exec dotnet run --project "$APPHOST_PROJECT"
