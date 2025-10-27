var tests = new[]
       {
            ([1,5,11,20], [4,8,15], 5),
            ([0,1000],    [500],    500),
            ([10],        [10],     0),
            (new[] {1,2,3},     new[] {100},    97)   // 100-3
        };

foreach (var (L, T, expected) in tests)
{
    var ans = RadioCoverage.MinRadius(L, T);
    Console.WriteLine($"{ans}  {(ans == expected ? "OK" : "FAIL")} (expected {expected})");
}

public class RadioCoverage
{
    // Check whether radius R covers every listener
    private static bool CanCover(int R, int[] listeners, int[] towers)
    {
        var L = listeners.OrderBy(x => x).ToArray();
        var i = 0;                     // next listener to cover
        foreach (int t in towers.OrderBy(x => x))
        {
            // advance over all listeners covered by this tower
            while (i < L.Length && L[i] <= t + R)
                i++;
            if (i == L.Length) return true;
        }
        return false;
    }

    public static int MinRadius(int[] listeners, int[] towers)
    {
        if (listeners.Length == 0) return 0;

        // binary search on radius R
        var lo = 0;
        var hi = 1000; // max possible distance on the line
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            if (CanCover(mid, listeners, towers))
                hi = mid;
            else
                lo = mid + 1;
        }
        return lo;
    }
}