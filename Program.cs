using AdventOfCode.Year2026;
using AdventOfCode.Utils;

#if DEBUG
Aufgabe02b aufgabe = new();
Console.WriteLine(aufgabe.Calc());
#else
new CompleteCalc().Calc();
#endif