using SlidingWindow;

namespace SlidingWindow.XUnitTests;

public sealed class WindowCalculatorTests
{
    private readonly Measurement[] _data;
    public WindowCalculatorTests() => _data = Data();
    private static Measurement[] Data() => new[]
    {
        new Measurement("A", 2), new Measurement("A", 4),
        new Measurement("B", 6), new Measurement("B", 1), new Measurement("C", 5)
    };

    [Theory]
    [InlineData("A", 0, true)]
    [InlineData("A", -1000, true)]
    [InlineData("A", 1000, true)]
    [InlineData("A", 1001, false)]
    public void IsValid_Range(string sensor, int value, bool expected) => Assert.Equal(expected, WindowCalculator.IsValid(new Measurement(sensor, value)));
    [Fact] public void IsValid_BlankSensorIsInvalid() => Assert.False(WindowCalculator.IsValid(new Measurement(" ", 1)));
    [Fact] public void IsValid_NullThrows() => Assert.Throws<ArgumentNullException>(() => WindowCalculator.IsValid(null));

    [Theory]
    [InlineData(499, "Normal")]
    [InlineData(500, "High")]
    [InlineData(501, "High")]
    public void GetStatus_AtThreshold(int value, string expected) => Assert.Equal(expected, WindowCalculator.GetStatus(new Measurement("A", value), 500));
    [Fact] public void GetStatus_NegativeThresholdThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.GetStatus(new Measurement("A", 1), -1));
    [Fact] public void GetStatus_InvalidMeasurementThrows() => Assert.Throws<ArgumentException>(() => WindowCalculator.GetStatus(new Measurement("A", 1001), 5));

    [Fact] public void Summarize_SelectsValuesAtThreshold()
    {
        var result = WindowCalculator.Summarize(new[] { new Measurement("A", 499), new Measurement("B", 500), new Measurement("C", 501) }, 500);
        Assert.Equal((2, 1001), result);
    }
    [Fact] public void Summarize_NoMatchesReturnsZeroes() => Assert.Equal((0, 0), WindowCalculator.Summarize(new[] { new Measurement("A", 1) }, 2));
    [Fact] public void Summarize_EmptyReturnsZeroes() => Assert.Equal((0, 0), WindowCalculator.Summarize(Array.Empty<Measurement>(), 0));
    [Fact] public void Summarize_NullThrows() => Assert.Throws<ArgumentNullException>(() => WindowCalculator.Summarize(null!, 1));

    [Fact] public void GetWindowSums_ReturnsSumsAndPreservesInput()
    {
        var source = Data(); var result = WindowCalculator.GetWindowSums(source, 3);
        Assert.Equal(new[] { 12, 11, 12 }, result);
        Assert.Equal(new[] { 2, 4, 6, 1, 5 }, source.Select(x => x.Value));
        Assert.NotSame(source, result);
    }
    [Theory]
    [InlineData(1, new[] { 2, 4, 6, 1, 5 })]
    [InlineData(5, new[] { 18 })]
    public void GetWindowSums_BoundaryLengths(int k, int[] expected) => Assert.Equal(expected, WindowCalculator.GetWindowSums(Data(), k));
    [Fact] public void GetWindowSums_KLargerThanInputReturnsEmpty() => Assert.Empty(WindowCalculator.GetWindowSums(Data(), 6));
    [Fact] public void GetWindowSums_NonPositiveKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.GetWindowSums(Data(), 0));
    [Fact] public void GetWindowSums_NullThrows() => Assert.Throws<ArgumentNullException>(() => WindowCalculator.GetWindowSums(null!, 1));

    [Fact] public void FindMaxWindowStart_ReturnsLargestWindowIndex() => Assert.Equal(1, WindowCalculator.FindMaxWindowStart(Data(), 2));
    [Fact] public void FindMaxWindowStart_TieChoosesFirst() => Assert.Equal(0, WindowCalculator.FindMaxWindowStart(new[] { new Measurement("A", 3), new Measurement("A", 1), new Measurement("A", 3) }, 2));
    [Fact] public void FindMaxWindowStart_NoFullWindowReturnsMinusOne() => Assert.Equal(-1, WindowCalculator.FindMaxWindowStart(Data(), 6));
    [Fact] public void FindMaxWindowStart_InvalidKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.FindMaxWindowStart(Data(), -1));
}
