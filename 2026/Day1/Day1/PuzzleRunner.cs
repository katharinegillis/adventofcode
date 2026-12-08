using Common;

namespace Day1;

public class PuzzleRunner
{
    private static Result<Dictionary<string, int>, Error> GetIdsWithCount()
    {
        if (!File.Exists("input.txt"))
        {
            return new Error
            {
                Message = "INPUT ERROR: input.txt not found"
            };
        }

        IEnumerable<string> lines = File.ReadLines("input.txt");

        Dictionary<string, int> idsWithCount = [];

        foreach (string line in lines)
        {
            if (!idsWithCount.TryGetValue(line, out int value))
            {
                value = 0;
                idsWithCount[line] = value;
            }

            idsWithCount[line] = ++value;
        }

        return idsWithCount;
    }

    public static Result<int, Error> Part1()
    {
        Result<Dictionary<string, int>, Error> result = GetIdsWithCount();

        if (!result.IsOk)
        {
            return result.Error;
        }

        Dictionary<string, int> idsWithCount = result.Value;

        IEnumerable<KeyValuePair<string, int>> sortedIdsWithCount = from entry in idsWithCount orderby entry.Value descending select entry;

        KeyValuePair<string, int> first = sortedIdsWithCount.ElementAt(0);
        KeyValuePair<string, int> second = sortedIdsWithCount.ElementAt(1);
        KeyValuePair<string, int> third = sortedIdsWithCount.ElementAt(2);
        KeyValuePair<string, int> fourth = sortedIdsWithCount.ElementAt(3);

        if (fourth.Value == third.Value)
        {
            return new Error
            {
                Message = "INPUT ERROR: Third and fourth ids have the same count, can't order these!"
            };
        }

        return int.Parse(first.Key) * int.Parse(second.Key) * int.Parse(third.Key);
    }

    public static Result<int, Error> Part2()
    {
        Result<Dictionary<string, int>, Error> result = GetIdsWithCount();

        if (!result.IsOk)
        {
            return result.Error;
        }

        Dictionary<string, int> idsWithCount = result.Value;

        IEnumerable<KeyValuePair<string, int>> sortedIdsWithCount = from entry in idsWithCount orderby entry.Value ascending select entry;

        KeyValuePair<string, int> first = sortedIdsWithCount.ElementAt(0);
        KeyValuePair<string, int> second = sortedIdsWithCount.ElementAt(1);
        KeyValuePair<string, int> third = sortedIdsWithCount.ElementAt(2);
        KeyValuePair<string, int> fourth = sortedIdsWithCount.ElementAt(3);

        if (fourth.Value == third.Value)
        {
            return new Error
            {
                Message = "INPUT ERROR: Third and fourth ids have the same count, can't order these!"
            };
        }

        return int.Parse(first.Key) * int.Parse(second.Key) * int.Parse(third.Key);
    }
}
