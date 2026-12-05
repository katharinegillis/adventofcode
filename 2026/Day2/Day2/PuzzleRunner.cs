using Common;

namespace Day2;

public class PuzzleRunner
{
    private Result<string, Error> GetWaypoints()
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

    public Result<int, Error> Part1()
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
            int nextWaypointInt = Int32.Parse("" + nextWaypoint);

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

    public Result<int, Error> Part2()
    {
        Result<string, Error> result = GetWaypoints();

        if (!result.IsOk)
        {
            return result.Error;
        }

        string waypoints = result.Value;

        Dictionary<int, int> waypointCounts = new Dictionary<int, int>();

        foreach (char nextWaypoint in waypoints)
        {
            int nextWaypointInt = Int32.Parse("" + nextWaypoint);

            if (!waypointCounts.ContainsKey(nextWaypointInt))
            {
                waypointCounts[nextWaypointInt] = 0;
            }

            waypointCounts[nextWaypointInt] += 1;
        }

        int distance = 0;

        int lastWaypointInt = 0;

        if (waypointCounts.ContainsKey(1))
        {
            distance += (waypointCounts[1]) * 6;

            lastWaypointInt = 1;
        }

        if (waypointCounts.ContainsKey(6))
        {
            distance += (waypointCounts[6] - 1) * 6;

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

        if (waypointCounts.ContainsKey(5))
        {
            distance += (waypointCounts[5] - 1) * 6;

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

        if (waypointCounts.ContainsKey(4))
        {
            distance += (waypointCounts[4] - 1) * 6;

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

        if (waypointCounts.ContainsKey(3))
        {
            distance += (waypointCounts[3] - 1) * 6;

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

        if (waypointCounts.ContainsKey(2))
        {
            distance += (waypointCounts[2] - 1) * 6;

            if (lastWaypointInt == 0 || lastWaypointInt == 1)
            {
                distance += 1;
            }

            if (lastWaypointInt != 1)
            {
                distance += 6 - (lastWaypointInt - 2);
            }

            lastWaypointInt = 2;
        }

        return distance;
    }
}
