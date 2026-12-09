# Blazor Scientific Calculator

An interactive scientific calculator built with **.NET 10 Blazor Web App** (`InteractiveServer`) featuring a custom **recursive-descent mathematical expression parser** written in C#—without relying on `eval` or third-party expression libraries.

![Blazor Scientific Calculator UI](docs/images/calculator-ui.png)

## Features

- **Arithmetic & Precedence:** Addition (`+`), subtraction (`-`), multiplication (`*`), division (`/`), unary negation (`-5`), right-associative exponentiation (`^`), postfix factorial (`!`), and nested parentheses (`(...)`).
- **Implicit Multiplication:** Supports expressions such as `2(3 + 4)`, `2π`, and `πe`.
- **Scientific Functions & Constants:** `sin(...)`, `cos(...)`, `tan(...)`, `ln(...)`, `log(...)` (base 10), `√(...)`, `π`, and `e`.
- **Interactive Keypad & Display:** Responsive dark-mode keypad (`Keys.razor`) with `del` (backspace), `ac` (clear), and `=` evaluation, paired with a dual-line expression/result display (`Display.razor`).

## Tech Stack

- **Framework:** ASP.NET Core Blazor Web App (`.NET 10`, `InteractiveServer`)
- **Language:** C# / Razor Components
- **Styling:** Custom CSS grid & responsive layout (`BlazorApp2/wwwroot/app.css`)

## Architecture Overview

The UI is organized into Razor components under `BlazorApp2/Components/Pages/`:

- `Home.razor` (`/`) renders the `Calculator` component.
- `Calculator.razor` (`/calculator`) manages expression state and hosts `ExpressionProcessor`, a recursive-descent parser structured by operator precedence:
  1. `ParseExpression` (`+`, `-`)
  2. `ParseTerm` (`*`, `/`)
  3. `ParseExponent` (`^`, right-associative)
  4. `ParseFactor` (unary `-`, postfix `!`, implicit multiplication)
  5. `ParsePrimary` (numbers, `π`, `e`, `(...)`, `√(...)`, `sin`/`cos`/`tan`/`ln`/`log`)
- `Display.razor` renders the current expression and result.
- `Keys.razor` emits button presses to `Calculator.razor` via `EventCallback<string>`.

## Running Locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Steps

```bash
git clone https://github.com/elCherrys/blazor-scientific-calculator.git
cd blazor-scientific-calculator
dotnet run --project BlazorApp2/BlazorApp2.csproj
```

Open the local URL printed in the terminal (for example `http://localhost:5130` or `https://localhost:7000`).

## Known Limitations & Roadmap

- Trigonometric functions (`sin`, `cos`, `tan`) evaluate arguments in **radians**.
- Requires an ASP.NET Core host (`InteractiveServer` over SignalR) rather than static-only hosting.
- **Planned improvements:** Harden parser edge cases (closing-parenthesis validation for functions/square root, culture-invariant decimal parsing, empty/`NaN`/`Infinity` guards), extract `ExpressionProcessor` into a dedicated service with xUnit tests, and add full architecture docs under `docs/`.

## License

Licensed under the [MIT License](LICENSE).
