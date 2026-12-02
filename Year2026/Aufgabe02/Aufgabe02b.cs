using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe02b : IAufgabe
{
    private readonly string _input;
    private readonly DictionaryCounter<char> _counter;
    private char _currentChar;
    private int _length;

    public Aufgabe02b()
    {
        _input = Utilities.ReadInputAsString(2026, 2);
        _counter = new(6);
        _currentChar = 'r';
        _length = 0;
    }

    public string Calc()
    {
        _counter.AddRange(_input);

        do
        {
            var count = _counter.GetValueOrDefault(_currentChar);
            if (count > 0)
            {
                _length += count * 6;
                _counter.Remove(_currentChar);
            }

            MoveToNextWaypoint();
        } while (_counter.GetTotalCount() > 0);

        return _length.ToString();
    }

    private void MoveToNextWaypoint()
    {
        char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];

        var index = Array.IndexOf(waypoints, _currentChar);

        for (int i = index + 5; i > index; i--)
        {
            var waypoint = waypoints[i % waypoints.Length];

            if (_counter.ContainsKeys(waypoint))
            {
                _length += i - index;
                _currentChar = waypoint;
                _counter.Decrease(_currentChar);
                return;
            }
        }
    }
}
