#requires -Version 7.2
param([string]$Runtime = 'win-x64')
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    function Invoke-DotnetChecked {
        & dotnet @args
        if ($LASTEXITCODE) { throw "dotnet $args failed ($LASTEXITCODE)" }
    }
    $version = ([xml](Get-Content Directory.Build.props -Raw)).Project.PropertyGroup.Version
    if ($Runtime -ne 'win-x64') { throw 'This release script targets Windows x64.' }
    $out = Join-Path $PWD "artifacts/v$version"
    New-Item -ItemType Directory -Force $out | Out-Null
    Invoke-DotnetChecked build Calculator.sln -c Release
    Invoke-DotnetChecked test Calculator.sln -c Release --no-build
    Invoke-DotnetChecked format Calculator.sln --no-restore --verify-no-changes
    $hashes = foreach ($app in 'Cli','Web') {
        $name = "Calculator-$app-$version-$Runtime"
        $folder = Join-Path $out $name
        $exe = if ($app -eq 'Web') { 'Calculator.exe' } else { 'calc-cli.exe' }
        Invoke-DotnetChecked publish "src/Calculator.$app" -c Release -r $Runtime --self-contained true -o $folder "-p:PublishSingleFile=true" "-p:IncludeNativeLibrariesForSelfExtract=true" "-p:EnableCompressionInSingleFile=true" "-p:DebugType=None" "-p:DebugSymbols=false" "-p:IsTransformWebConfigDisabled=true" | Out-Host
        Copy-Item LICENSE,docs/START.txt -Destination $folder -Force
        $zip = "$folder.zip"
        Compress-Archive -LiteralPath "$folder/$exe","$folder/LICENSE","$folder/START.txt" -DestinationPath $zip -Force
        (Get-FileHash $zip -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + (Split-Path $zip -Leaf)
    }
    $hashes | Set-Content "$out/SHA256SUMS.txt" -Encoding ascii
    Get-Content "$out/SHA256SUMS.txt"
} finally {
    Pop-Location
}
