public class Program
{
    public static void Main()
    {
        var left = new Offset2D { X = Offset.MinusOne };
        var right = new Offset2D { X = Offset.One };
        var rightUp = new Offset2D { X = Offset.One, Y = Offset.One };
        var up = new Offset2D { Y = Offset.One };

        var patterns = new RelativePatterns<Offset2D>(right);
        patterns = patterns.AddOffset(right, 0, rightUp, Stayable.Stay);
        patterns = patterns.AddLevel(right, up, Stayable.Stay);

        var combined1 = new MovementCombined<RelativePatterns<Offset2D>, RoomT<Square>, Square>(patterns);
        Piece pawn = new();
        pawn.Movements.Add(combined1);

        Console.WriteLine("Пешка: ");
        All(pawn);

        RelativePatterns<Offset2D> modifierOfPatterns = new RelativePatterns<Offset2D>(left).AddPattern(right, Stayable.Stay);
        Console.WriteLine("Модификатор: ");
        All(modifierOfPatterns);

        IncreaserOfPatterns<Offset2D> modifier1 = new(modifierOfPatterns);
        if (pawn.Movements.TryToGet(typeof(RoomT<Square>), out var movement1))
            movement1.Modifiers.Add(modifier1, isAttack: false);

        Console.WriteLine("Пешка с модификатором:");
        All(pawn);

        var enumerator = patterns.GetEnumerator(_center);
        var path = new PathSquare(new Square[]
        {
            _center,
            _center + new Square { X = 1, Y = 1 },
            _center + new Square { X = 1, Y = 2 }
        });

        bool canMove = enumerator.CanMoveTo(path);
        Console.WriteLine($"Можно ли двигаться по пути: {canMove}");
    }

    #region Методы

    private static byte _x, _y, _z, _w;
    private static bool _fieldCreated = false;
    private static Square _center = new();

    private static void All<TPosition, TSelf>(ISequence<TPosition, TSelf> r, bool log = false) where TSelf : notnull, new() where TPosition : struct
    {
        if (log) LogField(r, true);
        else DrawField(r, true);
    }
    private static void Stays<TPosition, TSelf>(ISequence<TPosition, TSelf> r, bool log = false) where TSelf : notnull, new() where TPosition : struct
    {
        if (log) LogField(r, false);
        else DrawField(r, false);
    }

    private static void DrawField<TPosition, TSelf>(ISequence<TPosition, TSelf> r, bool all) where TSelf : notnull, new() where TPosition : struct
    {
        if (!_fieldCreated) MakeField();
        Console.WriteLine();
        if (r is ISequence<Square, TSelf> sequence)
        {
            if (all)
                DrawField(sequence.GetEnumerator(_center).PositionsAll);
            else
                DrawField(sequence.GetEnumerator(_center).PositionsStayables);
        }
    }
    private static void LogField<TPosition, TSelf>(ISequence<TPosition, TSelf> r, bool all) where TSelf : notnull, new() where TPosition : struct
    {
        if (!_fieldCreated) MakeField();
        Console.WriteLine();
        if (r is ISequence<Square, TSelf> sequence)
        {
            if (all)
                LogField(sequence.GetEnumerator(_center).PositionsAll);
            else
                LogField(sequence.GetEnumerator(_center).PositionsStayables);
        }
    }
    private static void DrawField(Dictionary<Square, Stayable> squares)
    {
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
        if (!_fieldCreated) MakeField();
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
    private static void LogField(Dictionary<Square, Stayable> squares)
    {
        foreach (var s in squares)
            Console.WriteLine($"    {s}");
    }
    private static void LogField(List<Square> squares)
    {
        foreach (var s in squares)
            Console.WriteLine($"    {s}");
    }

    private static void All(Piece piece, bool log = false, bool fromZero = false, bool onlyMovement = true)
    {
        if (log)
        {
            if (fromZero)
                LogField(piece, Square.Zero, onlyMovement);
            else
            {
                if (!_fieldCreated) MakeField();
                LogField(piece, _center, onlyMovement);
            }
        }
        else
        {
            if (!fromZero)
            {
                if (!_fieldCreated) MakeField();
                DrawField(piece, _center, false, onlyMovement);
            }
            else
                DrawField(piece, Square.Zero, false, onlyMovement);
        }
    }
    private static void Stays(Piece piece, bool log = false, bool fromZero = false, bool onlyMovement = true)
    {
        if (log)
            LogField(piece, fromZero ? Square.Zero : _center, true, onlyMovement);
        else
        {
            if (!fromZero)
            {
                if (!_fieldCreated) MakeField();
                DrawField(piece, _center, true, onlyMovement);
            }
            else
                DrawField(piece, Square.Zero, true, onlyMovement);
        }
    }
    private static void LogField(Piece piece, Square center, bool stayables, bool onlyMovement = true)
    {
        int n = 1;
        foreach (var m in piece.Movements.All)
        {
            Console.WriteLine($"\nПеремещение #{n}:");
            Console.WriteLine("Квадраты перемещений:");
            if (stayables)
            {
                foreach (var s in m.GetStayables(center, false))
                    Console.WriteLine($"[{s}]");
            }
            else
            {
                foreach (var s in m.GetPositions(center, false))
                    Console.WriteLine($"[{s}]");
            }

            if (!onlyMovement)
            {
                Console.WriteLine("\nКвадраты атаки:");
                if (stayables)
                {
                    foreach (var s in m.GetStayables(center, true))
                        Console.WriteLine($"[{s}]");
                }
                else
                {
                    foreach (var s in m.GetPositions(center, true))
                        Console.WriteLine($"[{s}]");
                }
            }
            n++;
        }
        if (n == 1)
            Console.WriteLine($"Нет перемещений");
    }
    private static void DrawField(Piece piece, Square center, bool stayables, bool onlyMovement = true)
    {
        int n = 1;
        foreach (var m in piece.Movements.All)
        {
            Console.WriteLine($"\nПеремещение #{n}:");
            Console.WriteLine("Квадраты перемещений:");
            if (stayables)
                DrawField(m.GetStayables(center, false));
            else
                DrawField(m.GetPositions(center, false));

            if (!onlyMovement)
            {
                Console.WriteLine("\nКвадраты атаки:");
                if (stayables)
                    DrawField(m.GetStayables(center, true));
                else
                    DrawField(m.GetPositions(center, true));
            }
            n++;
        }
        if (n == 1)
            Console.WriteLine($"Нет перемещений");
    }

    private static void LogCanDisplace(Square[] pathArray, Piece piece) => LogCan(new PathSquare(pathArray), piece);
    private static void LogCanDisplace(int[] pathArray, Piece piece) => LogCan(new PathInt(pathArray), piece);
    private static void LogCan<T>(Path<T> path, Piece piece) where T : struct
    {
        if (piece.Movements.TryToGet(typeof(RoomT<Square>), out var movement))
        {
            var result = movement.CanDisplace(path, false);
            Console.WriteLine($"\nМожно ли двигаться по пути: {path}? {result}");
        }
    }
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
        _fieldCreated = true;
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
    private static void MakeField()
    {
        SetFieldParameters(11, 11, 0, 0);
        _center = AutoCenterSquare();
    }

    private static Square AutoCenterSquare()
    {
        return new Square() { X = (_x - 1) / 2, Y = (_y - 1) / 2, Z = (_z - 1) / 2, W = (_w - 1) / 2 };
    }
    #endregion
}