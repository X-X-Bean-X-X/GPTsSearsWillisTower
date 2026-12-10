param(
    [Parameter(Mandatory=$true)][string]$CompilerPath,
    [Parameter(Mandatory=$true)][string]$GameManagedDirectory,
    [string]$UnityModsProjectDirectory=$env:CSII_UNITYMODPROJECTPATH,
    [string]$ModPostProcessorPath=$env:CSII_MODPOSTPROCESSORPATH,
    [string]$OutputDirectory=(Join-Path $PSScriptRoot 'BuildOutput')
)
$ErrorActionPreference='Stop'
foreach($requiredPath in @($CompilerPath,$GameManagedDirectory,$UnityModsProjectDirectory,$ModPostProcessorPath)) {
    if(-not $requiredPath -or -not (Test-Path -LiteralPath $requiredPath)){throw 'A required compiler, game or SDK path is unavailable'}
}
$helperSource=Join-Path $PSScriptRoot 'Source'
$helperDependencies=Join-Path $PSScriptRoot 'Dependencies'
$expectedGame='7e90cbafeccca140f70e91fd7f57c5c4bda5c1a7797187eb01bc05f6593b2760'
$expectedHarmony='0de0118c8f1d4408de389ca33b46d2ff7778f3a8541b430cae729ec913d899c7'
$expectedLicense='407ddd98200c9f17f49942b5a7791e288a2bd553b59bf2f462db87dbb21c50bc'
$gameDll=Join-Path $GameManagedDirectory 'Game.dll'
$harmonyDll=Join-Path $helperDependencies '0Harmony.dll'
$harmonyLicense=Join-Path $helperDependencies '0Harmony-LICENSE.txt'
foreach($pair in @(@($gameDll,$expectedGame),@($harmonyDll,$expectedHarmony),@($harmonyLicense,$expectedLicense))) {
    if((Get-FileHash -LiteralPath $pair[0] -Algorithm SHA256).Hash.ToLowerInvariant() -ne $pair[1]) {throw 'Reviewed game or dependency fingerprint differs'}
}
if(Test-Path -LiteralPath $OutputDirectory){throw 'Choose a new output directory; existing build evidence is preserved'}
New-Item -ItemType Directory -Path $OutputDirectory | Out-Null
$outputDll=Join-Path $OutputDirectory 'GPTSearsDiningFixedPlacement.dll'
$compilerArgs=@('/nologo','/nostdlib+','/target:library','/langversion:9.0','/optimize+','/deterministic+','/debug:portable',('/out:'+$outputDll))
$referenceNames=@('mscorlib','System','System.Core','netstandard','Game','Colossal.Core','Colossal.Logging','Colossal.IO.AssetDatabase','Colossal.AssetPipeline','Colossal.Mathematics','Unity.Entities','Unity.Collections','Unity.Mathematics','UnityEngine.CoreModule','System.Memory','UnityEngine.JSONSerializeModule')
foreach($referenceName in $referenceNames){$compilerArgs+='/reference:'+(Join-Path $GameManagedDirectory ($referenceName+'.dll'))}
$compilerArgs+='/reference:'+$harmonyDll
$sourceNames=@('Mod.cs','VenueCompanyProfileSystem.cs','GalleriaBusinessSystem.cs','IndoorAmenitySystem.cs','FixedVenueAnchorSystem.cs','CoverageUpgradeAccessSystem.cs','BundleIdentity.cs')
foreach($sourceName in $sourceNames){$compilerArgs+=Join-Path $helperSource $sourceName}
$responseLines=foreach($compilerArg in $compilerArgs){
    if($compilerArg.StartsWith('/reference:')){'/reference:"'+$compilerArg.Substring(11)+'"'}
    elseif($compilerArg.StartsWith('/out:')){'/out:"'+$compilerArg.Substring(5)+'"'}
    elseif($compilerArg.StartsWith('/')){$compilerArg}
    else{'"'+$compilerArg+'"'}
}
$responsePath=Join-Path $OutputDirectory 'compile.rsp'
[System.IO.File]::WriteAllLines($responsePath,[string[]]$responseLines,[System.Text.UTF8Encoding]::new($false))
& $CompilerPath ('@'+$responsePath)
if($LASTEXITCODE -ne 0){throw 'C# compilation failed'}
$rawHash=(Get-FileHash -LiteralPath $outputDll -Algorithm SHA256).Hash.ToLowerInvariant()
$sdkArgs=@('PostProcess',$outputDll,'-u',$UnityModsProjectDirectory)
Get-ChildItem -LiteralPath $GameManagedDirectory -Filter '*.dll' -File | ForEach-Object {$sdkArgs+=@('-r',$_.FullName)}
$sdkArgs+=@('-r',$harmonyDll)
& $ModPostProcessorPath @sdkArgs
if($LASTEXITCODE -ne 0){throw 'CS2 SDK postprocessing failed'}
Copy-Item -LiteralPath $harmonyDll -Destination (Join-Path $OutputDirectory '0Harmony.dll')
Copy-Item -LiteralPath $harmonyLicense -Destination (Join-Path $OutputDirectory '0Harmony-LICENSE.txt')
$manifest=[ordered]@{
    name="GPT's Sears | Willis Tower - Venue Fixed Placement"
    creator='X_Bean_X'
    assemblyVersion='0.4.11.0'
    reviewedGame='1.7.0f1 (1452.d68f) [6384.36357]'
    reviewedGameSHA256=$expectedGame
    rawManagedSHA256=$rawHash
    sdkPostprocessed=$true
    installed=$false
    published=$false
    runtimeTested=$false
    sourceFiles=@($sourceNames | ForEach-Object {@{name=$_;sha256=(Get-FileHash -LiteralPath (Join-Path $helperSource $_) -Algorithm SHA256).Hash.ToLowerInvariant()}})
    distributionFiles=@('GPTSearsDiningFixedPlacement.dll','0Harmony.dll','0Harmony-LICENSE.txt' | ForEach-Object {$file=Get-Item -LiteralPath (Join-Path $OutputDirectory $_);@{name=$_;bytes=$file.Length;sha256=(Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}})
}
$manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'build-manifest.json') -Encoding utf8
$manifest | ConvertTo-Json -Depth 8
