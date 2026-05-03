using System.IO;

public class Program
{
    private static byte x, y, z, w;
    private static HashSet<(byte, byte, byte, byte)> markedCells = new();
    private static bool fieldCreated = false;

    public static void Main()
    {
        Console.WriteLine("Консольное приложение: 4D Поле");
        Console.WriteLine("Доступные комманды:");
        Console.WriteLine("  create <x>,<y>,<z>,<w> - Создать новое поле");
        Console.WriteLine("  draw <x1,y1,z1,w1> [<x2,y2,z2,w2> ...] - Пометить клетки крестом");
        Console.WriteLine("  exit - Выход");
        Console.WriteLine();

        MultipleAxesFromTwo multipleAxes = MultipleAxesFromTwo.Two;
        int length = 11;

        length = Math.Max(1, length);
        var create = $"create {ToString(multipleAxes, length)}".Split(' ');
        HandleCreateCommand(create);
        Square zero = AutoCenterSquare();

        var area = new RelativeArea<Axes2D>().GetEnumerator(zero);

        var enumerable = area.AllPossiblePositions;

        var squaresInString = ConvertSquaresToString(enumerable);
        var draw = $"draw {squaresInString}".Split(' ');

        HandleDrawCommand(draw);

        while (true)
        {
            Console.Write("> ");
            string input = $"{Console.ReadLine()}".Trim();

            if (string.IsNullOrEmpty(input))
                continue;

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLower();

            switch (command)
            {
                case "create":
                    HandleCreateCommand(parts);
                    break;
                case "draw":
                    HandleDrawCommand(parts);
                    break;
                case "exit":
                    return;
                default:
                    Console.WriteLine("Неизвестная команда. Доступны: create, draw, exit");
                    break;
            }
        }
    }

    private static Square AutoCenterSquare()
    {
        return new Square() { X = (x - 1) / 2, Y = (y - 1) / 2, Z = (z - 1) / 2, W = (w - 1) / 2 };
    }
    public static string ToString(MultipleAxesFromTwo axes, int l) => axes switch
    {
        MultipleAxesFromTwo.Two => $"{l},{l},{1},{1}",
        MultipleAxesFromTwo.Three => $"{l},{l},{l},{1}",
        MultipleAxesFromTwo.Four => $"{l},{l},{l},{l}",
        _ => throw new ArgumentOutOfRangeException(nameof(axes)),
    };
    private static void HandleCreateCommand(string[] parts)
    {
        if (parts.Length != 2)
        {
            Console.WriteLine("Неверный формат команды. Используйте: create <x>,<y>,<z>,<w>");
            return;
        }

        string[] coord = parts[1].Split(',');
        if (coord.Length != 4)
        {
            Console.WriteLine("Неверный формат команды. Используйте: create <x>,<y>,<z>,<w>");
            return;
        }

        parts = new string[5] { parts[0], coord[0], coord[1], coord[2], coord[3] };

        if (!byte.TryParse(parts[1], out byte newX) ||
            !byte.TryParse(parts[2], out byte newY) ||
            !byte.TryParse(parts[3], out byte newZ) ||
            !byte.TryParse(parts[4], out byte newW))
        {
            Console.WriteLine("Все параметры должны быть байтами (0-255)");
            return;
        }

        if (!ValidateDimensions(newX, newY, newZ, newW))
        {
            Console.WriteLine("Недопустимая комманда: нули могут быть только в конце. Примеры: (4,2,0,0) допустимо, (4,0,2,0) недопустимо.");
            return;
        }

        x = newX;
        y = newY;
        z = newZ;
        w = newW;
        markedCells.Clear();
        fieldCreated = true;

        Console.WriteLine($"Поле создано: ({x}, {y}, {z}, {w})");
    }
    private static void HandleDrawCommand(string[] parts)
    {
        if (!fieldCreated)
        {
            Console.WriteLine("пожалуйста, сначала создайте поле с помощью команды 'create'");
            return;
        }
        parts = parts.Where(s => !string.IsNullOrEmpty(s)).ToArray();
        if (parts.Length < 2)
        {
            Console.WriteLine("Неверный формат команды. Правильно: draw x1,y1,z1,w1 [x2,y2,z2,w2 ...]");
            return;
        }

        var newMarkedCells = new HashSet<(byte, byte, byte, byte)>();
        bool hasErrors = false;

        for (int i = 1; i < parts.Length; i++)
        {
            string[] coords = parts[i].Split(',');

            if (coords.Length != 4)
            {
                Console.WriteLine($"Некорректный формат ячейки: {parts[i]} (ожидается: x,y,z,w)");
                hasErrors = true;
                continue;
            }

            if (!byte.TryParse(coords[0], out byte cx) ||
                !byte.TryParse(coords[1], out byte cy) ||
                !byte.TryParse(coords[2], out byte cz) ||
                !byte.TryParse(coords[3], out byte cw))
            {
                Console.WriteLine($"Некорректные координаты: {parts[i]} (Все должны быть типом \"byte\")");
                hasErrors = true;
                continue;
            }

            if (cx >= x || cy >= y || cz >= z || cw >= w)
            {
                Console.WriteLine($"Клетка {parts[i]} находится за пределами границ поля: [{x - 1},{y - 1},{z - 1},{w - 1}]");
                continue;
            }

            newMarkedCells.Add((cx, cy, cz, cw));
        }

        if (!hasErrors || newMarkedCells.Count > 0)
        {
            markedCells = newMarkedCells;
            DrawField();
        }
    }
    private static bool ValidateDimensions(byte x, byte y, byte z, byte w)
    {
        var array = new byte[4] { x, y, z, w };

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == 0)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j] != 0)
                        return false;
                }
            }
        }

        return true;
    }
    private static void DrawField()
    {
        if (x == 0 || y == 0)
        {
            Console.WriteLine("Поле пустое (x или y равно 0)");
            return;
        }

        Console.WriteLine("Визуализация: 4D Поле");
        Console.WriteLine($"Измерения: X={x}, Y={y}, Z={z}, W={w}");
        Console.WriteLine();

        for (byte currentW = w; currentW > 0; currentW--)
        {
            Console.WriteLine($"W={currentW - 1}:");
            for (byte currentZ = z; currentZ > 0; currentZ--)
            {
                Console.WriteLine($"Z={currentZ - 1}:\n");
                Draw2DSlice(currentZ, currentW);
                Console.WriteLine();
            }
            Console.WriteLine("----------------------------------------");
        }

        if (z == 0 && w == 0)
        {
            Console.WriteLine("2D Поле:");
            Draw2DSlice(0, 0);
        }
    }
    private static void Draw2DSlice(byte currentZ, byte currentW)
    {
        bool marked = false;
        (byte, byte, byte, byte) min = new();
        (byte, byte, byte, byte) max = new();
        for (byte currentY = y; currentY > 0; currentY--)
        {
            Console.Write($"{currentY - 1}".PadLeft(3, ' ')[..3].PadRight(4, ' ')[..4]);
            for (byte currentX = 0; currentX < x; currentX++)
            {
                (byte, byte, byte, byte) cur = (currentX, (byte)(currentY - 1), (byte)(currentZ - 1), (byte)(currentW - 1));
                char symbol = markedCells.Contains(cur) ? 'X' : '.';
                if (symbol == 'X')
                {
                    if (!marked)
                    {
                        marked = true;
                        min = cur;
                        max = cur;
                    }
                    else
                    {
                        Square curSquare = new() { X = cur.Item1, Y = cur.Item2, Z = cur.Item3, W = cur.Item4 };
                        Square minSquare = new() { X = min.Item1, Y = min.Item2, Z = min.Item3, W = min.Item4 };
                        Square maxSquare = new() { X = max.Item1, Y = max.Item2, Z = max.Item3, W = max.Item4 };

                        min = curSquare < minSquare ? ((byte)curSquare.X, (byte)curSquare.Y, (byte)curSquare.Z, (byte)curSquare.W) : min;
                        max = curSquare > maxSquare ? ((byte)curSquare.X, (byte)curSquare.Y, (byte)curSquare.Z, (byte)curSquare.W) : max;
                    }
                }
                Console.Write(symbol + " ");
            }
            Console.WriteLine();
        }
        string bottom = "".PadLeft(3, ' ')[..3].PadRight(4, ' ')[..4];
        for (byte currentX = 0; currentX < x; currentX++) bottom += $"{currentX} ";
        Console.WriteLine(bottom);
        Console.WriteLine();
        if (marked)
        {
            Console.WriteLine($"min: {min}; max: {max}");
            Console.WriteLine();
        }
    }
    private static string ConvertSquaresToString(IEnumerable<Square> squares)
    {
        string result = "";
        foreach (var square in squares)
            result += $"{square.X},{square.Y},{square.Z},{square.W} ";
        return result.Trim();
    }
}