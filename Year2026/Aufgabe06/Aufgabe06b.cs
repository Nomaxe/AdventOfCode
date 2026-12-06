using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe06b : IAufgabe
{
    private readonly string[] _input;
    private readonly DictionaryHashSet<string, string> _wires;
    private readonly Grid<string> _grid;

    public Aufgabe06b()
    {
        _input = Utilities.ReadInput(2026, 6);
        _wires = new(_input.Length);
        _grid = new(41);
    }

    public string Calc()
    {
        foreach (var wire in _input)
        {
            var index = wire.IndexOf('-');
            var id = wire[..index];
            foreach (var otherId in wire[(index + 1)..].Split(','))
            {
                _wires.Add(id, otherId);
                _wires.Add(otherId, id);
            }
        }

        //First Row
        FillFirst();
        Fill(0, 0, 1, 0);
        for (int x = 2; x < 40; x++)
        {
            FillUpperBorder(_grid.GetValue(x - 1, 0), x, 0);
        }
        Fill(39, 0, 40, 0);

        for (int y = 1; y <= 40; y++)
        {
            Fill(0, y - 1, 0, y);
            for (int x = 1; x <= 40; x++)
            {
                Fill(x, y - 1, x, y, true);
            }
        }

        var endGrid = _grid.RotateLeft();
        var position1 = endGrid.GetPointOfValue("1");
        var position2 = endGrid.GetPointOfValue("2");
        var position3 = endGrid.GetPointOfValue("3");

        int xOffset = 47 - position1.X;
        int yOffset = 30 - position1.Y;

        var position2026 = endGrid.GetPointOfValue("2026");

        return new Point(position2026.X + xOffset, position2026.Y + yOffset).ToShortString();
    }

    private void FillFirst()
    {
        var id = _wires.First(x => x.Value.Count == 2).Key;
        _grid.SetValue(0, 0, id);
        RemoveOtherConnections(id);
    }

    private void Fill(int xFrom, int yFrom, int xTo, int yTo, bool removeLeftConnection = false)
    {
        var valueFrom = _grid.GetValue(xFrom, yFrom);
        var id = _wires[valueFrom].First();
        _grid.SetValue(xTo, yTo, id);
        RemoveOtherConnections(id);
        _wires.Remove(valueFrom, id);

        if (removeLeftConnection)
        {
            _wires.Remove(_grid.GetValue(xTo - 1, yTo), id);
        }
    }

    private void FillUpperBorder(string connectedTo, int x, int y)
    {
        var possibleIds = _wires[connectedTo];
        foreach (var possibleId in possibleIds)
        {
            if (_wires[possibleId].Count == 2)
            {
                _grid.SetValue(x, y, possibleId);
                RemoveOtherConnections(possibleId);
                _wires.Remove(connectedTo, possibleId);
                return;
            }
        }

        throw new NotImplementedException();
    }

    private void RemoveOtherConnections(string id)
    {
        foreach (var connection in _wires[id])
        {
            _wires.Remove(connection, id);
        }
    }
}
