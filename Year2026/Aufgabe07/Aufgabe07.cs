using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe07 : IAufgabe
{
    private readonly string[] _input;
    private readonly Dictionary<string, string> _inputDictionary;
    private readonly List<string> _queue;
    private int _index;
    private readonly Dictionary<string, Point> _coordinates;

    public Aufgabe07()
    {
        _input = Utilities.ReadInput(2026, 7);
        _inputDictionary = new(_input.Length);
        _queue = new();
        _coordinates = new();
    }

    public string Calc()
    {
        foreach (var line in _input)
        {
            var index = line.IndexOf(' ');
            var key = line[..index];
            if (_inputDictionary.ContainsKey(key))
            {
                continue;
            }
            _inputDictionary.Add(key, line);
        }

        _queue.Add("SHOVEL");

        while (_index < _queue.Count)
        {
            var line = _inputDictionary[_queue[_index]];
            var split = line.Split(' ');

            switch (split.Length)
            {
                case 4:
                    _coordinates.Add(split[0], new(split[3]));
                    break;
                case 5:
                    _queue.Add(split[4]);
                    break;
                case 6:
                    _queue.Add(split[3]);
                    _queue.Add(split[5]);
                    break;
                default:
                    throw new NotImplementedException();
            }

            _index++;
        }

        for (int i = _queue.Count - 1; i >= 0; i--)
        {
            var line = _inputDictionary[_queue[i]];
            var split = line.Split(' ');

            switch (split.Length)
            {
                case 4:
                    break;
                case 5:
                    Point point = new(split[2]);
                    var moveFrom = _coordinates[split[4]];
                    point = point.Move(moveFrom);
                    _coordinates.Add(split[0], point);
                    break;
                case 6:
                    var point1 = _coordinates[split[3]];
                    var point2 = _coordinates[split[5]];
                    point = point1.Between(point2);
                    _coordinates.Add(split[0], point);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        return _coordinates["SHOVEL"].ToShortString();
    }
}
