using Common;

namespace Day2;

public class PuzzleRunner
{
    private static Result<string, Error> GetWaypoints()
    {
        if (!File.Exists("input.txt"))
        {
            return new Error
            {
                Message = "INPUT ERROR: input.txt not found"
            };
        }

        IEnumerable<string> lines = File.ReadLines("input.txt");

        if (lines.Count() != 1)
        {
            return new Error
            {
                Message = "INPUT ERROR: Input file has wrong number of lines!"
            };
        }

        return lines.ElementAt(0)
            .Replace('r', '1')
            .Replace('o', '2')
            .Replace('y', '3')
            .Replace('g', '4')
            .Replace('b', '5')
            .Replace('v', '6');
    }

    public static Result<int, Error> Part1()
    {
        Result<string, Error> result = GetWaypoints();

        if (!result.IsOk)
        {
            return result.Error;
        }

        string waypoints = result.Value;

        int lastWaypointInt = 1;
        int distance = 0;

        foreach (char nextWaypoint in waypoints)
        {
            int nextWaypointInt = int.Parse("" + nextWaypoint);

            int travelDistance = nextWaypointInt - lastWaypointInt;
            if (travelDistance <= 0)
            {
                travelDistance += 6;
            }

            distance += travelDistance;

            lastWaypointInt = nextWaypointInt;
        }

        return distance;
    }

    public static Result<int, Error> Part2()
    {
        Result<string, Error> result = GetWaypoints();

        if (!result.IsOk)
        {
            return result.Error;
        }

        string waypoints = result.Value;

        Dictionary<int, int> waypointCounts = [];

        foreach (char nextWaypoint in waypoints)
        {
            int nextWaypointInt = int.Parse("" + nextWaypoint);

            if (!waypointCounts.ContainsKey(nextWaypointInt))
            {
                waypointCounts[nextWaypointInt] = 0;
            }

            waypointCounts[nextWaypointInt] += 1;
        }

        int distance = 0;

        int lastWaypointInt = 0;

        if (waypointCounts.TryGetValue(1, out int value))
        {
            distance += value * 6;

            lastWaypointInt = 1;
        }

        if (waypointCounts.TryGetValue(6, out int value1))
        {
            distance += (value1 - 1) * 6;

            if (lastWaypointInt == 0 || lastWaypointInt == 1)
            {
                distance += 5;
            }

            if (lastWaypointInt != 1)
            {
                distance += 6 - (lastWaypointInt - 5);
            }

            lastWaypointInt = 6;
        }

        if (waypointCounts.TryGetValue(5, out int value2))
        {
            distance += (value2 - 1) * 6;

            if (lastWaypointInt == 0 || lastWaypointInt == 1)
            {
                distance += 4;
            }

            if (lastWaypointInt != 1)
            {
                distance += 6 - (lastWaypointInt - 5);
            }

            lastWaypointInt = 5;
        }

        if (waypointCounts.TryGetValue(4, out int value3))
        {
            distance += (value3 - 1) * 6;

            if (lastWaypointInt == 0 || lastWaypointInt == 1)
            {
                distance += 3;
            }

            if (lastWaypointInt != 1)
            {
                distance += 6 - (lastWaypointInt - 4);
            }

            lastWaypointInt = 4;
        }

        if (waypointCounts.TryGetValue(3, out int value4))
        {
            distance += (value4 - 1) * 6;

            if (lastWaypointInt == 0 || lastWaypointInt == 1)
            {
                distance += 2;
            }

            if (lastWaypointInt != 1)
            {
                distance += 6 - (lastWaypointInt - 3);
            }

            lastWaypointInt = 3;
        }

        if (waypointCounts.TryGetValue(2, out int value5))
        {
            distance += (value5 - 1) * 6;

            if (lastWaypointInt == 0 || lastWaypointInt == 1)
            {
                distance += 1;
            }

            if (lastWaypointInt != 1)
            {
                distance += 6 - (lastWaypointInt - 2);
            }
        }

        return distance;
    }
}
