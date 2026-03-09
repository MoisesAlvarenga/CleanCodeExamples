using CleanCode.Helpers;

namespace CleanCode.GoodCode;

public class IntentionalMethodNameExample
{
    private static decimal CalculateDiscount(decimal orderAmount)
    {
        const decimal discountRate = 0.1m;
        return orderAmount * discountRate;
    }

    private static void Example()
    {
        decimal orderAmount = 100;

        decimal discount = CalculateDiscount(orderAmount);

        ConsoleHelper.WriteResult($"Desconto: {discount}");
    }

    public static void ExecuteGoodCode()
    {
        ConsoleHelper.WriteGoodCode("Executando código limpo...");

        ConsoleHelper.WriteGoodCode("");

        ConsoleHelper.WriteGoodCode(@"
decimal orderAmount = 100;

decimal discount = CalculateDiscount(orderAmount);

Console.WriteLine($""Desconto: {discount}"");

static decimal CalculateDiscount(decimal orderAmount)
{
    const decimal discountRate = 0.1m;
    return orderAmount * discountRate;
}
");

        Example();
    }
}