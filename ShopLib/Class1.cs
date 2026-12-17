namespace ShopLib;

/// <summary>Одно измерение датчика.</summary>
public sealed record Measurement(string Sensor, int Value);

/// <summary>Правила обработки последовательности измерений (вариант 18).</summary>
public static class Logic
{
    public static bool Vld(Measurement? measurement)
    {
        if (measurement is null) throw new ArgumentNullException(nameof(measurement));
        return !string.IsNullOrWhiteSpace(measurement.Sensor)
            && measurement.Value is >= -1000 and <= 1000;
    }

    public static string Sts(Measurement? measurement, int threshold)
    {
        if (measurement is null) throw new ArgumentNullException(nameof(measurement));
        if (threshold < 0) throw new ArgumentOutOfRangeException(nameof(threshold));
        if (!Vld(measurement)) throw new ArgumentException("Недопустимое измерение.", nameof(measurement));
        return measurement.Value >= threshold ? "High" : "Normal";
    }

    public static (int Cnt, int Sm) Tot(Measurement[] measurements, int threshold)
    {
        ArgumentNullException.ThrowIfNull(measurements);
        if (threshold < 0) throw new ArgumentOutOfRangeException(nameof(threshold));
        int count = 0, sum = 0;
        foreach (var measurement in measurements)
        {
            if (measurement is null || !Vld(measurement))
                throw new ArgumentException("Набор содержит недопустимое измерение.", nameof(measurements));
            if (measurement.Value >= threshold) { count++; sum += measurement.Value; }
        }
        return (count, sum);
    }

    public static int[] Win(Measurement[] measurements, int k)
    {
        ValidateSequence(measurements);
        if (k <= 0) throw new ArgumentOutOfRangeException(nameof(k));
        if (k > measurements.Length) return Array.Empty<int>();
        var sums = new int[measurements.Length - k + 1];
        int running = 0;
        for (int i = 0; i < k; i++) running += measurements[i].Value;
        sums[0] = running;
        for (int start = 1; start < sums.Length; start++)
        {
            running += measurements[start + k - 1].Value - measurements[start - 1].Value;
            sums[start] = running;
        }
        return sums;
    }

    public static int MaxWin(Measurement[] measurements, int k)
    {
        var sums = Win(measurements, k);
        if (sums.Length == 0) return -1;
        int best = 0;
        for (int i = 1; i < sums.Length; i++)
            if (sums[i] > sums[best]) best = i;
        return best;
    }

    private static void ValidateSequence(Measurement[] measurements)
    {
        ArgumentNullException.ThrowIfNull(measurements);
        foreach (var measurement in measurements)
            if (measurement is null || !Vld(measurement))
                throw new ArgumentException("Набор содержит недопустимое измерение.", nameof(measurements));
    }
}
