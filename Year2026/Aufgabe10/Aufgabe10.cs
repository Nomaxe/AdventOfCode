using AdventOfCode.Utils;
using AdventOfCode.Utils.Labyrinth;

namespace AdventOfCode.Year2026;

internal class Aufgabe10 : IAufgabe
{
    private readonly string[] _input;

    public Aufgabe10()
    {
        _input = Utilities.ReadInput(2026, 10);
    }

    public string Calc()
    {
        long instructionsFull = 1;

        foreach (var range in _input.Split(""))
        {
            var instructionsGrid = 0;

            var split = _input[range];
            Grid grid = Grid.CreateCharGrid(split);
            var endPoints = grid.GetPointsOfValue('S');

            foreach (var startPoint in grid.GetPointsOfValue('@'))
            {
                CompleteSolver solver = new(grid);
                solver.SolveLabyrinth(startPoint);
                foreach (var endPoint in endPoints)
                {
                    if (solver.TryGetLength(endPoint, out var length))
                    {
                        instructionsGrid += length;
                    }
                }
            }

            instructionsFull *= instructionsGrid;
        }

        return instructionsFull.ToString();
    }
}
