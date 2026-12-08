using BenchmarkDotNet.Running;

namespace Day1Benchmark;

class Program
{
    static void Main()
    {
        BenchmarkRunner.Run<BenchmarkedPuzzleRunner>();
    }
}
