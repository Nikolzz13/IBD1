using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Задание 1.3 — вариант 16");
Console.WriteLine("Две лампы соединены параллельно.");
Console.WriteLine("По напряжению U, общему току I и току первой лампы I1 найти I2 и R2.");

double voltage = ReadPositiveOrZero("Введите напряжение U (В): ");
double totalCurrent = ReadPositive("Введите общий ток I (А): ");
double firstCurrent = ReadPositiveOrZero("Введите ток первой лампы I1 (А): ");

if (firstCurrent >= totalCurrent)
{
    Console.WriteLine("Ошибка: ток первой лампы должен быть меньше общего тока,");
    Console.WriteLine("чтобы ток второй лампы был положительным.");
    return;
}

double secondCurrent = totalCurrent - firstCurrent;
double secondResistance = voltage / secondCurrent;

Console.WriteLine();
Console.WriteLine($"Ток второй лампы: I2 = I − I1 = {secondCurrent.ToString("G", CultureInfo.CurrentCulture)} А");
Console.WriteLine($"Сопротивление второй лампы: R2 = U / I2 = {secondResistance.ToString("G", CultureInfo.CurrentCulture)} Ом");

static double ReadPositive(string prompt)
{
    while (true)
    {
        double value = ReadDouble(prompt);
        if (value > 0) return value;
        Console.WriteLine("Значение должно быть больше нуля.");
    }
}

static double ReadPositiveOrZero(string prompt)
{
    while (true)
    {
        double value = ReadDouble(prompt);
        if (value >= 0) return value;
        Console.WriteLine("Значение не может быть отрицательным.");
    }
}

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
