using AdventOfCode.Utils;

namespace AdventOfCode.Year2026;

internal class Aufgabe09 : IAufgabe
{
    private readonly Grid _grid;

    public Aufgabe09()
    {
        _grid = Grid.CreateCharGrid(2026, 9);
    }

    public string Calc()
    {
        bool didChangeSomething;

        do
        {
            didChangeSomething = false;

            for (int y = 0; y < _grid.SizeY; y++)
            {
                for (int x = 0; x < _grid.SizeX; x++)
                {
                    var currentTile = _grid.GetValue(x, y);
                    if (currentTile != '.')
                    {
                        continue;
                    }

                    var top = _grid.GetValueOrDefault(x, y - 1, '#');
                    var right = _grid.GetValueOrDefault(x + 1, y, '#');
                    var bottom = _grid.GetValueOrDefault(x, y + 1, '#');
                    var left = _grid.GetValueOrDefault(x - 1, y, '#');

                    var topConnected = IsConntectedToBottom(top);
                    var rightConnected = IsConntectedToLeft(right);
                    var bottomConnected = IsConntectedToTop(bottom);
                    var leftConnected = IsConntectedToRight(left);

                    var topCan = CanConnectTo(top);
                    var rightCan = CanConnectTo(right);
                    var bottomCan = CanConnectTo(bottom);
                    var leftCan = CanConnectTo(left);

                    if (topConnected)
                    {
                        if (rightConnected)
                        {
                            _grid.SetValue(x, y, 'L');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (bottomConnected)
                        {
                            _grid.SetValue(x, y, '|');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (leftConnected)
                        {
                            _grid.SetValue(x, y, 'J');
                            didChangeSomething = true;
                            continue;
                        }
                    }
                    if (rightConnected)
                    {
                        if (bottomConnected)
                        {
                            _grid.SetValue(x, y, 'F');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (leftConnected)
                        {
                            _grid.SetValue(x, y, '-');
                            didChangeSomething = true;
                            continue;
                        }
                    }
                    if (bottomConnected)
                    {
                        if (leftConnected)
                        {
                            _grid.SetValue(x, y, '7');
                            didChangeSomething = true;
                            continue;
                        }
                    }

                    if (topConnected)
                    {
                        if (rightCan && !bottomCan && !leftCan)
                        {
                            _grid.SetValue(x, y, 'L');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (!rightCan && bottomCan && !leftCan)
                        {
                            _grid.SetValue(x, y, '|');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (!rightCan && !bottomCan && leftCan)
                        {
                            _grid.SetValue(x, y, 'J');
                            didChangeSomething = true;
                            continue;
                        }
                    }
                    if (rightConnected)
                    {
                        if (topCan && !bottomCan && !leftCan)
                        {
                            _grid.SetValue(x, y, 'L');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (!topCan && bottomCan && !leftCan)
                        {
                            _grid.SetValue(x, y, 'F');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (!topCan && !bottomCan && leftCan)
                        {
                            _grid.SetValue(x, y, '-');
                            didChangeSomething = true;
                            continue;
                        }
                    }
                    if (bottomConnected)
                    {
                        if (topCan && !rightCan && !leftCan)
                        {
                            _grid.SetValue(x, y, '|');
                            didChangeSomething = true;
                            continue;
                        }
                        if (!topCan && rightCan && !leftCan)
                        {
                            _grid.SetValue(x, y, 'F');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (!topCan && !rightCan && leftCan)
                        {
                            _grid.SetValue(x, y, '7');
                            didChangeSomething = true;
                            continue;
                        }
                    }
                    if (leftConnected)
                    {
                        if (topCan && !rightCan && !bottomCan)
                        {
                            _grid.SetValue(x, y, 'J');
                            didChangeSomething = true;
                            continue;
                        }
                        if (!topCan && rightCan && !bottomCan)
                        {
                            _grid.SetValue(x, y, '-');
                            didChangeSomething = true;
                            continue;
                        }
                        else if (!topCan && !rightCan && bottomCan)
                        {
                            _grid.SetValue(x, y, '7');
                            didChangeSomething = true;
                            continue;
                        }
                    }

                    if (!topConnected && !rightConnected && !bottomConnected && !leftConnected)
                    {
                        if (topCan)
                        {
                            if (rightCan && !bottomCan && !leftCan)
                            {
                                _grid.SetValue(x, y, 'L');
                                didChangeSomething = true;
                                continue;
                            }
                            else if (!rightCan && bottomCan && !leftCan)
                            {
                                _grid.SetValue(x, y, '|');
                                didChangeSomething = true;
                                continue;
                            }
                            else if (!rightCan && !bottomCan && leftCan)
                            {
                                _grid.SetValue(x, y, 'J');
                                didChangeSomething = true;
                                continue;
                            }
                        }
                        if (rightCan)
                        {
                            if (!topCan && bottomCan && !leftCan)
                            {
                                _grid.SetValue(x, y, 'F');
                                didChangeSomething = true;
                                continue;
                            }
                            else if (!topCan && !bottomCan && leftCan)
                            {
                                _grid.SetValue(x, y, '-');
                                didChangeSomething = true;
                                continue;
                            }
                        }
                        if (bottomCan)
                        {
                            if (!topCan && !rightCan && leftCan)
                            {
                                _grid.SetValue(x, y, '7');
                                didChangeSomething = true;
                                continue;
                            }
                        }
                    }
                }
            }
        } while (didChangeSomething);

        long result = 0;
        for (int y = 0; y < _grid.SizeY; y++)
        {
            for (int x = 0; x < _grid.SizeX; x++)
            {
                var tile = _grid.GetValue(x, y);
                var tileDuration = tile switch
                {
                    '|' => 2,
                    '-' => 3,
                    'F' => 5,
                    '7' => 7,
                    'L' => 11,
                    'J' => 13,
                    _ => 0
                };

                if (tileDuration == 0)
                {
                    continue;
                }

                result += tileDuration * (1 + y + x * 1000);
            }
        }

        return result.ToString();
    }

    private static bool IsConntectedToTop(char tile)
    {
        return tile switch
        {
            '|' or 'L' or 'J' => true,
            _ => false
        };
    }

    private static bool IsConntectedToRight(char tile)
    {
        return tile switch
        {
            '-' or 'F' or 'L' => true,
            _ => false
        };
    }

    private static bool IsConntectedToBottom(char tile)
    {
        return tile switch
        {
            '|' or 'F' or '7' => true,
            _ => false
        };
    }

    private static bool IsConntectedToLeft(char tile)
    {
        return tile switch
        {
            '-' or '7' or 'J' => true,
            _ => false
        };
    }

    private static bool CanConnectTo(char tile)
    {
        return tile switch
        {
            '.' => true,
            _ => false
        };
    }
}
