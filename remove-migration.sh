#!/usr/bin/env bash
# Removes the most recently added EF Core migration for Origin.Infrastructure, provided it
# has not already been applied to a database.
#
# Usage:
#   ./remove-migration.sh          # normal removal
#   ./remove-migration.sh --force  # revert a migration already applied to the database
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
INFRA_PROJECT="$REPO_ROOT/src/Origin.Infrastructure"
STARTUP_PROJECT="$REPO_ROOT/src/Origin.API"

# shellcheck source=./scripts-common.sh
source "$REPO_ROOT/scripts-common.sh"

assert_dotnet_installed
assert_dotnet_ef_installed

FORCE_FLAG=""
if [[ "${1:-}" == "--force" ]]; then
    FORCE_FLAG="--force"
fi

echo "Removing last migration..."
dotnet ef migrations remove \
    --project "$INFRA_PROJECT" \
    --startup-project "$STARTUP_PROJECT" \
    $FORCE_FLAG

echo "Migration removed successfully."
