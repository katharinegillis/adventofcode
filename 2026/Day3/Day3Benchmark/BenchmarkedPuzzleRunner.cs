using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

using Common;
using Day3;

namespace Day3Benchmark;

[SimpleJob(RuntimeMoniker.NativeAot10_0)]
[MinColumn, MaxColumn, MeanColumn, MedianColumn]
[UnicodeConsoleLogger]
public class BenchmarkedPuzzleRunner
{
    [Benchmark]
#pragma warning disable CA1822
    public Result<int, Error> Part1() => PuzzleRunner.Part1();
#pragma warning restore CA1822

    [Benchmark]
#pragma warning disable CA1822
    public Result<int, Error> Part2() => PuzzleRunner.Part2();
#pragma warning restore CA1822
}
