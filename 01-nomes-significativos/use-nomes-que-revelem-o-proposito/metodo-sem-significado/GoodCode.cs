using CleanCode.Helpers;

namespace CleanCode.GoodCode;

public class CleanCodeMethodName
{
    private static List<Cell> GetFlaggedCells(List<Cell> gameBoard)
    {
        List<Cell> flaggedCells = new();

        foreach (var cell in gameBoard)
        {
            if (cell.IsFlagged)
                flaggedCells.Add(cell);
        }

        return flaggedCells;
    }

    private static void Example()
    {
        var gameBoard = new List<Cell>
        {
            new Cell(true),
            new Cell(false),
            new Cell(true)
        };

        var flaggedCells = GetFlaggedCells(gameBoard);

        ConsoleHelper.WriteResult($"Células marcadas: {flaggedCells.Count}");
    }

    public static void ExecuteGoodCode()
    {
        ConsoleHelper.WriteGoodCode("Executando código bom...");
    
        Console.WriteLine("");

        ConsoleHelper.WriteGoodCode(@"
        var gameBoard = new List<Cell>
        {
            new Cell(true),
            new Cell(false),
            new Cell(true)
        };

        var flaggedCells = GetFlaggedCells(gameBoard);

        Console.WriteLine($""Células marcadas: {flaggedCells.Count}"");
        ");

        Example();
    }
}

public class Cell
{
    public bool IsFlagged { get; }

    public Cell(bool isFlagged)
    {
        IsFlagged = isFlagged;
    }
}