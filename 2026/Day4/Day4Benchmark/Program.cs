using BenchmarkDotNet.Running;

namespace Day4Benchmark;

class Program
{
    static void Main()
    {
        BenchmarkRunner.Run<BenchmarkedPuzzleRunner>();
    }
}
