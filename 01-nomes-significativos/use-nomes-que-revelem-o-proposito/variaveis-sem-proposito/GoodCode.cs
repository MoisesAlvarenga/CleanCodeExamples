using CleanCode.Helpers;

namespace CleanCode.GoodCode;

public class CleanCodeVariablesName
{
    public static void Example()
    {   
        int daysSinceAccountCreation = 5;
        ConsoleHelper.WriteResult($"Dias desde a criação da conta: {daysSinceAccountCreation}");
    }

    public static void CleanCodeExecute()
    {
        ConsoleHelper.WriteGoodCode("Executando código limpo...");

        Console.WriteLine("");

        ConsoleHelper.WriteGoodCode("int daysSinceAccountCreation = 5;");
        ConsoleHelper.WriteGoodCode("Console.WriteLine($\"Dias desde a criação da conta: {daysSinceAccountCreation}\");");

        Example();
    }
}