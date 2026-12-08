# Shared Roslyn invocation.
# Some antivirus products (e.g. Kingsoft Armor) block the portable dotnet host from
# writing build output and fail with CS2012. The same csc.dll works when run by the
# system-wide dotnet host, so fall back to it once.
# Keep this file pure ASCII: PowerShell 5.1 reads BOM-less UTF-8 as ANSI/GBK and
# full-width characters can swallow quotes, breaking parsing.
function Invoke-Csc {
    param(
        [Parameter(Mandatory = $true)][string]$DotnetDir,
        [Parameter(Mandatory = $true)][string]$Sdk,
        [Parameter(Mandatory = $true)][string]$ResponseFile
    )
    $csc = Join-Path $Sdk 'Roslyn/bincore/csc.dll'
    $hosts = @("$DotnetDir/dotnet.exe", 'C:\Program Files\dotnet\dotnet.exe') |
        Where-Object { Test-Path $_ } | Select-Object -Unique
    foreach ($hostExe in $hosts) {
        $output = & $hostExe $csc -noconfig "@$ResponseFile" 2>&1
        $output | Where-Object { $_ -match '\S' } | Select-Object -Last 3 | Write-Host
        if ($LASTEXITCODE -eq 0) { return $true }
        if (($output -join "`n") -notmatch 'CS2012') { return $false }
        Write-Host "Compiler cannot write output (CS2012, antivirus blocking $hostExe). Retrying with the system dotnet host..."
    }
    return $false
}
