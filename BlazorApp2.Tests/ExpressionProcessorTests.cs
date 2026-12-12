using System.Globalization;
using BlazorApp2.Services;

namespace BlazorApp2.Tests;

public class ExpressionProcessorTests
{
    [Theory]
    [InlineData("2 + 3", 5)]
    [InlineData("10 - 4", 6)]
    [InlineData("6 * 7", 42)]
    [InlineData("15 / 4", 3.75)]
    [InlineData("2 + 3 * 4", 14)]
    [InlineData("(2 + 3) * 4", 20)]
    [InlineData("-5 + 3", -2)]
    [InlineData("-(2 + 3)", -5)]
    [InlineData("2 * -3", -6)]
    public void Evaluate_BasicArithmeticAndPrecedence_ReturnsExpected(string expression, double expected)
    {
        var processor = new ExpressionProcessor(expression);

        double actual = processor.Evaluate();

        Assert.Equal(expected, actual, precision: 10);
    }

    [Theory]
    [InlineData("2 ^ 3", 8)]
    [InlineData("2 ^ 3 ^ 2", 512)]
    [InlineData("0 !", 1)]
    [InlineData("1 !", 1)]
    [InlineData("-1 !", -1)]
    [InlineData("5 !", 120)]
    [InlineData("2 ! 3", 6)]
    public void Evaluate_ExponentsAndFactorials_ReturnsExpected(string expression, double expected)
    {
        var processor = new ExpressionProcessor(expression);

        double actual = processor.Evaluate();

        Assert.Equal(expected, actual, precision: 10);
    }

    [Theory]
    [InlineData("2 ( 3 + 4 )", 14)]
    [InlineData("( 2 ) ( 3 )", 6)]
    [InlineData("2 π", Math.PI * 2)]
    [InlineData("π 2", Math.PI * 2)]
    [InlineData("2 e", Math.E * 2)]
    [InlineData("e ( 2 )", Math.E * 2)]
    [InlineData("√ ( 9 ) + 2 ^ 3", 11)]
    public void Evaluate_ImplicitMultiplicationAndConstants_ReturnsExpected(string expression, double expected)
    {
        var processor = new ExpressionProcessor(expression);

        double actual = processor.Evaluate();

        Assert.Equal(expected, actual, precision: 10);
    }

    [Theory]
    [InlineData("sin ( 0 )", 0)]
    [InlineData("cos ( 0 )", 1)]
    [InlineData("tan ( 0 )", 0)]
    [InlineData("ln ( e )", 1)]
    [InlineData("log ( 100 )", 2)]
    [InlineData("√ ( 16 )", 4)]
    public void Evaluate_ScientificFunctions_ReturnsExpected(string expression, double expected)
    {
        var processor = new ExpressionProcessor(expression);

        double actual = processor.Evaluate();

        Assert.Equal(expected, actual, precision: 10);
    }

    [Fact]
    public void Evaluate_DecimalNumbers_UsesInvariantCultureRegardlessOfLocale()
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

            var processor = new ExpressionProcessor("3.14 + 1.86");
            double actual = processor.Evaluate();

            Assert.Equal(5.0, actual, precision: 10);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void Evaluate_DivisionByZeroAndNegativeSqrt_ReturnInfinityAndNaN()
    {
        Assert.True(double.IsInfinity(new ExpressionProcessor("1 / 0").Evaluate()));
        Assert.True(double.IsNaN(new ExpressionProcessor("√ ( -1 )").Evaluate()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyOrWhitespace_ThrowsArgumentException(string expression)
    {
        Assert.Throws<ArgumentException>(() => new ExpressionProcessor(expression));
    }

    [Theory]
    [InlineData("( 2 + 3")]
    [InlineData("sin ( 5")]
    [InlineData("√ ( 9")]
    [InlineData("√ ( 9 ]")]
    [InlineData("sin 5")]
    [InlineData("√ 9")]
    [InlineData("foo ( 1 )")]
    [InlineData("2 + 3 )")]
    [InlineData(".")]
    [InlineData("1..2")]
    [InlineData("( -1 ) !")]
    [InlineData("2.5 !")]
    [InlineData("171 !")]
    [InlineData("100000 !")]
    public void Evaluate_InvalidSyntaxOrDomain_ThrowsInvalidOperationException(string expression)
    {
        var processor = new ExpressionProcessor(expression);

        Assert.Throws<InvalidOperationException>(() => processor.Evaluate());
    }
}