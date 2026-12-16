using System.Diagnostics;

namespace PerlinNoiseTset;

public static class AppTime
{
    private static readonly Stopwatch Clock = Stopwatch.StartNew();
    public static double Now => Clock.Elapsed.TotalSeconds;
}
