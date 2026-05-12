using WindowsCalculatorTest.Infrastructure;

namespace WindowsCalculatorTest.Tests;

[TestFixture]
[Description("Covers division scenarios in Windows Calculator Standard mode.")]
public class DivisionTests : CalculatorFixture
{
    [Test]
    [Description("Even division should display a whole-number result with no decimal point.")]
    public void Divide_EvenDivision_ReturnsWholeNumber()
    {
        Calc.EnterNumber("10");
        Calc.ClickDivide();
        Calc.EnterNumber("2");
        Calc.ClickEquals();

        Assert.That(Calc.GetResult(), Is.EqualTo("5"));
    }

    [Test]
    [Description("1 ÷ 3 is a repeating decimal; the display must show at least the first four 3s.")]
    public void Divide_OneByThree_DisplaysRepeatingDecimal()
    {
        Calc.EnterNumber("1");
        Calc.ClickDivide();
        Calc.EnterNumber("3");
        Calc.ClickEquals();

        // We assert a prefix rather than the full string because the number of
        // decimal digits shown varies with the display width / Calculator version.
        Assert.That(Calc.GetResult(), Does.StartWith("0.3333"),
            "Expected result to begin with '0.3333' for 1 ÷ 3.");
    }

    [Test]
    [Description("22 ÷ 7 is a common rational approximation of π — non-integer, non-repeating display.")]
    public void Divide_TwentyTwoBySeven_DisplaysDecimalResult()
    {
        Calc.EnterNumber("22");
        Calc.ClickDivide();
        Calc.EnterNumber("7");
        Calc.ClickEquals();

        // 22/7 ≈ 3.142857…
        Assert.That(Calc.GetResult(), Does.StartWith("3.142857"),
            "Expected result to begin with '3.142857' for 22 ÷ 7.");
    }

    [Test]
    [Description("Division by zero must show an error string, not crash or freeze.")]
    public void Divide_ByZero_ShowsErrorMessage()
    {
        Calc.EnterNumber("5");
        Calc.ClickDivide();
        Calc.EnterNumber("0");
        Calc.ClickEquals();

        // Windows Calculator displays "Cannot divide by zero"
        var result = Calc.GetResult();
        Assert.That(result, Does.Contain("divide by zero").IgnoreCase
            .Or.Contain("undefined").IgnoreCase,
            $"Unexpected result for division by zero: '{result}'");
    }
}
