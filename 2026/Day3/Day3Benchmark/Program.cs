using BenchmarkDotNet.Running;

namespace Day3Benchmark;

class Program
{
    static void Main()
    {
        var summary = BenchmarkRunner.Run<BenchmarkedPuzzleRunner>();
    }
}
