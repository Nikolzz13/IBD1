using System.Globalization;

const double a = 1.0;
const double b = 2.0;
const double c = 3.0;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Задание 1.1 — вариант 16");
Console.WriteLine("Вычисление функции y = a*x^2*cos(x) + (5/2)*b*cbrt(|x|) + c*ln(|x|+1)");
Console.WriteLine($"Исходные константы: a = {a}, b = {b}, c = {c}");

double x = ReadDouble("Введите x: ");

double y = a * Math.Pow(x, 2) * Math.Cos(x)
          + (5.0 / 2.0) * b * Math.Cbrt(Math.Abs(x))
          + c * Math.Log(Math.Abs(x) + 1.0);

Console.WriteLine();
Console.WriteLine($"Введённое значение: x = {x.ToString("G", CultureInfo.CurrentCulture)}");
Console.WriteLine($"Результат вычисления: y = {y.ToString("G17", CultureInfo.CurrentCulture)}");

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
