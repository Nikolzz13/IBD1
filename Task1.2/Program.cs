using System.Globalization;

namespace Task1_2
{
    internal static class Program
    {
        private const double RadiansToDegrees = 180.0 / Math.PI;
        private const double MinutesPerDegree = 60.0;
        private const double SecondsPerMinute = 60.0;
        private const int SecondsPrecision = 6;

        private readonly record struct AngleDms(string Sign, long Degrees, long Minutes, double Seconds);

        /// <summary>Точка входа: организует ввод, преобразование угла и вывод результата.</summary>
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Задание 1.2 — вариант 16");
            double radians = ReadRadians();
            AngleDms result = ConvertRadiansToDms(radians);
            PrintResult(radians, result);
        }

        /// <summary>Считывает конечное значение угла в радианах.</summary>
        private static double ReadRadians()
        {
            while (true)
            {
                Console.Write("Введите угол α в радианах: ");
                string? input = Console.ReadLine();
                if ((double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
                     || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    && double.IsFinite(value))
                    return value;

                Console.WriteLine("Ошибка: введите конечное вещественное число.");
            }
        }

        /// <summary>Преобразует радианы в нормализованное представление градусы-минуты-секунды.</summary>
        private static AngleDms ConvertRadiansToDms(double radians)
        {
            double decimalDegrees = CalculateDecimalDegrees(Math.Abs(radians));
            long degrees = ExtractWholeUnits(decimalDegrees);
            double decimalMinutes = CalculateRemainder(decimalDegrees, degrees) * MinutesPerDegree;
            long minutes = ExtractWholeUnits(decimalMinutes);
            double seconds = CalculateSeconds(CalculateRemainder(decimalMinutes, minutes));
            NormalizeComponents(ref degrees, ref minutes, ref seconds);

            string sign = Math.Sign(radians) < 0 ? "-" : "";
            return new AngleDms(sign, degrees, minutes, seconds);
        }

        /// <summary>Вычисляет абсолютную величину угла в десятичных градусах.</summary>
        private static double CalculateDecimalDegrees(double radians) => radians * RadiansToDegrees;

        /// <summary>Выделяет целую часть неотрицательного значения.</summary>
        private static long ExtractWholeUnits(double value) => checked((long)Math.Floor(value));

        /// <summary>Вычисляет дробную часть после выделения целых единиц.</summary>
        private static double CalculateRemainder(double value, long wholeUnits) => value - wholeUnits;

        /// <summary>Переводит дробную часть минуты в секунды с заданной точностью.</summary>
        private static double CalculateSeconds(double fractionalMinute) =>
            Math.Round(fractionalMinute * SecondsPerMinute, SecondsPrecision, MidpointRounding.AwayFromZero);

        /// <summary>Исправляет перенос 60 секунд в минуту и 60 минут в градус.</summary>
        private static void NormalizeComponents(ref long degrees, ref long minutes, ref double seconds)
        {
            if (seconds >= SecondsPerMinute)
            {
                seconds = 0.0;
                minutes++;
            }

            if (minutes >= (long)MinutesPerDegree)
            {
                minutes = 0;
                degrees++;
            }
        }

        /// <summary>Выводит исходный угол и результат преобразования.</summary>
        private static void PrintResult(double radians, AngleDms angle)
        {
            Console.WriteLine($"Введённый угол: α = {radians.ToString("G", CultureInfo.CurrentCulture)} рад");
            Console.WriteLine($"Результат: {angle.Sign}{angle.Degrees}° {angle.Minutes}' {angle.Seconds.ToString("0.######", CultureInfo.CurrentCulture)}\"");
        }
    }
}
