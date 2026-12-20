param(
    [ValidateSet('doctor', 'build', 'test', 'validate', 'qualify', 'editor', 'compile', 'play-check')]
    [string]$Command = 'doctor'
)
$ErrorActionPreference = 'Stop'
$python = if ($env:PYTHON) { $env:PYTHON } else { 'python' }
& $python -X utf8 "$PSScriptRoot/app/Tools/build.py" $Command
exit $LASTEXITCODE
