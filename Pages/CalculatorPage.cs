using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;

namespace WindowsCalculatorTest.Pages;

public class CalculatorPage
{
    private static readonly TimeSpan ElementTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan PollInterval   = TimeSpan.FromMilliseconds(100);

    private readonly Window _window;

    public CalculatorPage(Window window) => _window = window;

    // --- Display ---

    /// <summary>
    /// Returns the current result text, stripping the UIA accessibility prefix "Display is " when present.
    /// </summary>
    public string GetResult()
    {
        var element = FindElement("CalculatorResults");
        Wait.UntilResponsive(element);
        var raw = element.Name ?? string.Empty;
        const string prefix = "Display is ";
        return raw.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? raw[prefix.Length..].Trim()
            : raw.Trim();
    }

    // --- Input ---

    /// <summary>
    /// Enters a non-negative integer by clicking individual digit buttons.
    /// </summary>
    public void EnterNumber(string number)
    {
        foreach (var ch in number)
        {
            if (!char.IsDigit(ch))
                throw new ArgumentException($"EnterNumber only supports digit characters, got '{ch}'.");
            ClickButton($"num{ch}Button");
        }
    }

    // --- Operators ---

    public void ClickPlus()   => ClickButton("plusButton");
    public void ClickDivide() => ClickButton("divideButton");
    public void ClickEquals() => ClickButton("equalButton");
    public void ClickClear()  => ClickButton("clearButton");

    // --- Helpers ---

    /// <summary>
    /// Polls for the element until it appears in the tree. Handles the brief window where the
    /// UWP XAML tree is still inflating after a button click or app launch.
    /// </summary>
    private AutomationElement FindElement(string automationId)
    {
        var result = Retry.WhileNull(
            () => _window.FindFirstDescendant(cf => cf.ByAutomationId(automationId)),
            timeout: ElementTimeout,
            interval: PollInterval,
            throwOnTimeout: true,
            ignoreException: true);   // swallow COM exceptions during XAML inflation

        return result.Result
            ?? throw new InvalidOperationException(
                $"Element '{automationId}' was not found within {ElementTimeout.TotalSeconds}s.");
    }

    /// <summary>
    /// Finds the element, waits until it becomes enabled, clicks it, then drains the Windows
    /// message queue so the next call sees up-to-date UI state.
    /// </summary>
    private void ClickButton(string automationId)
    {
        var element = FindElement(automationId);

        // Buttons can be transiently disabled (e.g. clearButton briefly during app startup)
        Retry.WhileTrue(
            () => element.IsOffscreen,
            timeout: ElementTimeout,
            interval: PollInterval,
            throwOnTimeout: true);

        Wait.UntilResponsive(element);

        element.Focus();
        element.AsButton().Click();

        // Ensure Windows has finished processing the click before the next UI interaction
        Wait.UntilInputIsProcessed();
    }
}
