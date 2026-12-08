using Common;

namespace Day4;

public class PuzzleRunner
{
    public static Result<IEnumerable<string>, Error> GetBarcodes()
    {
        if (!File.Exists("input.txt"))
        {
            return new Error
            {
                Message = "INPUT ERROR: input.txt not found"
            };
        }

        return Result<IEnumerable<string>, Error>.Ok(File.ReadLines("input.txt"));
    }

    private static int FindLeastInstructionsForBarcodes(IEnumerable<string> barcodes)
    {
        int instructionCount = 0;

        foreach (string barcode in barcodes)
        {
            string baseInstructionSet = "";

            for (int i = 0; i < barcode.Length; i++)
            {
                baseInstructionSet += barcode[i];

                List<char> testInstructionSet = [.. baseInstructionSet];

                int testInstructionSetIndex = 0;
                bool found = true;

                for (int j = i + 1; j < barcode.Length; j++)
                {
                    if (testInstructionSet[testInstructionSetIndex] == barcode[j] || barcode[j] == '?')
                    {
                        testInstructionSetIndex += 1;

                        if (testInstructionSetIndex >= testInstructionSet.Count)
                        {
                            testInstructionSetIndex = 0;
                        }

                        continue;
                    }

                    if (testInstructionSet[testInstructionSetIndex] == '?')
                    {
                        testInstructionSet[testInstructionSetIndex] = barcode[j];

                        testInstructionSetIndex += 1;

                        if (testInstructionSetIndex >= testInstructionSet.Count)
                        {
                            testInstructionSetIndex = 0;
                        }

                        continue;
                    }

                    found = false;
                    break;
                }

                if (found)
                {
                    instructionCount += baseInstructionSet.Length;

                    break;
                }
            }
        }

        return instructionCount;
    }

    public static Result<int, Error> Part1()
    {
        Result<IEnumerable<string>, Error> result = GetBarcodes();

        if (!result.IsOk)
        {
            return result.Error;
        }

        IEnumerable<string> barcodes = result.Value;

        return FindLeastInstructionsForBarcodes(barcodes);
    }

    public static Result<int, Error> Part2()
    {
        Result<IEnumerable<string>, Error> result = GetBarcodes();

        if (!result.IsOk)
        {
            return result.Error;
        }

        IEnumerable<string> barcodes = [string.Join("", result.Value)];

        return FindLeastInstructionsForBarcodes(barcodes);
    }
}
