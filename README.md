# WindowsCalculatorTcoverest

End-to-end UI automation test suite for the Windows Calculator (Standard mode), built with [FlaUI](https://github.com/FlaUI/FlaUI) and NUnit on .NET 8.

## Environment

| | |
|---|---|
| **OS** | Windows 11 Pro — Build 26200 |
| **Calculator** | Microsoft.WindowsCalculator 11.2508.4.0 |
| **Framework** | .NET 8 |
| **Automation** | FlaUI 5.0.0 (UIA3 backend) |

## Prerequisites

- **Windows 10 or 11** — FlaUI UIA3 requires Windows.
- **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)**
- **Windows Calculator** installed (it ships with Windows).
- 
## Running the tests

```powershell
# Clone / unzip, then from the repo root:
dotnet test
```

Run a single test by name:

```powershell
dotnet test --filter "FullyQualifiedName~DivisionTests.Divide_OneByThree_DisplaysRepeatingDecimal"
```

Run with verbose console output:

```powershell
dotnet test --logger "console;verbosity=detailed"
```

## Test coverage

| File | Scenario |
|---|---|
| `Tests/AdditionTests.cs` | Two single-digit numbers; two multi-digit numbers; three chained additions; adding zero |
| `Tests/DivisionTests.cs` | Even division (integer result); 1 ÷ 3 (repeating decimal); 22 ÷ 7 (rational non-integer); divide by zero (error message) |

## Architecture

```
Pages/
  CalculatorPage.cs      — Page Object: all button clicks and result parsing in one place
Infrastructure/
  CalculatorFixture.cs   — NUnit base class: launches a fresh Calculator per test, disposes after
Tests/
  AdditionTests.cs
  DivisionTests.cs
```

**Selector strategy**: every element is located by `AutomationId` (e.g. `num5Button`, `plusButton`, `CalculatorResults`). AutomationIds are locale-independent and survive visual redesigns.

**Isolation model**: each test gets its own Calculator process (launched in `[SetUp]`, closed in `[TearDown]`). This adds ~2 s per test but prevents state leakage without any explicit reset logic.

## Known limitations

- **UIA3 / Windows only** — FlaUI wraps the Windows UI Automation API; the suite cannot run in CI environments without a real Windows desktop session (e.g. a standard GitHub-hosted Ubuntu runner will not work).
- **No Scientific / Programmer mode** — only Standard mode is exercised. The AutomationIds for other modes differ.
- **Result precision** — decimal assertions use `Does.StartWith` rather than exact equality because the number of digits shown by the Calculator varies with window width.
- **Locale** — if the system decimal separator is a comma (`,`) rather than a period (`.`), the `StartsWith("0.3333")` assertions in division tests will fail. The test suite assumes `en-US` or equivalent locale.
- **Elevation** — tests must run from a non-elevated process; `Application.LaunchStoreApp` fails when the calling process is elevated.
