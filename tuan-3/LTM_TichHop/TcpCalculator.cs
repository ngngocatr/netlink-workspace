namespace LTM_TichHop;

internal static class TcpCalculator
{
    public static string ProcessCommand(string command)
    {
        string[] parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 4 && parts[0].Equals("CALC", StringComparison.OrdinalIgnoreCase) && double.TryParse(parts[1], out double first) && double.TryParse(parts[3], out double second))
        {
            return parts[2] switch
            {
                "+" => (first + second).ToString(),
                "-" => (first - second).ToString(),
                "*" => (first * second).ToString(),
                "/" when second != 0 => (first / second).ToString(),
                "/" => "ERROR: không thể chia cho 0",
                _ => "ERROR: phép toán không hợp lệ"
            };
        }
        if (parts.Length == 2 && parts[0].Equals("CHECK", StringComparison.OrdinalIgnoreCase) && long.TryParse(parts[1], out long number))
        {
            return $"{(number % 2 == 0 ? "chẵn" : "lẻ")}, {(IsPrime(number) ? "nguyên tố" : "không nguyên tố")}";
        }
        return "ERROR: lệnh không hợp lệ";
    }

    private static bool IsPrime(long number)
    {
        if (number < 2) return false;
        for (long divisor = 2; divisor * divisor <= number; divisor++) if (number % divisor == 0) return false;
        return true;
    }
}
