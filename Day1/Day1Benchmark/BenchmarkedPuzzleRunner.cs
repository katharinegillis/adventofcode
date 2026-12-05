using BenchmarkDotNet.Attributes;

using Common;
using Day1;

namespace Day1Benchmark;

public class BenchmarkedPuzzleRunner
{
    [Benchmark]
    public Result<int, Error> Part1() => (new PuzzleRunner()).Part1();

    [Benchmark]
    public Result<int, Error> Part2() => (new PuzzleRunner()).Part2();
}
