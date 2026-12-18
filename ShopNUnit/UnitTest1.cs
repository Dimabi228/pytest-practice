using ShopLib;

namespace ShopNUnit;

[TestFixture]
public class Tests
{
    private Measurement[] _data = null!;

    [SetUp]
    public void Setup() => _data = Data();

    private static Measurement[] Data() => new[]
    {
        new Measurement("A", 2), new Measurement("A", 4),
        new Measurement("B", 6), new Measurement("B", 1), new Measurement("C", 5)
    };

    [TestCase("A", 0, true)]
    [TestCase("A", -1000, true)]
    [TestCase("A", 1000, true)]
    [TestCase("A", 1001, false)]
    public void Vld_Range(string sensor, int value, bool expected) =>
        Assert.That(Logic.Vld(new Measurement(sensor, value)), Is.EqualTo(expected));

    [Test] public void Vld_BlankSensorIsInvalid() => Assert.That(Logic.Vld(new Measurement(" ", 1)), Is.False);
    [Test] public void Vld_NullThrows() => Assert.Throws<ArgumentNullException>(() => Logic.Vld(null));

    [TestCase(499, "Normal")]
    [TestCase(500, "High")]
    [TestCase(501, "High")]
    public void Sts_AtThreshold(int value, string expected) =>
        Assert.That(Logic.Sts(new Measurement("A", value), 500), Is.EqualTo(expected));

    [Test] public void Sts_NegativeThresholdThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Sts(new Measurement("A", 1), -1));
    [Test] public void Sts_InvalidMeasurementThrows() => Assert.Throws<ArgumentException>(() => Logic.Sts(new Measurement("A", 1001), 5));

    [Test] public void Tot_SelectsValuesAtThreshold()
    {
        var result = Logic.Tot(new[] { new Measurement("A", 499), new Measurement("B", 500), new Measurement("C", 501) }, 500);
        Assert.That(result, Is.EqualTo((2, 1001)));
    }
    [Test] public void Tot_NoMatchesReturnsZeroes() => Assert.That(Logic.Tot(new[] { new Measurement("A", 1) }, 2), Is.EqualTo((0, 0)));
    [Test] public void Tot_EmptyReturnsZeroes() => Assert.That(Logic.Tot(Array.Empty<Measurement>(), 0), Is.EqualTo((0, 0)));
    [Test] public void Tot_NullThrows() => Assert.Throws<ArgumentNullException>(() => Logic.Tot(null!, 1));

    [Test] public void Win_ReturnsAllConsecutiveSums()
    {
        var source = Data();
        var result = Logic.Win(source, 3);
        Assert.That(result, Is.EqualTo(new[] { 12, 11, 12 }));
        Assert.That(source.Select(x => x.Value), Is.EqualTo(new[] { 2, 4, 6, 1, 5 }));
        Assert.That((object)result, Is.Not.SameAs((object)source));
    }
    [TestCase(1, new[] { 2, 4, 6, 1, 5 })]
    [TestCase(5, new[] { 18 })]
    public void Win_BoundaryLengths(int k, int[] expected) => Assert.That(Logic.Win(Data(), k), Is.EqualTo(expected));
    [Test] public void Win_KLargerThanInputReturnsEmpty() => Assert.That(Logic.Win(Data(), 6), Is.Empty);
    [Test] public void Win_NonPositiveKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Win(Data(), 0));
    [Test] public void Win_NullThrows() => Assert.Throws<ArgumentNullException>(() => Logic.Win(null!, 1));

    [Test] public void MaxWin_ReturnsFirstWindowWithLargestSum() => Assert.That(Logic.MaxWin(Data(), 2), Is.EqualTo(1));
    [Test] public void MaxWin_TieChoosesFirst() => Assert.That(Logic.MaxWin(new[] { new Measurement("A", 3), new Measurement("A", 1), new Measurement("A", 3) }, 2), Is.EqualTo(0));
    [Test] public void MaxWin_NoFullWindowReturnsMinusOne() => Assert.That(Logic.MaxWin(Data(), 6), Is.EqualTo(-1));
    [Test] public void MaxWin_InvalidKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => Logic.MaxWin(Data(), -1));

    [Test] public void Tot_NegativeThresholdThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Tot(Data(), -1));

    [Test] public void Tot_InvalidMeasurementThrows() =>
        Assert.Throws<ArgumentException>(() => Logic.Tot(new[] { new Measurement("A", 1001) }, 1));

    [Test] public void Win_NegativeKThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Win(Data(), -1));

    [Test] public void Win_NullMeasurementThrows() =>
        Assert.Throws<ArgumentException>(() => Logic.Win(new Measurement[] { new("A", 1), null! }, 1));
}
