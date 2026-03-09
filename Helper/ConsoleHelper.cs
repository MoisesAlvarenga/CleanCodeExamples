using Spectre.Console;

namespace CleanCode.Helpers;

public static class ConsoleHelper
{
   public static void WriteTitle(string message)
    {
        AnsiConsole.Write(new Rule($"[bold blue]{Markup.Escape(message)}[/]"));
    }

    public static void WriteBadCode(string code)
    {
        AnsiConsole.MarkupLine($"[bold red]{Markup.Escape(code)}[/]");
    }

    public static void WriteGoodCode(string code)
    {
        AnsiConsole.MarkupLine($"[bold green]{Markup.Escape(code)}[/]");
    }

    public static void WriteResult(string result)
    {
        AnsiConsole.MarkupLine($"[bold yellow]{Markup.Escape(result)}[/]");
    }
}