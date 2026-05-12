using FlaUI.Core;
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

    protected Application App        { get; private set; } = null!;
    protected UIA3Automation Auto    { get; private set; } = null!;
    protected CalculatorPage Calc    { get; private set; } = null!;

    [SetUp]
    public void SetUp()
    {
        Auto = new UIA3Automation();
        App  = Application.LaunchStoreApp(CalculatorAumid);

        var window = App.GetMainWindow(Auto, TimeSpan.FromSeconds(10))
            ?? throw new TimeoutException("Calculator main window did not appear within the timeout.");

        Calc = new CalculatorPage(window);

        // Guarantee a clean slate regardless of any prior state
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
