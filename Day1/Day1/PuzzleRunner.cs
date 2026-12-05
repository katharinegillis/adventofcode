using Common;

namespace Day1;

public class PuzzleRunner
{
    private Result<Dictionary<string, int>, Error> GetIdsWithCount()
    {
        if (!File.Exists("input.txt"))
        {
            return new Error
            {
                Message = "INPUT ERROR: input.txt not found"
            };
        }

        IEnumerable<string> lines = File.ReadLines("input.txt");

        Dictionary<string, int> idsWithCount = new Dictionary<string, int>();

        foreach (string line in lines)
        {
            if (!idsWithCount.ContainsKey(line))
            {
                idsWithCount[line] = 0;
            }

            idsWithCount[line]++;
        }

        return idsWithCount;
    }

    public Result<int, Error> Part1()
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

        return Int32.Parse(first.Key) * Int32.Parse(second.Key) * Int32.Parse(third.Key);
    }

    public Result<int, Error> Part2()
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

        return Int32.Parse(first.Key) * Int32.Parse(second.Key) * Int32.Parse(third.Key);
    }
}
