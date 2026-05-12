using FlaUI.Core;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using WindowsCalculatorTest.Pages;

namespace WindowsCalculatorTest.Infrastructure;

/// <summary>
/// Base fixture: launches a fresh Calculator instance before each test and closes it after.
/// Using per-test isolation keeps tests independent at the cost of ~2 s launch overhead each.
/// </summary>
[TestFixture]
public abstract class CalculatorFixture
{
    private const string CalculatorAumid = "Microsoft.WindowsCalculator_8wekyb3d8bbwe!App";

    protected Application    App  { get; private set; } = null!;
    protected UIA3Automation Auto { get; private set; } = null!;
    protected CalculatorPage Calc { get; private set; } = null!;

    [SetUp]
    public void SetUp()
    {
        Auto = new UIA3Automation();
        App  = Application.LaunchStoreApp(CalculatorAumid);

        // GetMainWindow returns as soon as the HWND is created; the UWP XAML tree is still
        // being inflated at that point. Use a 10 s budget for the window handle itself.
        var window = App.GetMainWindow(Auto, TimeSpan.FromSeconds(10))
            ?? throw new TimeoutException("Calculator main window did not appear within 10 s.");

        // Poll until the clear button is present — it is only in the tree once Standard mode
        // is fully rendered, so this acts as a reliable UI-ready gate.
        var readyResult = Retry.WhileNull(
            () => window.FindFirstDescendant(cf => cf.ByAutomationId("clearButton")),
            timeout: TimeSpan.FromSeconds(10),
            interval: TimeSpan.FromMilliseconds(200),
            throwOnTimeout: true,
            ignoreException: true);   // swallow transient COM exceptions during startup

        if (readyResult.Result is null)
            throw new TimeoutException("Calculator UI did not finish loading within 10 s.");

        Calc = new CalculatorPage(window);
        Calc.ClickClear();
    }

    [TearDown]
    public void TearDown()
    {
        try  { App?.Close(); }
        catch { /* swallow — process may already be gone */ }
        Auto?.Dispose();
    }
}
