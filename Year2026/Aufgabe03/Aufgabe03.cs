using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe03 : IAufgabe
{
    private readonly Grid _grid;
    private int _count;

    public Aufgabe03()
    {
        _grid = Grid.CreateCharGrid(2026, 3);
    }

    public string Calc()
    {
        for (int y = 0; y < _grid.SizeY; y++)
        {
            for (int x = 0; x < _grid.SizeX; x++)
            {
                if (_grid.GetValue(x, y) != '#')
                {
                    continue;
                }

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
        }

        return _count.ToString();
    }
}
