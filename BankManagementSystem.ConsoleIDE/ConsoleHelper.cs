namespace BankManagementSystem.ConsoleIDE;

public static class ConsoleHelper
{
    public static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nERROR: {message}");
        Console.ResetColor();
    }

    public static void ShowSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n{message}");
        Console.ResetColor();
    }

    public static void ShowWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nWARNING: {message}");
        Console.ResetColor();
    }

    public static void WaitForKey()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey(true);
    }

    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine($"=== {title} ===\n");
    }

    public static string? ReadInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string message)
    {
        Console.Write($"\n{message} (y/n): ");
        var confirm = Console.ReadLine()?.ToLower();
        return confirm == "y" || confirm == "yes";
    }

    public static Guid? ReadGuid(string prompt)
    {
        var input = ReadInput(prompt);
        return Guid.TryParse(input, out var guid) ? guid : null;
    }

    public static decimal? ReadDecimal(string prompt)
    {
        var input = ReadInput(prompt);
        return decimal.TryParse(input, out var value) ? value : null;
    }

    public static DateTime? ReadDate(string prompt)
    {
        var input = ReadInput(prompt);
        return DateTime.TryParse(input, out var date) ? date : null;
    }

    public static string Truncate(string value, int length)
    {
        if (string.IsNullOrEmpty(value)) return value;
        return value.Length > length ? value.Substring(0, length) + "..." : value;
    }
}