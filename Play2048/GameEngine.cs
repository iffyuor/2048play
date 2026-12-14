namespace Play2048;

/// <summary>Хранит поле игры и отвечает за появление начальных плиток.</summary>
public sealed class GameEngine
{
    public const int Size = 4;
    private readonly Random _random = new();

    public int[,] Board { get; } = new int[Size, Size];

    public GameEngine()
    {
        Reset();
    }

    public void Reset()
    {
        Array.Clear(Board);
        AddRandomTile();
        AddRandomTile();
    }

    /// <summary>Добавляет 2 (90%) или 4 (10%) в случайную свободную клетку.</summary>
    public bool AddRandomTile()
    {
        var emptyCells = new List<(int Row, int Column)>();
        for (var row = 0; row < Size; row++)
        for (var column = 0; column < Size; column++)
            if (Board[row, column] == 0)
                emptyCells.Add((row, column));

        if (emptyCells.Count == 0)
            return false;

        var cell = emptyCells[_random.Next(emptyCells.Count)];
        Board[cell.Row, cell.Column] = _random.Next(10) == 0 ? 4 : 2;
        return true;
    }

    /// <summary>Проверяет, существует ли ход в любом направлении.</summary>
    public bool HasAvailableMove()
    {
        for (var row = 0; row < Size; row++)
        for (var column = 0; column < Size; column++)
        {
            if (Board[row, column] == 0)
                return true;

            if (column + 1 < Size && Board[row, column] == Board[row, column + 1])
                return true;

            if (row + 1 < Size && Board[row, column] == Board[row + 1, column])
                return true;
        }

        return false;
    }
}
