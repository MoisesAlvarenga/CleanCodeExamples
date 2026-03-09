using CleanCode.Helpers;

namespace CleanCode.BadCode;

public class BadCodeVariablesName
{
    public static void Example()
    {
        int d = 5;

        ConsoleHelper.WriteResult($"Valor: {d}");
    }

    public static void BadCodeExecute()
    {
        ConsoleHelper.WriteBadCode("Executando código ruim...");

        Console.WriteLine("");

        ConsoleHelper.WriteBadCode("int d = 5;");
        ConsoleHelper.WriteBadCode("Console.WriteLine($\"Valor: {d}\");");

        Example();
    }
}