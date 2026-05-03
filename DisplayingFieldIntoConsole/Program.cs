public class Program
{
    private static byte _x, _y, _z, _w;
    private static bool fieldCreated = false;

    public static void Main()
    {
        SetFieldParameters(11, 11, 0, 0);
        var center = AutoCenterSquare();

        var area = new RelativeArea<Axes2D>();
        area.IncreaseRadius();
        area.IncreaseRadius();
        area.AddStayable(3);
        area.RemoveStayable(1);
        var enumer = area.GetEnumerator(center);
        foreach (var square in enumer.AllPossiblePositions) Console.WriteLine(square);
    }

    private static Square AutoCenterSquare()
    {
        return new Square() { X = (_x - 1) / 2, Y = (_y - 1) / 2, Z = (_z - 1) / 2, W = (_w - 1) / 2 };
    }
    private static void SetFieldParameters(byte x, byte y, byte z, byte w)
    {
        if (_x == 0 || _y == 0)
        {
            Console.WriteLine("Поле пустое (x или y равно 0)");
            return;
        }
        if (!ValidateDimensions(_x, _y, _z, _w))
        {
            Console.WriteLine("Недопустимая комманда: нули могут быть только в конце. Примеры: (4,2,0,0) допустимо, (4,0,2,0) недопустимо.");
            return;
        }
        _x = x;
        _y = y;
        _z = z;
        _w = w;
        fieldCreated = true;
        static bool ValidateDimensions(byte x, byte y, byte z, byte w)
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
    }
    private static void DrawField(Dictionary<(byte, byte), Dictionary<Square, Stayable>> squares)
    {
        if (!fieldCreated) return;

        Console.WriteLine($"Поле: X={_x}, Y={_y}, Z={_z}, W={_w}");
        Console.WriteLine();

        if (_z == 0 && _w == 0)
            Draw2DSlice(0, 0, new Dictionary<Square, Stayable>());
        else
            for (byte currentW = _w; currentW > 0; currentW--)
            {
                Console.WriteLine($"W={currentW - 1}:");
                for (byte currentZ = _z; currentZ > 0; currentZ--)
                {
                    Console.WriteLine($"Z={currentZ - 1}:\n");
                    Draw2DSlice(currentZ, currentW, new Dictionary<Square, Stayable>());
                    Console.WriteLine();
                }
                Console.WriteLine("----------------------------------------");
            }

        static void Draw2DSlice(byte currentZ, byte currentW, IDictionary<Square, Stayable> squares)
        {
            bool marked = false;
            (byte, byte, byte, byte) min = new();
            (byte, byte, byte, byte) max = new();
            for (byte currentY = _y; currentY > 0; currentY--)
            {
                Console.Write($"{currentY - 1}".PadLeft(3, ' ')[..3].PadRight(4, ' ')[..4]);
                for (byte currentX = 0; currentX < _x; currentX++)
                {
                    (byte, byte, byte, byte) cur = (currentX, (byte)(currentY - 1), (byte)(currentZ - 1), (byte)(currentW - 1));
                    //char symbol = squares.Contains(cur) ? 'X' : '.';
                    char symbol = '.';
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
            for (byte currentX = 0; currentX < _x; currentX++) bottom += $"{currentX} ";
            Console.WriteLine(bottom);
            Console.WriteLine();
            if (marked)
            {
                Console.WriteLine($"min: {min}; max: {max}");
                Console.WriteLine();
            }
        }
    }
    private static Dictionary<(byte z, byte w), Dictionary<Square, Stayable>> ToDoubleDictionary(IEnumerable<Square> squares) 
    {
        Dictionary<(byte, byte), Dictionary<Square, Stayable>> result = new();

        foreach (var s in squares)
        {
            if (s.X < 0 || s.X > byte.MaxValue ||
                s.Y < 0 || s.Y > byte.MaxValue ||
                s.Z < 0 || s.Z > byte.MaxValue || 
                s.W < 0 || s.W > byte.MaxValue) continue;
            byte x = (byte)s.X; byte y = (byte)s.Y; byte z = (byte)s.Z; byte w = (byte)s.W;
        }

        return result;
    }
}