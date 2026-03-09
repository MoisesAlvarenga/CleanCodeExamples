using CleanCode.BadCode;
using CleanCode.GoodCode;
using CleanCode.Helpers;

ConsoleHelper.WriteTitle("Use nomes que revelem o propósito - Variáveis sem propósito");
Console.WriteLine("");
BadCodeVariablesName.BadCodeExecute();
Console.WriteLine("");
CleanCodeVariablesName.CleanCodeExecute();
Console.WriteLine("");
ConsoleHelper.WriteTitle("Use nomes que revelem o propósito - Método sem significado");
BadCodeMethodName.ExecuteBadCode();
Console.WriteLine("");
CleanCodeMethodName.ExecuteGoodCode();
Console.WriteLine("");
ConsoleHelper.WriteTitle("Use nomes que revelem o propósito - Nome de função sem intenção");
MethodWithoutIntentionNameExample.ExecuteBadCode();
Console.WriteLine("");
IntentionalMethodNameExample.ExecuteGoodCode();
