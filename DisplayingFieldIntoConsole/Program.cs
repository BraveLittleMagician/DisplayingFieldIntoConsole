using System.IO;

public class Program
{
    private static byte _x, _y, _z, _w;
    private static bool fieldCreated = false;

    public static void Main()
    {
        SetFieldParameters(11, 11, 0, 0);

        var area = new RelativeArea<Axes2D>();
        area.IncreaseRadius();
        area.IncreaseRadius();
        area.Remove(1);
        var squares = area.ToSquares();
        DrawField(area);
    }

    private static void DrawField<T>(RelativeArea<T> area)
    {
        throw new NotImplementedException();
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
    private static void DrawField<TSquare>(IDictionary<(byte z, byte w), IDictionary<TSquare, Stayable>> squares) where TSquare : struct, ISquare<TSquare>
    {
        if (!fieldCreated || squares.Count == 0) return;

        Console.WriteLine($"Поле: X={_x}, Y={_y}, Z={_z}, W={_w}");
        Console.WriteLine();

        if (_z == 0 && _w == 0)
            Draw2DSlice(0, 0, new Dictionary<TSquare, Stayable>());
        else
            for (byte currentW = _w; currentW > 0; currentW--)
            {
                Console.WriteLine($"W={currentW - 1}:");
                for (byte currentZ = _z; currentZ > 0; currentZ--)
                {
                    Console.WriteLine($"Z={currentZ - 1}:\n");
                    Draw2DSlice(currentZ, currentW, new Dictionary<TSquare, Stayable>());
                    Console.WriteLine();
                }
                Console.WriteLine("----------------------------------------");
            }
    }
    private static void Draw2DSlice<TSquare>(byte currentZ, byte currentW, IDictionary<TSquare, Stayable> squares) where TSquare : struct, ISquare<TSquare>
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