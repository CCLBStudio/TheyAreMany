param(
    [Parameter(Mandatory = $true)]
    [string] $UnityEditorPath
)

$ErrorActionPreference = 'Stop'
if (-not (Test-Path -LiteralPath $UnityEditorPath -PathType Leaf)) {
    throw "Unity editor does not exist: $UnityEditorPath"
}
$systemRoot = Split-Path -Parent $PSScriptRoot
$cclbRoot = Split-Path -Parent $systemRoot
$project = Join-Path ([System.IO.Path]::GetTempPath()) ("SmartWavesValidation-" + [Guid]::NewGuid().ToString('N'))
try {
    $assets = New-Item -ItemType Directory -Path (Join-Path $project 'Assets')
    Copy-Item -LiteralPath $systemRoot -Destination $assets.FullName -Recurse
    $sources = @{
        'Loot' = @('LootService.cs', 'ILoot.cs', 'ILootTable.cs', 'IPicker.cs', 'WeightedEntry.cs', 'PickerType.cs', 'PrefixSumPicker.cs', 'AliasSumPicker.cs')
        'Service' = @('AppService.cs')
        'DependencyInjection' = @('InjectorAttributes.cs')
        'Extensions' = @('AnimationCurveExtender.cs')
        'StringIds' = @('StringId.cs')
        'ScriptablePooling' = @('ScriptablePool.cs', 'IScriptablePooledObject.cs', 'DefaultPooledObject.cs')
    }
    foreach ($folder in $sources.Keys) {
        $destination = New-Item -ItemType Directory -Path (Join-Path $assets.FullName $folder)
        $source = Join-Path $cclbRoot $folder
        foreach ($file in $sources[$folder]) {
            Copy-Item -LiteralPath (Join-Path $source $file) -Destination $destination.FullName
        }
        Get-ChildItem -LiteralPath $source -File |
            Where-Object { $_.Name -match '\.asmdef(\.meta)?$' } |
            Copy-Item -Destination $destination.FullName
    }
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'SmartWavesValidation.cs') `
        -Destination (Join-Path $assets.FullName 'SmartWaves\Editor')
    $packages = New-Item -ItemType Directory -Path (Join-Path $project 'Packages')
    Set-Content -LiteralPath (Join-Path $packages.FullName 'manifest.json') -Value '{"dependencies":{}}'
    $log = Join-Path $project 'validation.log'
    $process = Start-Process -FilePath $UnityEditorPath -ArgumentList @(
        '-batchmode', '-nographics', '-projectPath', "`"$project`"",
        '-executeMethod', 'SmartWavesValidation.Run', '-logFile', "`"$log`""
    ) -PassThru
    if (-not $process.WaitForExit(240000)) {
        Stop-Process -Id $process.Id -Force
        $process.WaitForExit()
        throw 'Unity validation timed out after 240 seconds.'
    }
    $output = Get-Content -LiteralPath $log -Raw
    if ($process.ExitCode -ne 0 -or $output -notmatch 'SMART_WAVES_VALIDATION_PASSED') {
        Write-Output $output
        throw "SmartWaves validation failed (Unity exit code $($process.ExitCode))."
    }
    $output -split "`n" | Where-Object { $_ -match 'PASS:|SMART_WAVES_VALIDATION_PASSED' }
}
finally {
    if (Test-Path -LiteralPath $project) {
        Remove-Item -LiteralPath $project -Recurse -Force
    }
}
