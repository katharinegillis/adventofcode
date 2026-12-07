using Common;
using Day4;

class Program
{
    static int Main()
    {
        PuzzleRunner runner = new();

        Result<int, Error> part1Result = runner.Part1();

        if (!part1Result.IsOk)
        {
            Console.WriteLine(part1Result.Error.Message);

            return 1;
        }

        Console.WriteLine("Part 1: {0}", part1Result.Value);

        Result<int, Error> part2Result = runner.Part2();

        if (!part2Result.IsOk)
        {
            Console.WriteLine(part2Result.Error.Message);

            return 1;
        }

        Console.WriteLine("Part 2: {0}", part2Result.Value);

        return 0;
    }
}
