using Common;
using Day1;

class Program
{
    static int Main()
    {
        Result<int, Error> part1Result = PuzzleRunner.Part1();

        if (!part1Result.IsOk)
        {
            Console.WriteLine(part1Result.Error.Message);

            return 1;
        }

        Console.WriteLine("Part 1: {0}", part1Result.Value);

        Result<int, Error> part2Result = PuzzleRunner.Part2();

        if (!part2Result.IsOk)
        {
            Console.WriteLine(part2Result.Error.Message);

            return 1;
        }

        Console.WriteLine("Part 2: {0}", part2Result.Value);

        return 0;
    }
}
