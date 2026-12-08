using BenchmarkDotNet.Running;

namespace Day2Benchmark;

class Program
{
    static void Main()
    {
        BenchmarkRunner.Run<BenchmarkedPuzzleRunner>();
    }
}
