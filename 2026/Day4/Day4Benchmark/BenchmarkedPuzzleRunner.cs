using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using Common;
using Day4;

namespace Day4Benchmark;

[SimpleJob(RuntimeMoniker.NativeAot10_0)]
[MinColumn, MaxColumn, MeanColumn, MedianColumn]
[UnicodeConsoleLogger]
public class BenchmarkedPuzzleRunner
{
    [Benchmark]
    public Result<int, Error> Part1() => PuzzleRunner.Part1();

    [Benchmark]
    public Result<int, Error> Part2() => PuzzleRunner.Part2();
}
