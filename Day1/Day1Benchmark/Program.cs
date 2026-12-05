using BenchmarkDotNet.Running;

namespace Day1Benchmark;

class Program
{
    static void Main()
    {
        var summary = BenchmarkRunner.Run<BenchmarkedPuzzleRunner>();
    }
}
