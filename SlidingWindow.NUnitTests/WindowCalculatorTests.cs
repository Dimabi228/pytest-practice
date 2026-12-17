using SlidingWindow;

namespace SlidingWindow.NUnitTests;

[TestFixture]
public sealed class WindowCalculatorTests
{
    private Measurement[] _data = null!;
    [SetUp] public void Setup() => _data = Data();
    private static Measurement[] Data() => new[]
    {
        new Measurement("A", 2), new Measurement("A", 4),
        new Measurement("B", 6), new Measurement("B", 1), new Measurement("C", 5)
    };

    [TestCase("A", 0, true)]
    [TestCase("A", -1000, true)]
    [TestCase("A", 1000, true)]
    [TestCase("A", 1001, false)]
    public void IsValid_Range(string sensor, int value, bool expected) => Assert.That(WindowCalculator.IsValid(new Measurement(sensor, value)), Is.EqualTo(expected));
    [Test] public void IsValid_BlankSensorIsInvalid() => Assert.That(WindowCalculator.IsValid(new Measurement(" ", 1)), Is.False);
    [Test] public void IsValid_NullThrows() => Assert.Throws<ArgumentNullException>(() => WindowCalculator.IsValid(null));

    [TestCase(499, "Normal")]
    [TestCase(500, "High")]
    [TestCase(501, "High")]
    public void GetStatus_AtThreshold(int value, string expected) => Assert.That(WindowCalculator.GetStatus(new Measurement("A", value), 500), Is.EqualTo(expected));
    [Test] public void GetStatus_NegativeThresholdThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.GetStatus(new Measurement("A", 1), -1));
    [Test] public void GetStatus_InvalidMeasurementThrows() => Assert.Throws<ArgumentException>(() => WindowCalculator.GetStatus(new Measurement("A", 1001), 5));

    [Test] public void Summarize_SelectsValuesAtThreshold()
    {
        var result = WindowCalculator.Summarize(new[] { new Measurement("A", 499), new Measurement("B", 500), new Measurement("C", 501) }, 500);
        Assert.That(result, Is.EqualTo((2, 1001)));
    }
    [Test] public void Summarize_NoMatchesReturnsZeroes() => Assert.That(WindowCalculator.Summarize(new[] { new Measurement("A", 1) }, 2), Is.EqualTo((0, 0)));
    [Test] public void Summarize_EmptyReturnsZeroes() => Assert.That(WindowCalculator.Summarize(Array.Empty<Measurement>(), 0), Is.EqualTo((0, 0)));
    [Test] public void Summarize_NullThrows() => Assert.Throws<ArgumentNullException>(() => WindowCalculator.Summarize(null!, 1));

    [Test] public void GetWindowSums_ReturnsSumsAndPreservesInput()
    {
        var source = Data(); var result = WindowCalculator.GetWindowSums(source, 3);
        Assert.That(result, Is.EqualTo(new[] { 12, 11, 12 }));
        Assert.That(source.Select(x => x.Value), Is.EqualTo(new[] { 2, 4, 6, 1, 5 }));
        Assert.That((object)result, Is.Not.SameAs((object)source));
    }
    [TestCase(1, new[] { 2, 4, 6, 1, 5 })]
    [TestCase(5, new[] { 18 })]
    public void GetWindowSums_BoundaryLengths(int k, int[] expected) => Assert.That(WindowCalculator.GetWindowSums(Data(), k), Is.EqualTo(expected));
    [Test] public void GetWindowSums_KLargerThanInputReturnsEmpty() => Assert.That(WindowCalculator.GetWindowSums(Data(), 6), Is.Empty);
    [Test] public void GetWindowSums_NonPositiveKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.GetWindowSums(Data(), 0));
    [Test] public void GetWindowSums_NullThrows() => Assert.Throws<ArgumentNullException>(() => WindowCalculator.GetWindowSums(null!, 1));

    [Test] public void FindMaxWindowStart_ReturnsLargestWindowIndex() => Assert.That(WindowCalculator.FindMaxWindowStart(Data(), 2), Is.EqualTo(1));
    [Test] public void FindMaxWindowStart_TieChoosesFirst() => Assert.That(WindowCalculator.FindMaxWindowStart(new[] { new Measurement("A", 3), new Measurement("A", 1), new Measurement("A", 3) }, 2), Is.EqualTo(0));
    [Test] public void FindMaxWindowStart_NoFullWindowReturnsMinusOne() => Assert.That(WindowCalculator.FindMaxWindowStart(Data(), 6), Is.EqualTo(-1));
    [Test] public void FindMaxWindowStart_InvalidKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.FindMaxWindowStart(Data(), -1));
}
