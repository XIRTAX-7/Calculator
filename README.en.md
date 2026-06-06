# Calculator

*Console expression calculator with Shunting-yard parsing — C# / .NET 8*

[Русский](README.md)

![CI](https://github.com/XIRTAX-7/Calculator/actions/workflows/ci.yml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

An interactive console calculator for arithmetic expressions. The core implements the **Shunting-yard algorithm** without third-party parser libraries.

## Demo

```
Enter expression: (2+3)*4
20
Enter expression: 2+3*4
14
Enter expression: -5+3
-2
Enter expression: 10/0
Error: division by zero
Enter expression: exit
```

Full session example: [examples/sample-session.txt](examples/sample-session.txt)

## Why this project matters

- **Algorithm:** classic Shunting-yard (Dijkstra, 1961) — infix → postfix → stack evaluation
- **Architecture:** `Calculator.Core` (logic) separated from `Calculator.Cli` (I/O) for testability
- **Quality:** 35 unit tests covering parser, evaluator, validator, and edge cases
- **CI:** automated build and tests on every push/PR

## Features

| Supported | Not supported |
|-----------|---------------|
| `+`, `-`, `*`, `/` | Exponents (`^`) |
| Parentheses `()` | Functions (`sin`, `cos`) |
| Unary minus (`-5`, `(-2)`) | Variables |
| Integers and decimals | |

## Quick start

**Requirements:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/XIRTAX-7/Calculator.git
cd Calculator
dotnet build
dotnet run --project src/Calculator.Cli
```

## Tests

```bash
dotnet test
```

## Architecture

```
src/Calculator.Cli          → REPL, input/output
src/Calculator.Core         → parsing, validation, evaluation
tests/Calculator.Core.Tests → unit tests
```

Details: [docs/architecture.md](docs/architecture.md), [docs/algorithm.md](docs/algorithm.md)

## Build executable

```bash
dotnet publish src/Calculator.Cli -c Release -r win-x64 --self-contained false
```

Output: `src/Calculator.Cli/bin/Release/net8.0/win-x64/publish/`

> Build artifacts (`bin/`, `obj/`) are not committed to the repository.

## Author

**[XIRTAX-7](https://github.com/XIRTAX-7)** — pet project / algorithm practice, 2016 → 2026 (.NET 8 migration)

## License

[MIT](LICENSE)
