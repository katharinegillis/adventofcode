using Common;

namespace Day3;

public class PuzzleRunner
{
    private Result<List<List<char>>, Error> GetMap()
    {
        if (!File.Exists("input.txt"))
        {
            return new Error
            {
                Message = "INPUT ERROR: input.txt not found"
            };
        }

        List<List<char>> map = new List<List<char>>();

        IEnumerable<string> lines = File.ReadLines("input.txt");

        foreach (string line in lines)
        {
            map.Add(line.ToCharArray().ToList());
        }

        return map;
    }

    public Result<int, Error> Part1()
    {
        Result<List<List<char>>, Error> result = GetMap();

        if (!result.IsOk)
        {
            return result.Error;
        }

        List<List<char>> map = result.Value;

        int yLength = map.Count();
        int xLength = map[0].Count();

        int numSquares = 0;

        for (int y = 0; y < yLength - 1; y++)
        {
            for (int x = 0; x < xLength - 1; x++)
            {
                if (map[y][x] == '.')
                {
                    continue;
                }

                for (int remainingY = yLength - 1 - y; remainingY > 0; remainingY--)
                {
                    if (x + remainingY < xLength && y + remainingY < yLength && map[y][x + remainingY] == '#' && map[y + remainingY][x] == '#' && map[y + remainingY][x + remainingY] == '#')
                    {
                        numSquares++;
                    }
                }
            }
        }

        return numSquares;
    }

    public Result<int, Error> Part2()
    {
        Result<List<List<char>>, Error> result = GetMap();

        if (!result.IsOk)
        {
            return result.Error;
        }

        List<List<char>> map = result.Value;

        int yLength = map.Count();
        int xLength = map[0].Count();

        int numSquares = 0;

        for (int y = 0; y < yLength - 1; y++)
        {
            for (int x = 0; x < xLength - 1; x++)
            {
                if (map[y][x] == '.')
                {
                    continue;
                }

                for (int remainingY = yLength - 1 - y; remainingY > 0; remainingY--)
                {
                    int xShift = remainingY;
                    int yShift = 0;

                    while (xShift > 0)
                    {
                        int topRightX = x + xShift;
                        int topRightY = y + yShift;
                        int bottomRightX = topRightX - yShift;
                        int bottomRightY = topRightY + xShift;
                        int bottomLeftX = bottomRightX - xShift;
                        int bottomLeftY = bottomRightY - yShift;

                        if (
                            topRightX >= xLength || topRightY >= yLength || bottomRightX >= xLength || bottomRightY >= yLength || bottomLeftX >= xLength || bottomLeftY >= yLength
                            || topRightX < 0 || topRightY < 0 || bottomRightX < 0 || bottomRightY < 0 || bottomLeftX < 0 || bottomLeftY < 0
                        )
                        {
                            xShift -= 1;
                            yShift += 1;
                            continue;
                        }

                        if (map[topRightY][topRightX] == '#' && map[bottomRightY][bottomRightX] == '#' && map[bottomLeftY][bottomLeftX] == '#')
                        {
                            numSquares += 1;
                        }

                        xShift -= 1;
                        yShift += 1;
                    }
                }
            }
        }

        return numSquares;
    }
}
