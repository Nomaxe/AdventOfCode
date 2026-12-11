using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe11 : IAufgabe
{
    private readonly string[] _input;

    public Aufgabe11()
    {
        _input = Utilities.ReadInput(2026, 11);
    }

    public string Calc()
    {
        long accumulator = 2026;

        foreach (var line in _input)
        {
            var split = line.Split(' ');
            char sign;

            if (split.Length > 5)
            {
                sign = split[7][0];
                var number = long.Parse(split[8]);

                switch (sign)
                {
                    case '<':
                        if (accumulator >= number)
                        {
                            continue;
                        }
                        break;
                    case '>':
                        if (accumulator <= number)
                        {
                            continue;
                        }
                        break;
                    default:
                        throw new NotImplementedException();
                }
            }

            sign = split[3][0];
            if (split[2] == "acc")
            {
                var number = long.Parse(split[4]);
                switch (sign)
                {
                    case '+':
                        accumulator += number;
                        break;
                    case '-':
                        accumulator -= number;
                        break;
                    default:
                        throw new NotImplementedException();
                }
            }
            else
            {
                var number = long.Parse(split[2]);
                accumulator = sign switch
                {
                    '-' => number - accumulator,
                    _ => throw new NotImplementedException(),
                };
            }
        }

        return accumulator.ToString();
    }
}
