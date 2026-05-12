using FlaUI.Core.AutomationElements;

namespace WindowsCalculatorTest.Pages;

/// <summary>
/// Page object for the Windows Calculator Standard mode UI.
/// All selectors use AutomationId, which is stable across locale and theme changes.
/// </summary>
public class CalculatorPage
{
    private readonly Window _window;

    public CalculatorPage(Window window) => _window = window;

    // --- Display ---

    /// <summary>
    /// Returns the current result text, stripping the accessibility prefix "Display is " when present.
    /// </summary>
    public string GetResult()
    {
        var element = _window.FindFirstDescendant(cf => cf.ByAutomationId("CalculatorResults"))
            ?? throw new InvalidOperationException("CalculatorResults element not found.");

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

    public void ClickPlus()    => ClickButton("plusButton");
    public void ClickDivide()  => ClickButton("divideButton");
    public void ClickEquals()  => ClickButton("equalButton");
    public void ClickClear()   => ClickButton("clearButton");

    // --- Helpers ---

    private void ClickButton(string automationId)
    {
        var element = _window.FindFirstDescendant(cf => cf.ByAutomationId(automationId))
            ?? throw new InvalidOperationException($"Button with AutomationId '{automationId}' not found.");
        element.AsButton().Click();
    }
}
