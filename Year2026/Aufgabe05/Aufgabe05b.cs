using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe05b : IAufgabe
{
    private readonly string _input;
    private readonly List<Button> _buttons;
    private readonly HashSet<int> _result;

    public Aufgabe05b()
    {
        _input = Utilities.ReadInputAsString(2026, 5);
        _buttons = new(9);
        _result = new();
    }

    public string Calc()
    {
        foreach (var button in _input.Split(' '))
        {
            _buttons.Add(new(button));
        }

        Press(0);

        return _result.Sum().ToString();
    }

    private void Press(int currentValue)
    {
        if (currentValue >= 10_000)
        {
            return;
        }

        var added = _result.Add(currentValue);
        if (!added)
        {
            return;
        }

        foreach (var button in _buttons)
        {
            var newValue = PressButton(currentValue, button);
            if (currentValue == newValue)
            {
                continue;
            }
            Press(newValue);
        }
    }

    private static int PressButton(int currentValue, Button button)
    {
        return button.ButtonType switch
        {
            ButtonType.Add => currentValue * 10 + button.Number1,
            ButtonType.Multiply => currentValue * button.Number1,
            ButtonType.Division => currentValue / button.Number1,
            ButtonType.Change => int.Parse(currentValue.ToString().Replace(button.Number1.ToString(), button.Number2.ToString())),
            ButtonType.Octal => int.Parse(Convert.ToString(currentValue, 8)),
            ButtonType.Division10 => currentValue / 10,
            _ => throw new NotImplementedException(),
        };
    }

    private readonly struct Button
    {
        public ButtonType ButtonType { get; private init; }
        public int Number1 { get; private init; }
        public int Number2 { get; private init; }

        public Button(string input)
        {
            input = input[1..^1];
            if (input.Length == 1)
            {
                ButtonType = ButtonType.Add;
                Number1 = input[0].ToNumber();
                return;
            }
            if (input == "oct")
            {
                ButtonType = ButtonType.Octal;
                return;
            }
            if (input == "bksp")
            {
                ButtonType = ButtonType.Division10;
                return;
            }
            if (input[0] == '*')
            {
                ButtonType = ButtonType.Multiply;
                Number1 = input[1].ToNumber();
                return;
            }
            if (input[0] == '/')
            {
                ButtonType = ButtonType.Division;
                Number1 = input[1].ToNumber();
                return;
            }
            if (input[1] == '-')
            {
                ButtonType = ButtonType.Change;
                Number1 = input[0].ToNumber();
                Number2 = input[3].ToNumber();
                return;
            }

            throw new NotImplementedException();
        }
    }

    private enum ButtonType
    {
        Add,
        Multiply,
        Division,
        Change,
        Octal,
        Division10
    }
}
