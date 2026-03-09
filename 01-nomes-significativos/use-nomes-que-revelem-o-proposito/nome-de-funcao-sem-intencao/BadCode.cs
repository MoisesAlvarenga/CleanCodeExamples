using CleanCode.Helpers;

namespace CleanCode.BadCode;

public class MethodWithoutIntentionNameExample
{
    private static void P(decimal v)
    {
        ConsoleHelper.WriteResult((v * 0.1m).ToString());
    }

    private static void Example()
    {
        P(100);
    }

    public static void ExecuteBadCode()
    {
        ConsoleHelper.WriteBadCode("Executando código ruim...");

        Console.WriteLine("");

        ConsoleHelper.WriteBadCode(@"
P(100);

static void P(decimal v)
{
    Console.WriteLine(v * 0.1m);
}
");

        Example();
    }
}