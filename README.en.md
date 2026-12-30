<h1 align="center">Calculator</h1>
<p align="center"><strong>An offline expression calculator for the browser and terminal</strong><br>
One C# engine for quick calculations, interactive sessions and batch jobs.</p>

<p align="center">
  <a href="https://github.com/XIRTAX-7/Calculator/actions/workflows/ci.yml"><img alt="CI" src="https://github.com/XIRTAX-7/Calculator/actions/workflows/ci.yml/badge.svg?branch=master"></a>
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square">
  <img alt="C sharp" src="https://img.shields.io/badge/C%23-14-282933?style=flat-square">
  <img alt="Windows x64" src="https://img.shields.io/badge/Windows-x64-2864b3?style=flat-square">
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/license-MIT-476835?style=flat-square"></a>
</p>

<p align="center"><a href="README.md">Русский</a> · <a href="https://github.com/XIRTAX-7/Calculator/releases">Releases</a> · <a href="CONTRIBUTING.md">Contributing</a></p>

![Calculator in dark mode with five calculations in the history panel](docs/images/desktop.png)

## Get started

The Windows x64 packages are self-contained. Extract a ZIP from [Releases](https://github.com/XIRTAX-7/Calculator/releases) and run **Calculator.exe** for the browser UI or **calc-cli.exe** for the terminal. The UI and error messages are in Russian. The local server binds to `127.0.0.1` on a free port. Press Ctrl+C in the console to stop it.

To build from source, install the .NET 10 SDK and run either command from the repository root.

```sh
dotnet run --project src/Calculator.Web
dotnet run --project src/Calculator.Cli -- --postfix "2400 * 15%"
```

## Browser

Type or tap to preview an expression. **Enter** saves the result, **Esc** resets the input. Select a history entry to edit its expression. Up to 50 entries live in the current tab until reload. Copy returns a plain number with a decimal point. [Light theme on a narrow screen](docs/images/mobile.png).

## CLI

![Example output from the CLI](docs/images/cli.png)

```powershell
.\calc-cli.exe "0.1 + 0.2"
.\calc-cli.exe --postfix "(2 + 3) * 4"
@("12 / 4", "1 / 0", "8 * 3") | .\calc-cli.exe --json
```

Run without arguments for interactive mode. Commands include `help`, `history`, `clear` and `exit`. In batch mode, blank lines are ignored. Each other line produces one response. JSON Lines output uses strings for decimal results. An invalid expression sets exit code 1 without discarding later input.

## Arithmetic

The shunting-yard parser handles parentheses, unary minus, explicit multiplication and division. A postfix percent divides by 100. Use `200 * (1 + 10%)` to obtain 220. Both decimal separators are accepted. The engine uses .NET decimal arithmetic, with a 1024-character input limit and no scientific notation.

## Development

```sh
dotnet build Calculator.sln -c Release
dotnet test Calculator.sln -c Release
dotnet format Calculator.sln --verify-no-changes
```

On Windows, run `./scripts/release.ps1` followed by `./scripts/verify-release.ps1` with PowerShell 7.2 or later. The scripts build two ZIPs, compute SHA-256 hashes and test both extracted programs.

[Architecture](docs/architecture.md) · [Changelog](CHANGELOG.md) · [MIT License](LICENSE)
