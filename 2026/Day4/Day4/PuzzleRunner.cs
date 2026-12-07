using Common;
using System.Text.RegularExpressions;

namespace Day4;

public class PuzzleRunner
{
    public Result<IEnumerable<string>, Error> GetBarcodes()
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

    private readonly char[] allInstructions = ['r', 'o', 'y', 'g', 'b', 'v'];

    private string? MatchingInstructionSet(List<string> instructionSets, int barcodeLength, string barcodeRegex)
    {
        List<string> testInstructionSets = [];
        foreach (string instructionSet in instructionSets)
        {
            string testInstructionSet = new(instructionSet);

            while (testInstructionSet.Length < barcodeLength)
            {
                testInstructionSet += instructionSet;
            }

            testInstructionSets.Add(testInstructionSet);
        }

        for (int i = 0; i < testInstructionSets.Count; i++)
        {
            if (Regex.IsMatch(testInstructionSets[i], barcodeRegex))
            {
                return instructionSets[i];
            }
        }

        return null;
    }

    private int FindLeastInstructionsForBarcodes(IEnumerable<string> barcodes)
    {
        int instructionCount = 0;

        foreach (string barcode in barcodes)
        {
            string? matchingInstructionSet = null;

            List<char> availableInstructions = [];
            foreach (char instruction in allInstructions)
            {
                if (barcode.Contains(instruction))
                {
                    availableInstructions.Add(instruction);
                }
            }

            if (availableInstructions.Count == 0)
            {
                instructionCount += 1;

                continue;
            }

            string barcodeRegex = "^" + barcode.Replace("?", "[" + new string([.. availableInstructions]) + "]");

            List<string> instructionSets = [""];

            for (int i = 0; i < barcode.Length; i++)
            {
                if (i % 3 == 0)
                {
                    Console.WriteLine("instructionSets count: {0}", instructionSets.Count);
                }

                if (barcode[i] != '?')
                {
                    for (int j = 0; j < instructionSets.Count; j += 1)
                    {
                        instructionSets[j] += barcode[i];
                    }

                    matchingInstructionSet = MatchingInstructionSet(instructionSets, barcode.Length, barcodeRegex);

                    if (matchingInstructionSet != null)
                    {
                        instructionCount += matchingInstructionSet.Length;

                        break;
                    }

                    continue;
                }

                List<string> originalInstructionSets = [.. instructionSets];

                for (int j = 0; j < availableInstructions.Count; j += 1)
                {
                    List<string> instructionSetsToEdit = instructionSets;
                    if (j != 0)
                    {
                        instructionSetsToEdit = [.. originalInstructionSets];
                    }

                    for (int k = 0; k < instructionSetsToEdit.Count; k += 1)
                    {
                        instructionSetsToEdit[k] += availableInstructions[j];
                    }

                    if (j != 0)
                    {
                        instructionSets.AddRange(instructionSetsToEdit);
                    }
                }

                matchingInstructionSet = MatchingInstructionSet(instructionSets, barcode.Length, barcodeRegex);

                if (matchingInstructionSet != null)
                {
                    instructionCount += matchingInstructionSet.Length;

                    break;
                }
            }
        }

        return instructionCount;
    }

    public Result<int, Error> Part1()
    {
        Result<IEnumerable<string>, Error> result = GetBarcodes();

        if (!result.IsOk)
        {
            return result.Error;
        }

        IEnumerable<string> barcodes = result.Value;

        return FindLeastInstructionsForBarcodes(barcodes);
    }

    public Result<int, Error> Part2()
    {
        Result<IEnumerable<string>, Error> result = GetBarcodes();

        if (!result.IsOk)
        {
            return result.Error;
        }

        IEnumerable<string> barcodes = [string.Join("", result.Value)];

        Console.WriteLine("barcode length: {0}", barcodes.ElementAt(0).Length);

        return FindLeastInstructionsForBarcodes(barcodes);
    }
}
