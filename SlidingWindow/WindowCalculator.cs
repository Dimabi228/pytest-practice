namespace SlidingWindow;

public static class WindowCalculator
{
    public static int[] GetWindowSums(int[] values, int k)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (k <= 0) throw new ArgumentOutOfRangeException(nameof(k), "Длина окна должна быть больше нуля.");
        if (k > values.Length) return Array.Empty<int>();

        var sums = new int[values.Length - k + 1];
        int sum = 0;
        for (int i = 0; i < k; i++) sum += values[i];
        sums[0] = sum;
        for (int i = k; i < values.Length; i++)
        {
            sum += values[i] - values[i - k];
            sums[i - k + 1] = sum;
        }
        return sums;
    }

    public static int FindMaxWindowStart(int[] values, int k)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (k <= 0) throw new ArgumentOutOfRangeException(nameof(k), "Длина окна должна быть больше нуля.");
        if (k > values.Length) return -1;

        int bestStart = 0;
        int sum = 0;
        for (int i = 0; i < k; i++) sum += values[i];
        int bestSum = sum;
        for (int i = k; i < values.Length; i++)
        {
            sum += values[i] - values[i - k];
            if (sum > bestSum)
            {
                bestSum = sum;
                bestStart = i - k + 1;
            }
        }
        return bestStart;
    }
}

