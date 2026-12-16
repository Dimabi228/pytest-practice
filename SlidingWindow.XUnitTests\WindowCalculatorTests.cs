using SlidingWindow;

namespace SlidingWindow.XUnitTests;

public sealed class WindowCalculatorTests
{
    private readonly int[] _values;
    public WindowCalculatorTests() => _values = new[] { 1, 2, 3, 4, 5 };

    [Theory]
    [InlineData(1, new[] { 1, 2, 3, 4, 5 })]
    [InlineData(2, new[] { 3, 5, 7, 9 })]
    [InlineData(3, new[] { 6, 9, 12 })]
    [InlineData(5, new[] { 15 })]
    [InlineData(6, new int[0])]
    public void GetWindowSums_ReturnsExpected(int k, int[] expected) =>
        Assert.Equal(expected, WindowCalculator.GetWindowSums(_values, k));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetWindowSums_NonPositiveK_Throws(int k) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.GetWindowSums(_values, k));

    [Fact]
    public void GetWindowSums_NullInput_Throws() =>
        Assert.Throws<ArgumentNullException>(() => WindowCalculator.GetWindowSums(null!, 1));

    [Theory]
    [InlineData(1, 4)]
    [InlineData(2, 3)]
    [InlineData(3, 2)]
    [InlineData(5, 0)]
    [InlineData(6, -1)]
    public void FindMaxWindowStart_ReturnsExpected(int k, int expected) =>
        Assert.Equal(expected, WindowCalculator.FindMaxWindowStart(_values, k));

    [Fact]
    public void FindMaxWindowStart_TieUsesFirstWindow()
    {
        Assert.Equal(0, WindowCalculator.FindMaxWindowStart(new[] { 5, 0, 5 }, 2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void FindMaxWindowStart_NonPositiveK_Throws(int k) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.FindMaxWindowStart(_values, k));

    [Fact]
    public void FindMaxWindowStart_NullInput_Throws() =>
        Assert.Throws<ArgumentNullException>(() => WindowCalculator.FindMaxWindowStart(null!, 1));
}
