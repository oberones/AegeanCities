# Run Unity's graphics checks in the signed-in Windows desktop, even when invoked over SSH.
param([Parameter(Mandatory)][ValidatePattern('^v[0-9]+\.[0-9]+\.[0-9]+$')][string]$Tag)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot\..\..").Path
$name = "Aegean-$Tag-$([guid]::NewGuid().ToString('N'))"
$log = Join-Path $root 'desktop-release.log'
# SSH may create the clone as Administrators. Trust only this checkout for this task.
$gitRoot = $root.Replace('\','/')
$action = New-ScheduledTaskAction -WorkingDirectory $root -Execute 'cmd.exe' -Argument (
    "/d /c set GIT_CONFIG_COUNT=1&&set GIT_CONFIG_KEY_0=safe.directory&&set GIT_CONFIG_VALUE_0=$gitRoot&&powershell.exe -NoProfile -ExecutionPolicy Bypass -File build.ps1 release -Tag $Tag >desktop-release.log 2>&1")
$principal = New-ScheduledTaskPrincipal -UserId (whoami) -LogonType Interactive
Register-ScheduledTask -TaskName $name -Action $action -Principal $principal | Out-Null
try {
    Start-ScheduledTask -TaskName $name
    $deadline = (Get-Date).AddMinutes(60)
    do {
        Start-Sleep -Seconds 5
        if ((Get-Date) -gt $deadline) { throw "Release timed out. Inspect $log" }
    } while ((Get-ScheduledTask -TaskName $name).State -eq 'Running')
    $result = (Get-ScheduledTaskInfo -TaskName $name).LastTaskResult
    Get-Content $log -Tail 30
    if ($result -ne 0) { throw "Desktop release failed ($result)" }
} finally {
    Unregister-ScheduledTask -TaskName $name -Confirm:$false
}
