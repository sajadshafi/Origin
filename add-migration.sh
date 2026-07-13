#!/usr/bin/env bash
# Adds a new EF Core migration for Origin.Infrastructure.
#
# Usage:
#   ./add-migration.sh [MigrationName]
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
INFRA_PROJECT="$REPO_ROOT/src/Origin.Infrastructure"
STARTUP_PROJECT="$REPO_ROOT/src/Origin.API"
MIGRATIONS_OUTPUT_DIR="Persistence/Migrations"

# shellcheck source=./scripts-common.sh
source "$REPO_ROOT/scripts-common.sh"

assert_dotnet_installed
assert_dotnet_ef_installed

NAME="${1:-}"
if [[ -z "$NAME" ]]; then
    read -r -p "Enter migration name: " NAME
fi

if ! is_valid_migration_name "$NAME"; then
    echo "Invalid migration name: '$NAME'" >&2
    echo "Migration names must start with a letter and contain only letters, digits, and underscores (no spaces)." >&2
    exit 1
fi

echo "Adding migration '$NAME'..."
dotnet ef migrations add "$NAME" \
    --project "$INFRA_PROJECT" \
    --startup-project "$STARTUP_PROJECT" \
    --output-dir "$MIGRATIONS_OUTPUT_DIR"

echo "Migration '$NAME' added successfully."
