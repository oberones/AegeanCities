param(
    [ValidateSet('doctor', 'build', 'test', 'validate', 'qualify', 'editor', 'compile', 'play-check', 'unit', 'package', 'verify-release', 'release')]
    [string]$Command = 'doctor',
    [string]$Tag = $env:TAG
)
$ErrorActionPreference = 'Stop'
$python = if ($env:PYTHON) { $env:PYTHON } else { 'python' }
function Invoke-ProjectPython {
    & $python -X utf8 @args
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Push-Location $PSScriptRoot
try {
    if ($Command -eq 'release') {
        Invoke-ProjectPython app/Tools/release.py check-tag $Tag
    }
    if ($Command -in 'unit', 'release') {
        Invoke-ProjectPython -m unittest discover -s app/Tools -p 'test_*.py' -v
    }
    if ($Command -eq 'release') {
        Invoke-ProjectPython app/Tools/build.py play-check
        Invoke-ProjectPython app/Tools/build.py validate
    }
    if ($Command -in 'package', 'release') {
        Invoke-ProjectPython app/Tools/release.py package $Tag
    }
    if ($Command -in 'verify-release', 'release') {
        Invoke-ProjectPython app/Tools/release.py verify $Tag
    }
    if ($Command -notin 'unit', 'package', 'verify-release', 'release') {
        Invoke-ProjectPython app/Tools/build.py $Command
    }
} finally {
    Pop-Location
}
exit 0
