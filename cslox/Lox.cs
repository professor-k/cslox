namespace CsLox;

internal static class Lox
{
    private static bool _hadError;
    private static bool _hadRuntimeError;
    private static readonly Interpreter _interpreter = new();

    public static int Main(string[] args)
    {
        if (args.Length > 1)
        {
            Console.WriteLine("Usage: cslox [script]");
            return 64;
        }

        if (args.Length == 1)
        {
            return RunFile(args[0]);
        }

        RunPrompt();
        return 0;
    }

    private static int RunFile(string path)
    {
        string text = File.ReadAllText(path);
        Run(text);
        if (_hadError) return 65;
        if (_hadRuntimeError) return 70;
        return 0;
    }

    private static void RunPrompt()
    {
        while (true)
        {
            Console.Write(">");
            var line = Console.ReadLine();
            if (string.IsNullOrEmpty(line))
            {
                break;
            }
            Run(line);
            _hadError = false;
        }
    }

    private static void Run(string source)
    {
        var scanner = new Scanner(source);
        List<Token> tokens = scanner.ScanTokens();

        Parser parser = new Parser(tokens);
        Expr? expression = parser.Parse();

        if (_hadError || expression == null)
        {
            return;
        }
        Console.WriteLine(expression.Accept(new AstPrinter()));
        _interpreter.Interpret(expression);
    }

    public static void Error(int line, string message)
    {
        Report(line, "", message);
    }

    public static void Error(Token token, String message)
    {
        Report(token.Line, token.Type == TokenType.Eof ? " at end" : $" at '{token.Lexeme}'", message);
    }

    public static void RuntimeError(RuntimeError error)
    {
        Console.Error.WriteLine(error.Message +
                           "\n[line " + error.Token.Line + "]");
        _hadRuntimeError = true;
    }

    private static void Report(int line, string where, string message)
    {
        Console.Error.WriteLine($"[line {line}] Error{where}: {message}");
        _hadError = true;
    }
}