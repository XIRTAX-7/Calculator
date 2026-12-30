#requires -Version 7.2
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$version = ([xml](Get-Content "$repo/Directory.Build.props" -Raw)).Project.PropertyGroup.Version
$dir = "$repo/artifacts/v$version"
$test = Join-Path "$repo/artifacts" ("verify-" + [Guid]::NewGuid().ToString('N'))
$hashes = Get-Content "$dir/SHA256SUMS.txt"
foreach ($app in 'Cli','Web') {
    $file = "Calculator-$app-$version-win-x64.zip"
    $hash = (Get-FileHash "$dir/$file").Hash.ToLowerInvariant()
    if ("$hash  $file" -notin $hashes) { throw "Checksum failed: $file" }
    Expand-Archive -LiteralPath "$dir/$file" -DestinationPath "$test/$app"
}
$cli = "$test/Cli/calc-cli.exe"
if ((& $cli '1 / 0.5') -ne '2' -or $LASTEXITCODE) { throw 'Single expression failed' }
$rows = @('2400 * 15%', '1 / (3 - 3)', '0,1 + 0.2') | & $cli --json --postfix
if ($LASTEXITCODE -ne 1 -or $rows.Count -ne 3) { throw 'Batch exit code or row count failed' }
$results = $rows | ForEach-Object { $_ | ConvertFrom-Json }
if ($results[0].result -ne '360' -or $results[0].postfix -ne '2400 15 % *' -or $results[1].ok -or $results[2].result -ne '0.3') { throw 'Unexpected JSON result' }
$socket = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0)
$socket.Start()
$port = $socket.LocalEndpoint.Port
$socket.Stop()
$url = "http://127.0.0.1:$port"
$p = Start-Process -FilePath "$test/Web/Calculator.exe" -WorkingDirectory "$test/Web" -ArgumentList '--port',$port -WindowStyle Hidden -PassThru
try {
    for ($i=0; $i -lt 60; $i++) {
        if ($p.HasExited) { throw 'Web server exited unexpectedly' }
        try { $webResponse = Invoke-WebRequest $url -TimeoutSec 1 -NoProxy; break } catch { if ($i -eq 59) { throw }; Start-Sleep -Milliseconds 200 }
    }
    if ($webResponse.Content -notmatch 'id="formula"') { throw 'Missing UI' }
    $response = Invoke-RestMethod "$url/calculate" -NoProxy -Method Post -ContentType 'application/json' -Body '{"expression":"(1280+320)*1.2"}'
    if ($response.text -ne '1920') { throw 'HTTP calculation failed' }
    'OK: SHA-256, isolated archives, CLI, JSON batch, error status, Web UI, HTTP calculation.'
} finally {
    if (!$p.HasExited) { $p.Kill(); $p.WaitForExit() }
    if ((Resolve-Path $test).ProviderPath.StartsWith((Join-Path $repo 'artifacts\verify-'))) {
        Remove-Item -LiteralPath $test -Recurse -Force
    }
}
