using CleanCode.Helpers;
using System.Collections.Generic;

namespace CleanCode.BadCode;

public class BadCodeMethodName
{

     private static List<int[]> GetThem(List<int[]> list)
    {
        List<int[]> result = new();

        foreach (var x in list)
            if (x[0] == 4)
                result.Add(x);

        return result;
    }

    private static void Example()
    {   
        var list = new List<int[]>
        {
            new int[]{4, 10},
            new int[]{2, 20},
            new int[]{4, 30}
        };

        var result = GetThem(list);

        ConsoleHelper.WriteResult($"Quantidade encontrada: {result.Count}");
    }

    public static void ExecuteBadCode()
    {

        ConsoleHelper.WriteBadCode("Executando código ruim...");
    
        Console.WriteLine("");
        
        ConsoleHelper.WriteBadCode(@"
        var list = new List<int[]> {
            new int[]{4,10},
            new int[]{2,20},
            new int[]{4,30}
        };

        var result = GetThem(list);

        Console.WriteLine(result.Count);
        ");

        Example();
    }
}