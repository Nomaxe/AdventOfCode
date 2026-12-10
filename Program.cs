using AdventOfCode.Year2026;
using AdventOfCode.Utils;

#if DEBUG
Aufgabe10 aufgabe = new();
Console.WriteLine(aufgabe.Calc());
#else
new CompleteCalc().Calc();
#endif