using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe03b : IAufgabe
{
    private readonly Grid _grid;
    private int _count;

    public Aufgabe03b()
    {
        _grid = Grid.CreateCharGrid(2026, 3);
    }

    public string Calc()
    {
        for (int y = 0; y < _grid.SizeY; y++)
        {
            for (int x = 0; x < _grid.SizeX; x++)
            {
                CheckRotated(x, y);

                if (_grid.GetValue(x, y) != '#')
                {
                    continue;
                }

                CheckNormal(x, y);
            }
        }

        return _count.ToString();
    }

    private void CheckNormal(int x, int y)
    {
        var max = int.Max(x, y);
        for (int i = 1; max + i < _grid.SizeX; i++)
        {
            if (_grid.GetValue(x, y + i) != '#')
            {
                continue;
            }

            if (_grid.GetValue(x + i, y) != '#')
            {
                continue;
            }

            if (_grid.GetValue(x + i, y + i) != '#')
            {
                continue;
            }

            _count++;
        }
    }

    private void CheckRotated(int x, int y)
    {
        for (int i = 1; x + i < _grid.SizeX && y + i < _grid.SizeY; i++)
        {
            for (int r = 1; r < i && x + r < _grid.SizeX - 1 && y + r < _grid.SizeY - 1; r++)
            {
                if (_grid.GetValue(x + r, y) != '#')
                {
                    continue;
                }

                if (_grid.GetValue(x + i, y + r) != '#')
                {
                    continue;
                }

                if (_grid.GetValue(x + i - r, y + i) != '#')
                {
                    continue;
                }

                if (_grid.GetValue(x, y + i - r) != '#')
                {
                    continue;
                }

                _count++;
            }
        }
    }
}
