using WindowsCalculatorTest.Infrastructure;

namespace WindowsCalculatorTest.Tests;

[TestFixture]
[Description("Covers addition scenarios in Windows Calculator Standard mode.")]
public class AdditionTests : CalculatorFixture
{
    [Test]
    [Description("Basic sanity: two single-digit operands.")]
    public void Add_TwoSingleDigitNumbers_ReturnsCorrectSum()
    {
        Calc.EnterNumber("2");
        Calc.ClickPlus();
        Calc.EnterNumber("3");
        Calc.ClickEquals();

        Assert.That(Calc.GetResult(), Is.EqualTo("5"));
    }

    [Test]
    [Description("Verifies multi-digit operand entry works correctly.")]
    public void Add_TwoMultiDigitNumbers_ReturnsCorrectSum()
    {
        Calc.EnterNumber("123");
        Calc.ClickPlus();
        Calc.EnterNumber("456");
        Calc.ClickEquals();

        Assert.That(Calc.GetResult(), Is.EqualTo("579"));
    }

    [Test]
    [Description("Pressing + between operands should chain: 1+2 gives 3, then +3 gives 6.")]
    public void Add_ThreeNumbersChained_AccumulatesCorrectly()
    {
        Calc.EnterNumber("1");
        Calc.ClickPlus();
        Calc.EnterNumber("2");
        Calc.ClickPlus();   // triggers intermediate evaluation: 1+2 = 3
        Calc.EnterNumber("3");
        Calc.ClickEquals();

        Assert.That(Calc.GetResult(), Is.EqualTo("6"));
    }

    [Test]
    [Description("Adding zero should leave the first operand unchanged.")]
    public void Add_Zero_ReturnsOriginalNumber()
    {
        Calc.EnterNumber("42");
        Calc.ClickPlus();
        Calc.EnterNumber("0");
        Calc.ClickEquals();

        Assert.That(Calc.GetResult(), Is.EqualTo("42"));
    }
}
