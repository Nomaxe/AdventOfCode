using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe02 : IAufgabe
{
    private readonly string _input;
    private int _currentPosition;
    private int _length;

    public Aufgabe02()
    {
        _input = Utilities.ReadInputAsString(2026, 2);
        _currentPosition = 1;
        _length = 0;
    }

    public string Calc()
    {
        foreach (var waypoint in _input)
        {
            var nextPosition = GetWayPointPosition(waypoint);
            if (nextPosition > _currentPosition)
            {
                _length += nextPosition - _currentPosition;
                _currentPosition = nextPosition;
            }
            else
            {
                _length += nextPosition + 6 - _currentPosition;
                _currentPosition = nextPosition;
            }
        }

        return _length.ToString();
    }

    private static int GetWayPointPosition(char waypoint)
    {
        return waypoint switch
        {
            'r' => 1,
            'o' => 2,
            'y' => 3,
            'g' => 4,
            'b' => 5,
            'v' => 6,
            _ => throw new NotImplementedException()
        };
    }
}
