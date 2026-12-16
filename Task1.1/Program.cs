using System.Globalization;

namespace Task1_1
{
    internal static class Program
    {
        private const double CoefficientA = 1.0;
        private const double CoefficientB = 2.0;
        private const double CoefficientC = 3.0;
        private const double FiveHalves = 5.0 / 2.0;
        private const double LogarithmOffset = 1.0;

        /// <summary>Точка входа: организует ввод аргумента, вычисление функции и вывод результата.</summary>
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Задание 1.1 — вариант 16");
            Console.WriteLine("Вычисление значения заданной функции.");

            double x = ReadNumber("Введите x: ");
            double result = CalculateFunction(x);
            PrintResult(x, result);
        }

        /// <summary>Считывает конечное вещественное число с повторным запросом при ошибке.</summary>
        /// <param name="prompt">Текст приглашения для ввода аргумента x.</param>
        /// <returns>Введённое конечное вещественное число.</returns>
        private static double ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if ((double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
                     || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    && double.IsFinite(value))
                    return value;

                Console.WriteLine("Ошибка: введите конечное вещественное число.");
            }
        }

        /// <summary>Вычисляет функцию по формуле варианта 16.</summary>
        /// <param name="x">Аргумент функции.</param>
        /// <returns>Вычисленное значение функции.</returns>
        private static double CalculateFunction(double x)
        {
            double quadraticPart = CoefficientA * x * x * Math.Cos(x);
            double rootPart = FiveHalves * CoefficientB * Math.Cbrt(Math.Abs(x));
            double logarithmPart = CoefficientC * Math.Log(Math.Abs(x) + LogarithmOffset);
            return quadraticPart + rootPart + logarithmPart;
        }

        /// <summary>Выводит введённый аргумент и вычисленное значение функции.</summary>
        /// <param name="x">Аргумент, введённый пользователем.</param>
        /// <param name="result">Результат вычисления функции.</param>
        private static void PrintResult(double x, double result)
        {
            Console.WriteLine();
            Console.WriteLine($"Введённое значение: x = {x.ToString("G", CultureInfo.CurrentCulture)}");
            Console.WriteLine($"Результат вычисления: y = {result.ToString("G17", CultureInfo.CurrentCulture)}");
        }
    }
}
