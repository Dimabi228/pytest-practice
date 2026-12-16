using SlidingWindow;

namespace SlidingWindow.NUnitTests;

public sealed class WindowCalculatorTests
{
    private int[] _values = null!;
    [SetUp]
    public void SetUp() => _values = new[] { 1, 2, 3, 4, 5 };

    [TestCase(1, new[] { 1, 2, 3, 4, 5 })]
    [TestCase(2, new[] { 3, 5, 7, 9 })]
    [TestCase(3, new[] { 6, 9, 12 })]
    [TestCase(5, new[] { 15 })]
    [TestCase(6, new int[0])]
    public void GetWindowSums_ReturnsExpected(int k, int[] expected) =>
        Assert.That(WindowCalculator.GetWindowSums(_values, k), Is.EqualTo(expected));

    [TestCase(0)]
    [TestCase(-1)]
    public void GetWindowSums_NonPositiveK_Throws(int k) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.GetWindowSums(_values, k));

    [Test]
    public void GetWindowSums_NullInput_Throws() =>
        Assert.Throws<ArgumentNullException>(() => WindowCalculator.GetWindowSums(null!, 1));

    [TestCase(1, 4)]
    [TestCase(2, 3)]
    [TestCase(3, 2)]
    [TestCase(5, 0)]
    [TestCase(6, -1)]
    public void FindMaxWindowStart_ReturnsExpected(int k, int expected) =>
        Assert.That(WindowCalculator.FindMaxWindowStart(_values, k), Is.EqualTo(expected));

    [Test]
    public void FindMaxWindowStart_TieUsesFirstWindow() =>
        Assert.That(WindowCalculator.FindMaxWindowStart(new[] { 5, 0, 5 }, 2), Is.EqualTo(0));

    [TestCase(0)]
    [TestCase(-2)]
    public void FindMaxWindowStart_NonPositiveK_Throws(int k) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => WindowCalculator.FindMaxWindowStart(_values, k));

    [Test]
    public void FindMaxWindowStart_NullInput_Throws() =>
        Assert.Throws<ArgumentNullException>(() => WindowCalculator.FindMaxWindowStart(null!, 1));
}
