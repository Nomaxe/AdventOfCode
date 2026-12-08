using AdventOfCode.Utils;
using System.Text;

namespace AdventOfCode.Year2026;

internal class Aufgabe08b : IAufgabe
{
    private readonly string[] _input;

    public Aufgabe08b()
    {
        _input = Utilities.ReadInput(2026, 8);
    }

    public string Calc()
    {
        var text = _input[0][6..];
        var strength = long.Parse(_input[1][16..]);
        var length = int.Parse(_input[2][17..]);
        strength += 100000000000000;

        StringBuilder builder = new(length);
        for (int i = 0; i < length; i++)
        {
            builder.Append(GetCharacter(strength + i - 1, text));
        }

        return builder.ToString();
    }

    private static char GetCharacter(long position, string text)
    {
        if (position < text.Length)
        {
            return text[(int)position];
        }

        long step = 0;
        long textLength = text.Length;

        do
        {
            step++;
            textLength += step;
        } while (textLength <= position);

        var offset = textLength - position - 1;
        return GetCharacter(step + offset - 1, text);
    }
}
