# PreToolUse hook: asks the user before an existing test is changed.
# A test that is edited to fit new code no longer checks that code.
# Creating a new test file is not a change to an existing test, so it is not stopped here.

$ErrorActionPreference = 'Stop'

# Claude Code sends UTF-8, but Windows PowerShell reads stdin in the console code page,
# which breaks non-English folder names.
$reader = New-Object System.IO.StreamReader([Console]::OpenStandardInput(), [System.Text.Encoding]::UTF8)
$call = $reader.ReadToEnd() | ConvertFrom-Json

$projectRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))

function Test-IsInTestsFolder([string]$path) {
    $inProject = $path.StartsWith("$projectRoot\", [StringComparison]::OrdinalIgnoreCase)
    return $inProject -and ("$($path.Substring($projectRoot.Length))\" -match '\\Tests\\')
}

function Test-ChangesTestFile {
    $path = $call.tool_input.file_path
    if (-not $path) { $path = $call.tool_input.notebook_path }
    if (-not $path) { return $false }

    $fullPath = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($call.cwd, $path))
    return (Test-IsInTestsFolder $fullPath) -and (Test-Path -LiteralPath $fullPath)
}

# A shell command can write to files in many ways, so this is a best-effort text check:
# the command names the Tests folder (or runs inside it) and contains something that writes.
function Test-CommandMayChangeTests {
    $command = $call.tool_input.command
    if (-not $command) { return $false }

    $namesTests = $command -match '(^|[\s"''/\\=:(,])Tests([/\\\s"'';&|),*]|$)'
    if (-not ($namesTests -or (Test-IsInTestsFolder $call.cwd))) { return $false }

    # Redirects that do not write to a file: 2>&1, >/dev/null, 2>$null
    $withoutHarmlessRedirects = $command -replace '[\d*&]?>{1,2}\s*(&\d|/dev/null|\$null)', ''

    $writePatterns = @(
        '>'
        '(^|[\s;&|(])(rm|rmdir|mv|cp|tee|touch|truncate|patch|dd|install|ln|del|erase|rd|ri|move|mi|copy|cpi|ren|rni|ni|sc|ac|clc)\s'
        '\b(sed|perl)\b.*\s(-\w*i|--in-place)'
        '\b(Set|Add|Clear)-Content\b|\bOut-File\b|\bTee-Object\b'
        '\b(Remove|Move|Copy|Rename|New|Set|Clear)-Item\b'
        '\bWrite(All)?(Text|Lines|Bytes)\b|\bAppendAll'
        '\bgit\b.*\s(checkout|restore|reset|stash|apply|am|clean|rm|mv|revert)\b'
        '\b(python3?|py|node)\b'
        '\bdotnet\s+format\b'
        '\s-delete\b'
    )
    return $withoutHarmlessRedirects -match ($writePatterns -join '|')
}

$needsApproval = if ($call.tool_name -in 'Bash', 'PowerShell') { Test-CommandMayChangeTests } else { Test-ChangesTestFile }

if ($needsApproval) {
    @{
        hookSpecificOutput = @{
            hookEventName            = 'PreToolUse'
            permissionDecision       = 'ask'
            permissionDecisionReason = 'This changes existing tests. A test edited to fit new code no longer checks that code. Approve only if the expected behavior itself changed or the test is wrong. Claude: if this is declined, fix the code instead, and do not change the test another way.'
        }
    } | ConvertTo-Json -Compress
}
