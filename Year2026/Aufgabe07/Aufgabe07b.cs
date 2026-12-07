using AdventOfCode.Utils;
using Microsoft.Z3;

namespace AdventOfCode.Year2026;

internal class Aufgabe07b : IAufgabe
{
    private readonly string[] _input;
    private readonly Context _context;
    private readonly Dictionary<string, RealExpr> _locations;

    public Aufgabe07b()
    {
        _input = Utilities.ReadInput(2026, 7);
        _context = new();
        _locations = new();
    }

    public string Calc()
    {
        Solver solver = _context.MkSolver();

        foreach (var line in _input)
        {
            var split = line.Split(' ');

            switch (split.Length)
            {
                case 4:
                    var key = split[0];
                    Point point = new(split[3]);
                    solver.Add(_context.MkEq(GetOrCreateExpression($"{key}_X"), _context.MkInt(point.X)));
                    solver.Add(_context.MkEq(GetOrCreateExpression($"{key}_Y"), _context.MkInt(point.Y)));
                    break;
                case 5:
                    var key1 = split[0];
                    var key2 = split[4];
                    point = new(split[2]);
                    solver.Add(_context.MkEq(GetOrCreateExpression($"{key1}_X"), _context.MkAdd(GetOrCreateExpression($"{key2}_X"), _context.MkInt(point.X))));
                    solver.Add(_context.MkEq(GetOrCreateExpression($"{key1}_Y"), _context.MkAdd(GetOrCreateExpression($"{key2}_Y"), _context.MkInt(point.Y))));
                    break;
                case 6:
                    key1 = split[0];
                    key2 = split[3];
                    var key3 = split[5];
                    var mul1 = _context.MkMul(_context.MkInt(2), GetOrCreateExpression($"{key1}_X"));
                    var mul2 = _context.MkAdd(GetOrCreateExpression($"{key2}_X"), GetOrCreateExpression($"{key3}_X"));
                    solver.Add(_context.MkEq(mul1, mul2));

                    mul1 = _context.MkMul(_context.MkInt(2), GetOrCreateExpression($"{key1}_Y"));
                    mul2 = _context.MkAdd(GetOrCreateExpression($"{key2}_Y"), GetOrCreateExpression($"{key3}_Y"));
                    solver.Add(_context.MkEq(mul1, mul2));
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        var check = solver.Check();
        if (check == Status.SATISFIABLE)
        {
            var model = solver.Model;
            var x = model.Eval(_locations["X_X"]);
            var y = model.Eval(_locations["X_Y"]);
            return $"{x},{y}";
        }

        throw new NotImplementedException();
    }

    private RealExpr GetOrCreateExpression(string key)
    {
        //IntExpr liefert einen Fehler durch das Runden bei Between
        if (!_locations.TryGetValue(key, out var expression))
        {
            expression = _context.MkRealConst(key);
            _locations.Add(key, expression);
        }

        return expression;
    }
}
