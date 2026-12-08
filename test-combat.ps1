param([string]$GameDir = 'D:\SteamLibrary\steamapps\common\Monster Train 2', [string]$DotnetDir = "$PSScriptRoot/../../dotnet")
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'csc-host.ps1')
$buildDir = Join-Path $PSScriptRoot 'bin/Release/netstandard2.1'
$testDir = Join-Path $PSScriptRoot 'bin/combat-regression'
New-Item -ItemType Directory -Force $testDir | Out-Null
$sdk = Get-ChildItem "$DotnetDir/sdk" -Directory | Sort-Object Name -Descending | Select-Object -First 1
$argsList = Get-Content -LiteralPath "$buildDir/compile.rsp" | Where-Object { $_ -notmatch '\-out:|\-target:|[\\/]src[\\/]' }
$argsList += '"-target:exe"', ('"-out:' + $testDir + '/CombatRegression.dll"'), ('"-r:'+$buildDir+'/DevaClan.dll"'), ('"' + $PSScriptRoot + '/tests/CombatRegression.cs"')
$argsList | Set-Content -LiteralPath "$testDir/test.rsp" -Encoding UTF8
'{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}' | Set-Content -LiteralPath "$testDir/CombatRegression.runtimeconfig.json" -Encoding UTF8
if (-not (Invoke-Csc -DotnetDir $DotnetDir -Sdk $sdk.FullName -ResponseFile "$testDir/test.rsp")) { throw 'Combat test compilation failed.' }
& "$DotnetDir/dotnet.exe" "$testDir/CombatRegression.dll" $GameDir $buildDir
if ($LASTEXITCODE -ne 0) { throw 'Combat regression failed.' }
