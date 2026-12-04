using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe04b : IAufgabe
{
    private readonly string[] _input;

    public Aufgabe04b()
    {
        _input = Utilities.ReadInput(2026, 4);
    }


    public string Calc()
    {
        var input = string.Concat(_input);

        List<Barcode> barcodes = new();

        for (int i = 1; i <= input.Length; i++)
        {
            if (input[i - 1] != '?')
            {
                barcodes.Add(new(i, input[i - 1]));
            }
        }

        if (barcodes.Count <= 1)
        {
            return "1";
        }

        int instructionLength = 1;
        outer:  do
        {
            for (int i = 1; i <= instructionLength; i++)
            {
                var remaining = i != instructionLength ? i : 0;

                var count = barcodes.Where(x => x.Number % instructionLength == remaining).DistinctBy(x => x.Color).Count();
                if (count > 1)
                {
                    instructionLength++;
                    continue outer;
                }
            }

            return instructionLength.ToString();
        } while (true);
    }

    private readonly struct Barcode
    {
        public int Number { get; private init; }
        public char Color { get; private init; }

        public Barcode(int number, char color)
        {
            Number = number;
            Color = color;
        }
    }
}
