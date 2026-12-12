# Blazor Scientific Calculator

An interactive scientific calculator built with **.NET 10 Blazor Web App** (`InteractiveServer`) featuring a custom **recursive-descent mathematical expression parser** written in C#—without relying on `eval` or third-party expression libraries.

**Live Demo:** [calculator.yorva.dev](https://calculator.yorva.dev)

![Blazor Scientific Calculator UI](docs/images/calculator-ui.png)

## Features

- **Arithmetic & Precedence:** Addition (`+`), subtraction (`-`), multiplication (`*`), division (`/`), unary negation (`-5`), right-associative exponentiation (`^`), postfix factorial (`!`), and nested parentheses (`(...)`).
- **Implicit Multiplication:** Supports expressions such as `2(3 + 4)`, `2π`, and `πe`.
- **Scientific Functions & Constants:** `sin(...)`, `cos(...)`, `tan(...)`, `ln(...)`, `log(...)` (base 10), `√(...)`, `π`, and `e`.
- **Interactive Keypad & Display:** Responsive dark-mode keypad (`Keys.razor`) with `del` (backspace), `ac` (clear), and `=` evaluation, paired with a dual-line expression/result display (`Display.razor`).
- **Locale-Independent & Guarded Evaluation:** Uses `CultureInfo.InvariantCulture` for decimal parsing/formatting, validates closing parentheses on functions and square roots, avoids factorial recursion overflow, and displays `Error` cleanly on invalid syntax, division by zero, or `NaN`.

## Tech Stack

- **Framework:** ASP.NET Core Blazor Web App (`.NET 10`, `InteractiveServer`)
- **Language:** C# / Razor Components
- **Testing:** xUnit (`BlazorApp2.Tests`)
- **Styling:** Custom CSS grid & responsive layout (`BlazorApp2/wwwroot/app.css`)

## Architecture Overview

The UI is organized into Razor components under `BlazorApp2/Components/Pages/`, with expression parsing separated into `BlazorApp2/Services/`:

- `Home.razor` (`/`) renders the `Calculator` component.
- `Calculator.razor` (`/calculator`) manages expression state and delegates evaluation to `ExpressionProcessor`.
- `Services/ExpressionProcessor.cs` implements the recursive-descent parser structured by operator precedence:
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

### Run the App

```bash
git clone https://github.com/elCherrys/blazor-scientific-calculator.git
cd blazor-scientific-calculator
dotnet run --project BlazorApp2/BlazorApp2.csproj
```

Open the local URL printed in the terminal (for example `http://localhost:5130` or `https://localhost:7000`).

### Run Unit Tests

```bash
dotnet test
```

## Known Limitations & Roadmap

- Trigonometric functions (`sin`, `cos`, `tan`) evaluate arguments in **radians**.
- Requires an ASP.NET Core host (`InteractiveServer` over SignalR) rather than static-only hosting.
- **Planned improvements:** Add detailed architecture and technical-decision documentation under `docs/`, and surface specific error hints on the UI when an evaluation fails.

## License

Licensed under the [MIT License](LICENSE).
