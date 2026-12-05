using BenchmarkDotNet.Running;

namespace Day2Benchmark;

class Program
{
    static void Main()
    {
        var summary = BenchmarkRunner.Run<BenchmarkedPuzzleRunner>();
    }
}
