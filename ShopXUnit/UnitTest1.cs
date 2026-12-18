using ShopLib;

namespace ShopXUnit;

public class Tests
{
    private Measurement[] _data = null!;

    public Tests() => _data = Data();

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
    public void Vld_Range(string sensor, int value, bool expected) =>
        Assert.Equal(expected, Logic.Vld(new Measurement(sensor, value)));

    [Fact] public void Vld_BlankSensorIsInvalid() => Assert.False(Logic.Vld(new Measurement(" ", 1)));
    [Fact] public void Vld_NullThrows() => Assert.Throws<ArgumentNullException>(() => Logic.Vld(null));

    [Theory]
    [InlineData(499, "Normal")]
    [InlineData(500, "High")]
    [InlineData(501, "High")]
    public void Sts_AtThreshold(int value, string expected) =>
        Assert.Equal(expected, Logic.Sts(new Measurement("A", value), 500));

    [Fact] public void Sts_NegativeThresholdThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Sts(new Measurement("A", 1), -1));
    [Fact] public void Sts_InvalidMeasurementThrows() => Assert.Throws<ArgumentException>(() => Logic.Sts(new Measurement("A", 1001), 5));

    [Fact] public void Tot_SelectsValuesAtThreshold()
    {
        var result = Logic.Tot(new[] { new Measurement("A", 499), new Measurement("B", 500), new Measurement("C", 501) }, 500);
        Assert.Equal((2, 1001), result);
    }
    [Fact] public void Tot_NoMatchesReturnsZeroes() => Assert.Equal((0, 0), Logic.Tot(new[] { new Measurement("A", 1) }, 2));
    [Fact] public void Tot_EmptyReturnsZeroes() => Assert.Equal((0, 0), Logic.Tot(Array.Empty<Measurement>(), 0));
    [Fact] public void Tot_NullThrows() => Assert.Throws<ArgumentNullException>(() => Logic.Tot(null!, 1));

    [Fact] public void Win_ReturnsAllConsecutiveSums()
    {
        var source = Data();
        var result = Logic.Win(source, 3);
        Assert.Equal(new[] { 12, 11, 12 }, result);
        Assert.Equal(new[] { 2, 4, 6, 1, 5 }, source.Select(x => x.Value));
        Assert.NotSame(source, result);
    }
    [Theory]
    [InlineData(1, new[] { 2, 4, 6, 1, 5 })]
    [InlineData(5, new[] { 18 })]
    public void Win_BoundaryLengths(int k, int[] expected) => Assert.Equal(expected, Logic.Win(Data(), k));
    [Fact] public void Win_KLargerThanInputReturnsEmpty() => Assert.Empty(Logic.Win(Data(), 6));
    [Fact] public void Win_NonPositiveKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Win(Data(), 0));
    [Fact] public void Win_NullThrows() => Assert.Throws<ArgumentNullException>(() => Logic.Win(null!, 1));

    [Fact] public void MaxWin_ReturnsFirstWindowWithLargestSum() => Assert.Equal(1, Logic.MaxWin(Data(), 2));
    [Fact] public void MaxWin_TieChoosesFirst() => Assert.Equal(0, Logic.MaxWin(new[] { new Measurement("A", 3), new Measurement("A", 1), new Measurement("A", 3) }, 2));
    [Fact] public void MaxWin_NoFullWindowReturnsMinusOne() => Assert.Equal(-1, Logic.MaxWin(Data(), 6));
    [Fact] public void MaxWin_InvalidKThrows() => Assert.Throws<ArgumentOutOfRangeException>(() => Logic.MaxWin(Data(), -1));

    [Fact] public void Tot_NegativeThresholdThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Tot(Data(), -1));

    [Fact] public void Tot_InvalidMeasurementThrows() =>
        Assert.Throws<ArgumentException>(() => Logic.Tot(new[] { new Measurement("A", 1001) }, 1));

    [Fact] public void Win_NegativeKThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Logic.Win(Data(), -1));

    [Fact] public void Win_NullMeasurementThrows() =>
        Assert.Throws<ArgumentException>(() => Logic.Win(new Measurement[] { new("A", 1), null! }, 1));
}
