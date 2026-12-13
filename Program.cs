byte _x = 0, _y = 0, _z = 0, _w = 0;
bool _fieldCreated = false;
Square _center = Square.Zero;

#region RelativeArea
RelativeArea<Square2D, D2> area = new();
area = area
    .WithRemovedAble(1)
    .WithIncreasedRadius()
    .WithAddedAble(2)
    .WithIncreasedRadius()
    .WithAddedAble(3);

Output<Square2D, D2>(area);
All(area);
Stays(area);
#endregion

#region RelativeGraph
RelativeGraph<Square2D, D2> graph = new();
graph.Add(new Square2D(0, 0), length: 4, [2, 3, 4]);
graph.Add(new Square2D(4, 1), length: 0, [0]);
graph.Add(new Square2D(4, 2), length: 0, [0]);
graph.Add(new Square2D(4, -1), length: 0, [0]);
graph.Add(new Square2D(4, -2), length: 0, [0]);
graph.Add(new Square2D(-1, 1), length: 2);
graph.SetAble(new Square2D(-1, 1), true);
graph.SetAble(new Square2D(1, 1), true);

Output<Square2D, D2>(graph);
All(graph);
Stays(graph);
#endregion

#region PatternStepBudget
Square2D[] stayCells =
[
    new(2, 0), new(-2, 0), new(0, 2), new(0, -2),
    new(2, 2), new(-2, 2), new(2, -2), new(-2, -2),
    new(3, 0), new(-3, 0), new(0, 3), new(0, -3)
];
PatternStepBudget<Square2D, D2> stepBudget = new(stayCells, maxSteps: 3);

Output<Square2D, D2>(stepBudget);
All(stepBudget);
Stays(stepBudget);
#endregion

#region Pattern
Pattern<Square, D2> pattern = new(new Square(1, 0, 0, 0));
pattern = pattern
    .WithAdded([new Square(2, 0, 0, 0), new Square(-1, 0, 0, 0), new Square(-2, 0, 0, 0)], true)
    .WithAdded([new Square(0, 1, 0, 0), new Square(0, -1, 0, 0)], false)
    .WithAdded([new Square(0, 2, 0, 0), new Square(0, -2, 0, 0)], true);

Output<Square, D2>(pattern);
All(pattern);
Stays(pattern);
#endregion

#region PatternPathSet
MoveRule<Square2D>[] rules =
[
    new([new(new Square2D(1, 1), able: false, repeat: 2), new(new Square2D(1, 0), able: true, repeat: 1)]),
    new([new(new Square2D(1, -1), able: false, repeat: 2), new(new Square2D(1, 0), able: true, repeat: 1)]),
    new([new(new Square2D(-1, 1), able: false, repeat: 2), new(new Square2D(-1, 0), able: true, repeat: 1)]),
    new([new(new Square2D(-1, -1), able: false, repeat: 2), new(new Square2D(-1, 0), able: true, repeat: 1)])
];

PatternPathSet<Square2D, D2> pathSet = new(rules, maxRepeat: 4);

Output<Square2D, D2>(pathSet);
All(pathSet);
Stays(pathSet);
#endregion

#region PawnMove

Pattern<Square2D, D2> pawnMove = new(new Square2D(0, 1));
Pattern<Square2D, D2> pawnAttack = new Pattern<Square2D, D2>(new Square2D(-1, 1))
    .WithAdded(new Square2D(1, 1), purpose: true);

var pawnAction = new MoveAttackSameButDifferentPositionsOnSquare<Pattern<Square2D, D2>, Square2D, D2>(pawnMove, pawnAttack);

OutputDouble<Square2D, D2>(pawnAction);
AllDouble(pawnAction);
StaysDouble(pawnAction);

#endregion

Console.ReadLine();

void Output<TPosition, TDim>(ISequence<TPosition> r) where TPosition : struct, ISquare<TPosition>, ISquareOfDim<TDim> where TDim : struct, IDim
{
    if (r is RelativeGraph<TPosition, TDim> g)
    {
        Console.WriteLine($"RelativeGraph: Total nodes: {g.Count}");
        foreach (var node in g.Nodes) Console.WriteLine(node);
    }
    else if (r is RelativeArea<TPosition, TDim> a)
        Console.WriteLine($"RelativeArea: Axes={a.ActiveAxes}, Radius={a.MaxStepsFromStart}, Circle={a.IsCircle}, Stayables=[{string.Join(", ", a.Ables)}]");
    else if (r is Pattern<TPosition, TDim> p)
        Console.WriteLine($"Pattern: {p}, MaxStepsFromStart={p.MaxStepsFromStart}");
    else if (r is PatternStepBudget<TPosition, TDim> sb)
        Console.WriteLine($"PatternStepBudget: MaxStepsFromStart={sb.MaxStepsFromStart}, Axes={sb.ActiveAxes}, StayCells={sb.StayCells.Count}");
    else if (r is PatternPathSet<TPosition, TDim> ps)
        Console.WriteLine($"PatternPathSet: ActiveAxes={ps.ActiveAxes}");

    Console.WriteLine();
}
void OutputDouble<TSquare, TDim>(IMoveAttackSequenceOnSquares<TSquare, TDim> r)
    where TSquare : struct, ISquare<TSquare>, ISquareOfDim<TDim>
    where TDim : struct, IDim
{
    Console.WriteLine($"{r.GetType().Name}: ActiveAxes={r.ActiveAxes}");
    if (r is MoveAttackCompletelyDifferent<Pattern<TSquare, TDim>, Pattern<TSquare, TDim>, TSquare> p)
    {
        Console.WriteLine($"  Move: {p.MoveSequence}");
        Console.WriteLine($"  Attack: {p.AttackSequence}");
    }
    Console.WriteLine();
}

void OutputDoubleDifferentDim<TSquare, ADim, BDim>(IMoveAttackSequenceOnSquares<TSquare, ADim, BDim> r)
    where TSquare : struct, ISquare<TSquare>, ISquareOfDim<ADim>, ISquareOfDim<BDim>
    where ADim : struct, IDim
    where BDim : struct, IDim
{
    Console.WriteLine($"{r.GetType().Name}: MoveAxes={r.MoveActiveAxes}, AttackAxes={r.AttackActiveAxes}");
    Console.WriteLine();
}
void All<TPosition>(ISequence<TPosition> r, bool log = false) where TPosition : struct, ISquare<TPosition>  => RenderSequence(r, all: true, log: log);
void AllDouble<TPosition>(IMoveAttackSequence<TPosition> r, bool log = false) where TPosition : struct, ISquare<TPosition> => RenderDoubleSequence(r, onlyActives: false, log: log);
void Stays<TPosition>(ISequence<TPosition> r, bool log = false) where TPosition : struct, ISquare<TPosition> => RenderSequence(r, all: false, log: log);
void StaysDouble<TPosition>(IMoveAttackSequence<TPosition> r, bool log = false) where TPosition : struct, ISquare<TPosition> => RenderDoubleSequence(r, onlyActives: true, log: log);
void RenderSequence<TPosition>(ISequence<TPosition> r, bool all, bool log) where TPosition : struct, ISquare<TPosition>
{

    if (!_fieldCreated) MakeField();
    Console.WriteLine();
    if (all) Console.WriteLine("Все клетки: ");
    else Console.WriteLine("'Stay' клетки: ");

    var start = TPosition.Zero.WithValuesFrom(_center);
    var enumerator = r.GetEnumerator(start);

    if (all)
    {
        var dict = enumerator.PositionsAll.ToDictionary(
            kvp => Square.Zero.WithValuesFrom(kvp.Key),
            kvp => kvp.Value);

        if (log)
        {
            foreach (var s in dict) Console.WriteLine($"    {s}");
        }
        else
        {
            DrawField(dict);
        }
    }
    else
    {
        var set = enumerator.PositionsAble
            .Select(p => Square.Zero.WithValuesFrom(p))
            .ToHashSet();

        if (log)
        {
            foreach (var s in set) Console.WriteLine($"    {s}");
        }
        else
        {
            DrawField(set.ToDictionary(s => s, _ => true));
        }
    }
}
void RenderDoubleSequence<TPosition>(IMoveAttackSequence<TPosition> r, bool onlyActives, bool log) where TPosition : struct, ISquare<TPosition>
{
    if (!_fieldCreated) MakeField();
    Console.WriteLine();
    Console.WriteLine(onlyActives ? "Активные клетки (ход/атака): " : "Все клетки (включая транзитные): ");

    var start = TPosition.Zero.WithValuesFrom(_center);
    var enumerator = r.GetEnumerator(start);

    var dict = enumerator.PositionsAll
        .Where(kvp => !onlyActives || kvp.Value.CanStopAt || kvp.Value.IsAttackable)
        .ToDictionary(
            kvp => Square.Zero.WithValuesFrom(kvp.Key),
            kvp => kvp.Value);

    if (log)
    {
        foreach (var s in dict) Console.WriteLine($"    {s.Key}: {s.Value}");
    }
    else
        DrawDoubleField(dict);
}

void DrawField(Dictionary<Square, bool> squares)
{
    if (_z == 0 && _w == 0)
    {
        Draw2DSlice(0, 0, squares);
        return;
    }

    byte maxW = Math.Max((byte)1, _w);
    byte maxZ = Math.Max((byte)1, _z);

    for (int currentW = maxW - 1; currentW >= 0; currentW--)
    {
        if (_w > 0) Console.WriteLine($"W={currentW}:");

        for (int currentZ = maxZ - 1; currentZ >= 0; currentZ--)
        {
            if (_z > 0) Console.WriteLine($"Z={currentZ}:\n");
            Draw2DSlice((byte)currentZ, (byte)currentW, squares);
            Console.WriteLine();
        }

        if (_w > 0) Console.WriteLine("----------------------------------------");
    }

    void Draw2DSlice(byte sliceZ, byte sliceW, Dictionary<Square, bool> allSquares)
    {
        bool marked = false;
        Square min = Square.Zero;
        Square max = Square.Zero;

        for (int currentY = _y - 1; currentY >= 0; currentY--)
        {
            Console.Write($"{currentY,-4}");
            for (byte currentX = 0; currentX < _x; currentX++)
            {
                Square square = new(currentX, currentY, sliceZ, sliceW);
                char symbol = '.';

                if (allSquares.TryGetValue(square, out var stayable))
                {
                    symbol = stayable ? '+' : '=';
                    if (!marked)
                    {
                        marked = true;
                        min = square;
                        max = square;
                    }
                    else
                    {
                        if (square.CompareTo(min) < 0) min = square;
                        if (square.CompareTo(max) > 0) max = square;
                    }
                }
                Console.Write($"{symbol} ");
            }
            Console.WriteLine();
        }

        Console.Write("    ");
        for (byte currentX = 0; currentX < _x; currentX++)
            Console.Write($"{currentX,-2}");
        Console.WriteLine("\n");

        if (marked)
        {
            Console.WriteLine($"min: {min}; max: {max}\n");
        }
    }
}
void DrawDoubleField(Dictionary<Square, PositionInfo> squares)
{
    if (_z == 0 && _w == 0)
    {
        Draw2DSlice(0, 0, squares);
        return;
    }

    byte maxW = Math.Max((byte)1, _w);
    byte maxZ = Math.Max((byte)1, _z);

    for (int currentW = maxW - 1; currentW >= 0; currentW--)
    {
        if (_w > 0) Console.WriteLine($"W={currentW}:");

        for (int currentZ = maxZ - 1; currentZ >= 0; currentZ--)
        {
            if (_z > 0) Console.WriteLine($"Z={currentZ}:\n");
            Draw2DSlice((byte)currentZ, (byte)currentW, squares);
            Console.WriteLine();
        }

        if (_w > 0) Console.WriteLine("----------------------------------------");
    }

    void Draw2DSlice(byte sliceZ, byte sliceW, Dictionary<Square, PositionInfo> allSquares)
    {
        bool marked = false;
        Square min = Square.Zero;
        Square max = Square.Zero;

        for (int currentY = _y - 1; currentY >= 0; currentY--)
        {
            Console.Write($"{currentY,-4}");
            for (byte currentX = 0; currentX < _x; currentX++)
            {
                Square square = new(currentX, currentY, sliceZ, sliceW);
                char symbol = '.';

                if (allSquares.TryGetValue(square, out var info))
                {
                    symbol = (info.CanStopAt, info.IsAttackable) switch
                    {
                        (true, true) => 'X',
                        (true, false) => '+',
                        (false, true) => '*',
                        (false, false) => '='
                    };

                    if (!marked)
                    {
                        marked = true;
                        min = square;
                        max = square;
                    }
                    else
                    {
                        if (square.CompareTo(min) < 0) min = square;
                        if (square.CompareTo(max) > 0) max = square;
                    }
                }
                Console.Write($"{symbol} ");
            }
            Console.WriteLine();
        }

        Console.Write("    ");
        for (byte currentX = 0; currentX < _x; currentX++)
            Console.Write($"{currentX,-2}");
        Console.WriteLine("\n");

        if (marked)
        {
            Console.WriteLine($"min: {min}; max: {max}\n");
        }
    }
}
void SetFieldParameters(byte x, byte y, byte z, byte w)
{
    if (x == 0 || y == 0)
    {
        Console.WriteLine("Поле пустое (x или y равно 0)");
        return;
    }
    if (!ValidateDimensions(x, y, z, w))
    {
        Console.WriteLine("Недопустимая команда: нули могут быть только в конце. Примеры: (4,2,0,0) допустимо, (4,0,2,0) недопустимо.");
        return;
    }

    _x = x;
    _y = y;
    _z = z;
    _w = w;
    _fieldCreated = true;

    static bool ValidateDimensions(byte x, byte y, byte z, byte w)
    {
        ReadOnlySpan<byte> dims = [x, y, z, w];
        for (int i = 0; i < dims.Length; i++)
        {
            if (dims[i] == 0)
            {
                for (int j = i + 1; j < dims.Length; j++)
                {
                    if (dims[j] != 0) return false;
                }
            }
        }
        return true;
    }
}
void MakeField()
{
    SetFieldParameters(13, 13, 0, 0);
    _center = AutoCenterSquare();
}
Square AutoCenterSquare() => new(
    Math.Max(0, (_x - 1) / 2),
    Math.Max(0, (_y - 1) / 2),
    Math.Max(0, (_z - 1) / 2),
    Math.Max(0, (_w - 1) / 2)
);