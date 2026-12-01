using AdventOfCode.Utils;
using AdventOfCode.Utils.Extensions;

namespace AdventOfCode.Year2026;

internal class Aufgabe01 : IAufgabe
{
    private readonly int[] _input;
    private readonly DictionaryCounter<int> _counter;

    public Aufgabe01()
    {
        _input = Utilities.ReadInputAsArray<int>(2026, 1);
        _counter = new();
    }

    public string Calc()
    {
        foreach (var number in _input)
        {
            _counter.Add(number);
        }

        return _counter.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).Mul().ToString();
    }
}
