using BenchmarkDotNet.Running;

namespace Day3Benchmark;

class Program
{
    static void Main()
    {
        BenchmarkRunner.Run<BenchmarkedPuzzleRunner>();
    }
}
