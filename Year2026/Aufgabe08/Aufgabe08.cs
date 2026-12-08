using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe08 : IAufgabe
{
    private readonly string[] _input;

    public Aufgabe08()
    {
        _input = Utilities.ReadInput(2026, 8);
    }

    public string Calc()
    {
        var text = _input[0][6..];
        var strength = int.Parse(_input[1][16..]);
        var length = int.Parse(_input[2][17..]);

        var lengthNeeded = strength + length;
        var step = 1;

        do
        {
            var substring = text[(step - 1)..(step * 2 - 1)].Reverse();
            text += substring;
            step++;
        } while (text.Length < lengthNeeded);

        return text[(strength - 1)..(strength + length - 1)];
    }
}
