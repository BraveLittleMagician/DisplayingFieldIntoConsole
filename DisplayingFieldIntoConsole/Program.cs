public class Program
{
    private static byte _x, _y, _z, _w;
    private static bool fieldCreated = false;

    public static void Main()
    {
        SetFieldParameters(11, 11, 0, 0);
        var center = AutoCenterSquare();

        Offset2D fup = new () { Y = Offset.One};
        var patterns = new RelativePatterns<Offset2D>(fup);
        
        bool r1 = patterns.AddLevel(fup, new Offset2D { X = Offset.One, Y = Offset.One });
        bool r2 = patterns.AddOffset(fup, 1, new Offset2D { X = Offset.MinusOne, Y = Offset.One });
        bool r3 = patterns.ChangeStayable(fup, 0, new Offset2D { Y = Offset.One }, Stayable.NotStay);
        
        Offset2D bup = new() { Y = Offset.MinusOne };
        bool r4 = patterns.AddPattern(bup);
        
        bool r5 = patterns.AddLevel(bup, new Offset2D { X = Offset.One, Y = Offset.MinusOne });
        bool r6 = patterns.AddOffset(bup, 1, new Offset2D{ X = Offset.MinusOne, Y = Offset.MinusOne });
        bool r7 = patterns.ChangeStayable(bup, 0, bup, Stayable.NotStay);

        Offset2D rup = new() { X = Offset.One };
        bool r8 = patterns.AddPattern(rup);
        
        bool r9 = patterns.AddLevel(rup, new Offset2D { X = Offset.One, Y = Offset.One });
        bool r10 = patterns.AddOffset(rup, 1, new Offset2D { X = Offset.One, Y = Offset.MinusOne });
        bool r11 = patterns.ChangeStayable(rup, 0, rup, Stayable.NotStay);

        Offset2D lup = new() { X = Offset.MinusOne };
        bool r12 = patterns.AddPattern(lup);

        bool r13 = patterns.AddLevel(lup, new Offset2D { X = Offset.MinusOne, Y = Offset.One });
        bool r14 = patterns.AddOffset(lup, 1, new Offset2D { X = Offset.MinusOne, Y = Offset.MinusOne });
        bool r15 = patterns.ChangeStayable(lup, 0, lup, Stayable.NotStay);
        
        Console.WriteLine($"{r1} {r2} {r3} {r4} {r5} {r6} {r7} {r8} {r9} {r10} {r11} {r12} {r13} {r14} {r15}"); All(patterns, center);
    }

    private static void All(RelativeArea<Axes2D> relative, Square center) => DrawField(relative.GetEnumerator(center).PositionsAll);
    private static void Stayables(RelativeArea<Axes2D> relative, Square center) => DrawField(relative.GetEnumerator(center).PositionsStayables);
    private static void All(RelativePatterns<Offset2D> relative, Square center) => DrawField(relative.GetEnumerator(center).PositionsAll);
    private static void Stayables(RelativePatterns<Offset2D> relative, Square center) => DrawField(relative.GetEnumerator(center).PositionsStayables);
    private static void SetFieldParameters(byte x, byte y, byte z, byte w)
    {
        if (x == 0 || y == 0)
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
    private static void DrawField(Dictionary<Square, Stayable> squares)
    {
        if (!fieldCreated) return;

        Console.WriteLine();

        if (_z == 0 && _w == 0)
            Draw2DSlice(0, 0, squares.Where(p => p.Key.W == 0 && p.Key.Z == 0).ToDictionary(p => p.Key, p => p.Value));
        else
            for (byte currentW = _w; currentW > 0; currentW--)
            {
                Console.WriteLine($"W={currentW - 1}:");
                for (byte currentZ = _z; currentZ > 0; currentZ--)
                {
                    Console.WriteLine($"Z={currentZ - 1}:\n");
                    Draw2DSlice(currentZ, currentW, squares.Where(p => p.Key.W == 0 && p.Key.Z == 0).ToDictionary(p => p.Key, p => p.Value));
                    Console.WriteLine();
                }
                Console.WriteLine("----------------------------------------");
            }

        static void Draw2DSlice(byte currentZ, byte currentW, Dictionary<Square, Stayable> squares)
        {
            bool marked = false;
            Square min = new();
            Square max = new();
            for (byte currentY = _y; currentY > 0; currentY--)
            {
                byte temp = currentY; temp--;
                Console.Write($"{temp}".PadLeft(3, ' ')[..3].PadRight(4, ' ')[..4]);
                for (byte currentX = 0; currentX < _x; currentX++)
                {
                    Square square = new() { X = currentX, Y = temp, Z = currentZ, W = currentW };
                    char symbol = '.';
                    if (squares.TryGetValue(square, out var stayable))
                    {
                        symbol = stayable == Stayable.Stay ? '+' : '-';
                        if (!marked)
                        {
                            marked = true;
                            min = square;
                            max = square;
                        }
                        else
                        {
                            min = square < min ? square : min;
                            max = square > max ? square : max;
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
    private static void DrawField(List<Square> squares)
    {
        if (!fieldCreated) return;

        Console.WriteLine();

        if (_z == 0 && _w == 0)
            Draw2DSlice(0, 0, squares.Where(s => s.W == 0 && s.Z == 0).ToList());
        else
            for (byte currentW = _w; currentW > 0; currentW--)
            {
                Console.WriteLine($"W={currentW - 1}:");
                for (byte currentZ = _z; currentZ > 0; currentZ--)
                {
                    Console.WriteLine($"Z={currentZ - 1}:\n");
                    Draw2DSlice(currentZ, currentW, squares.Where(s => s.W == currentW && s.Z == currentZ).ToList());
                    Console.WriteLine();
                }
                Console.WriteLine("----------------------------------------");
            }

        static void Draw2DSlice(byte currentZ, byte currentW, List<Square> squares)
        {
            bool marked = false;
            Square min = new();
            Square max = new();
            for (byte currentY = _y; currentY > 0; currentY--)
            {
                byte temp = currentY; temp--;
                Console.Write($"{temp}".PadLeft(3, ' ')[..3].PadRight(4, ' ')[..4]);
                for (byte currentX = 0; currentX < _x; currentX++)
                {
                    Square square = new() { X = currentX, Y = temp, Z = currentZ, W = currentW };
                    char symbol = '.';
                    if (squares.Contains(square))
                    {
                        symbol = '+';
                        if (!marked)
                        {
                            marked = true;
                            min = square;
                            max = square;
                        }
                        else
                        {
                            min = square < min ? square : min;
                            max = square > max ? square : max;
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
    private static Square AutoCenterSquare()
    {
        return new Square() { X = (_x - 1) / 2, Y = (_y - 1) / 2, Z = (_z - 1) / 2, W = (_w - 1) / 2 };
    }
}