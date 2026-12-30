#requires -Version 7.2
$ErrorActionPreference = 'Stop'
$repo = 'XIRTAX-7/Calculator'
$compose = Join-Path $PSScriptRoot 'compose.yaml'
docker compose -f $compose up -d --no-recreate
if ($LASTEXITCODE) { throw 'Docker Compose failed' }
docker compose -f $compose exec -T runner test -f .registered
if ($LASTEXITCODE -eq 0) { return }

# Feed a single-use registration token over stdin. Never persist the GitHub CLI credential.
$token = gh api -X POST "repos/$repo/actions/runners/registration-token" --jq .token
if ($LASTEXITCODE -or !$token) { throw 'GitHub registration token unavailable' }
try {
    $token | docker compose -f $compose exec -T runner bash -ec 'read -r token; ./config.sh --unattended --url https://github.com/XIRTAX-7/Calculator --token "$(printf %s "$token" | tr -d "\r")" --name calculator-linux --labels calculator-docker,studio403-linux --work _work --replace && touch .registered'
    if ($LASTEXITCODE) { throw 'Runner registration failed' }
} finally {
    Remove-Variable token
}
