using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe04 : IAufgabe
{
    private readonly string[] _input;
    private int _counter;

    public Aufgabe04()
    {
        _input = Utilities.ReadInput(2026, 4);
    }


    public string Calc()
    {
        List<Barcode> barcodes = new();

        foreach (var line in _input)
        {
            barcodes.Clear();

            for (int i = 1; i <= line.Length; i++)
            {
                if (line[i - 1] != '?')
                {
                    barcodes.Add(new(i, line[i - 1]));
                }
            }

            if (barcodes.Count <= 1)
            {
                _counter++;
                continue;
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

                _counter += instructionLength;
                break;
            } while (true);
        }

        return _counter.ToString();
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
