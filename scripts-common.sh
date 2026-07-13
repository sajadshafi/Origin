#!/usr/bin/env bash
# Shared helper functions for the shell scripts at the repo root
# (add-migration.sh, remove-migration.sh, start-app.sh). Not meant to be run
# directly - sourced by those scripts.

assert_dotnet_installed() {
    if ! command -v dotnet >/dev/null 2>&1; then
        echo "The .NET SDK was not found on your PATH." >&2
        echo "Install it from https://dotnet.microsoft.com/download and re-run this script." >&2
        exit 1
    fi
}

dotnet_ef_installed() {
    dotnet ef --version >/dev/null 2>&1
}

assert_dotnet_ef_installed() {
    if dotnet_ef_installed; then
        return 0
    fi

    echo "The 'dotnet ef' tool was not found. Attempting to install it globally..."
    dotnet tool install --global dotnet-ef >/dev/null 2>&1

    if ! dotnet_ef_installed; then
        echo "Could not install 'dotnet ef' automatically." >&2
        echo "Install it yourself with: dotnet tool install --global dotnet-ef" >&2
        echo "See https://learn.microsoft.com/ef/core/cli/dotnet for details." >&2
        exit 1
    fi

    echo "'dotnet ef' installed successfully."
}

is_valid_migration_name() {
    [[ "$1" =~ ^[A-Za-z][A-Za-z0-9_]*$ ]]
}
