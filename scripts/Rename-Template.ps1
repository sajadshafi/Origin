#Requires -Version 7.0
<#
.SYNOPSIS
    Renames this template repository from "Origin" to a new product name.

.DESCRIPTION
    Renames the solution file, every project folder/file under src/, tests/, and aspire/
    whose name starts with "Origin", updates namespaces/using directives, project
    references, the .NET Aspire generated Projects.Origin_* type references, and the
    Directory.Build.props ProductName - then rewrites standalone "Origin" occurrences
    (namespace-style tokens, not English words like "origin"/"AllowedOrigins") across
    source, project, config, and documentation files.

    This is a best-effort rename. It intentionally does NOT touch:
      - Compound identifiers where "Origin" is embedded mid-word (e.g. AddOriginEndpoints,
        OriginServiceCollectionExtensions) - these still compile and work correctly, they
        just keep "Origin" in the method/class name. Rename them by hand in your IDE with
        Find & Replace if you want full cosmetic consistency.
      - The database name / connection string key ("origindb") - update
        appsettings.json/aspire/Origin.AppHost/AppHost.cs yourself if you want to rename it.
      - UserSecretsId in Origin.API.csproj - it's a random GUID, not branding; regenerate
        it yourself with `dotnet user-secrets init` if you want a fresh one.
      - node_modules/, bin/, obj/, dist/, .git/

    Run this ONCE, immediately after creating a repository from this template, before you
    start adding your own code. Always run `dotnet build` afterward and review the diff.

.PARAMETER NewName
    The new product name, e.g. "Acme". Used as the new namespace/project-name prefix
    (AcmeApi, Acme.Domain, etc. become {NewName}.API, {NewName}.Domain, ...). Optional - if
    omitted, defaults to the repo root folder's own name (this is what lets `dotnet new
    origin -n YourAppName -o ./YourAppName` run this script automatically as a post-generation
    action with no arguments: the output folder is already named YourAppName).

.PARAMETER OldName
    The name being replaced. Defaults to "Origin" - override only if you've already
    partially renamed things.

.EXAMPLE
    ./scripts/Rename-Template.ps1 -NewName "Acme"

.EXAMPLE
    ./scripts/Rename-Template.ps1
    # Derives -NewName from the containing folder's name.
#>

[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [string]$NewName,

    [string]$OldName = "Origin"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

if ([string]::IsNullOrWhiteSpace($NewName)) {
    $NewName = Split-Path -Leaf $repoRoot
    Write-Host "-NewName not supplied - derived '$NewName' from the folder name." -ForegroundColor Yellow
}

if ($NewName -notmatch '^[A-Z][A-Za-z0-9]*$') {
    Write-Host "'$NewName' isn't a valid product name (must start with an uppercase letter and" -ForegroundColor Red
    Write-Host "contain only letters/digits, e.g. 'Acme')." -ForegroundColor Red
    Write-Host "Pass it explicitly: ./scripts/Rename-Template.ps1 -NewName ""YourAppName""" -ForegroundColor Yellow
    exit 1
}

Write-Host "Renaming '$OldName' -> '$NewName' in $repoRoot" -ForegroundColor Cyan

$excludedDirNames = @('bin', 'obj', 'node_modules', 'dist', 'dist-ssr', '.git', '.vs', '.vscode', '.idea')

function Test-ExcludedPath {
    param([string]$Path)
    foreach ($segment in $Path -split '[\\/]') {
        if ($excludedDirNames -contains $segment) { return $true }
    }
    return $false
}

# Freshly-written files (e.g. right after `dotnet new` generates hundreds of them) are
# routinely locked for a few hundred ms by antivirus/indexer scans on Windows. Retry
# file-mutating operations briefly instead of failing the whole run over a transient lock.
function Invoke-WithRetry {
    param(
        [Parameter(Mandatory = $true)][scriptblock]$Action,
        [int]$MaxAttempts = 5,
        [int]$DelayMilliseconds = 300
    )
    for ($attempt = 1; $attempt -le $MaxAttempts; $attempt++) {
        try {
            & $Action
            return
        } catch [System.IO.IOException] {
            if ($attempt -eq $MaxAttempts) { throw }
            Start-Sleep -Milliseconds $DelayMilliseconds
        }
    }
}

# ---------------------------------------------------------------------------
# 1. Rename files whose name starts with "Origin" (Origin.slnx, Origin.API.csproj, ...)
# ---------------------------------------------------------------------------
$filePattern = "^$([regex]::Escape($OldName))(\.|$)"
$files = Get-ChildItem -Path $repoRoot -Recurse -File |
    Where-Object { -not (Test-ExcludedPath $_.FullName) -and $_.BaseName -match $filePattern }

foreach ($file in $files) {
    # NOTE: the target-name variable is deliberately NOT called $newName - PowerShell
    # variable names are case-insensitive, so $newName would alias the -NewName parameter
    # itself and corrupt it on the second iteration onward (each rename result would get
    # appended onto instead of replacing it).
    $targetFileName = $file.Name -replace "^$([regex]::Escape($OldName))", $NewName
    if ($targetFileName -ne $file.Name) {
        Write-Host "  file:   $($file.FullName.Substring($repoRoot.Length + 1)) -> $targetFileName"
        if ($PSCmdlet.ShouldProcess($file.FullName, "Rename to $targetFileName")) {
            Invoke-WithRetry { Rename-Item -Path $file.FullName -NewName $targetFileName }
        }
    }
}

# ---------------------------------------------------------------------------
# 2. Rename directories whose name starts with "Origin" (deepest first, so a parent
#    rename never invalidates a child's path).
# ---------------------------------------------------------------------------
$dirPattern = "^$([regex]::Escape($OldName))(\.|$)"
$dirs = Get-ChildItem -Path $repoRoot -Recurse -Directory |
    Where-Object { -not (Test-ExcludedPath $_.FullName) -and $_.Name -match $dirPattern } |
    Sort-Object { $_.FullName.Length } -Descending

foreach ($dir in $dirs) {
    $targetDirName = $dir.Name -replace "^$([regex]::Escape($OldName))", $NewName
    if ($targetDirName -ne $dir.Name) {
        Write-Host "  dir:    $($dir.FullName.Substring($repoRoot.Length + 1)) -> $targetDirName"
        if ($PSCmdlet.ShouldProcess($dir.FullName, "Rename to $targetDirName")) {
            Invoke-WithRetry { Rename-Item -Path $dir.FullName -NewName $targetDirName }
        }
    }
}

# ---------------------------------------------------------------------------
# 3. Rewrite file contents: namespaces, using directives, project references, Aspire's
#    generated Projects.Origin_X type name, ProductName, and standalone "Origin" tokens.
# ---------------------------------------------------------------------------
$textExtensions = @('.cs', '.csproj', '.esproj', '.slnx', '.sln', '.props', '.targets',
                     '.json', '.md', '.yml', '.yaml', '.ps1', '.sh', '.cmd')

$contentFiles = Get-ChildItem -Path $repoRoot -Recurse -File |
    Where-Object { -not (Test-ExcludedPath $_.FullName) -and $textExtensions -contains $_.Extension }

# Matches "Origin" as a namespace-style token: preceded by nothing/non-letter, followed by
# '.', end-of-word, or another uppercase letter (PascalCase start) - but NOT mid-word
# (AddOriginEndpoints) and NOT inside another word (AllowedOrigins, "the origin" - lowercase
# never matches since this is case-sensitive).
$tokenPattern = "(?<![A-Za-z])$([regex]::Escape($OldName))(?=[.\s;,\)\(<>""'`\/\\]|$)"
# Aspire's generated Projects.Origin_AppHost / Projects.Origin_ServiceDefaults type names.
$underscorePattern = "(?<![A-Za-z])$([regex]::Escape($OldName))(?=_[A-Z])"

$changedCount = 0
foreach ($file in $contentFiles) {
    $original = Get-Content -Raw -LiteralPath $file.FullName -ErrorAction SilentlyContinue
    if ($null -eq $original) { continue }

    $updated = [regex]::Replace($original, $underscorePattern, $NewName)
    $updated = [regex]::Replace($updated, $tokenPattern, $NewName)

    if ($updated -ne $original) {
        $changedCount++
        Write-Verbose "  content: $($file.FullName.Substring($repoRoot.Length + 1))"
        if ($PSCmdlet.ShouldProcess($file.FullName, "Update content")) {
            Invoke-WithRetry { Set-Content -LiteralPath $file.FullName -Value $updated -NoNewline:$false }
        }
    }
}

Write-Host ""
Write-Host "Done. Updated content in $changedCount file(s)." -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Run 'dotnet build' and fix anything the script missed (see docs/Rename.md)."
Write-Host "  2. Review the diff - some compound identifiers (e.g. AddOriginEndpoints) keep"
Write-Host "     'Origin' by design; rename them by hand if you want full consistency."
Write-Host "  3. Re-run 'dotnet user-secrets init' + 'dotnet user-secrets set Jwt:Secret ...'"
Write-Host "     for src/$NewName.API if you want a fresh UserSecretsId."
Write-Host "  4. Update the database name in appsettings.json / AppHost.cs if desired"
Write-Host "     (left untouched by this script - see docs/Rename.md)."
