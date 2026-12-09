using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Задание 1.2 — вариант 16");
Console.WriteLine("Перевод угла из радиан в градусы, минуты и секунды.");

double alpha = ReadDouble("Введите угол α в радианах: ");
double totalDegrees = alpha * 180.0 / Math.PI;
string sign = totalDegrees < 0 ? "-" : "";
double absoluteDegrees = Math.Abs(totalDegrees);

long degrees = (long)Math.Floor(absoluteDegrees);
double totalMinutes = (absoluteDegrees - degrees) * 60.0;
long minutes = (long)Math.Floor(totalMinutes);
double seconds = (totalMinutes - minutes) * 60.0;

// Защита от погрешности округления около 60 секунд.
seconds = Math.Round(seconds, 6, MidpointRounding.AwayFromZero);
if (seconds >= 60.0)
{
    seconds = 0.0;
    minutes++;
}
if (minutes >= 60)
{
    minutes = 0;
    degrees++;
}

Console.WriteLine();
Console.WriteLine($"Введённый угол: α = {alpha.ToString("G", CultureInfo.CurrentCulture)} рад");
Console.WriteLine($"Величина угла: {sign}{degrees}° {minutes}' {seconds.ToString("0.######", CultureInfo.CurrentCulture)}\"");

static double ReadDouble(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
            || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            if (double.IsFinite(value))
                return value;
        }

        Console.WriteLine("Ошибка: введите корректное конечное число.");
    }
}
