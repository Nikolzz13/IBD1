using System.Globalization;

namespace Task2_3
{
    internal static class Program
    {
        private const double VerificationTolerance = 1e-10;

        /// <summary>Точка входа: вводит параметры, решает уравнение и выводит результат проверки.</summary>
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Задание 2-3 — вариант 16");
            Console.WriteLine("Уравнение: sqrt(x + a) = b");

            double a = ReadNumber("Введите a: ");
            double b = ReadNumber("Введите b: ");

            if (!TrySolve(a, b, out double x, out double leftPart, out string message))
            {
                Console.WriteLine(message);
                return;
            }

            Console.WriteLine($"Единственное решение: x = {x:G17}");
            Console.WriteLine($"Проверка: sqrt(x + a) = {leftPart:G17}; b = {b:G17}");
        }

        /// <summary>Считывает конечное вещественное число.</summary>
        /// <param name="message">Текст приглашения, который выводится перед вводом значения.</param>
        private static double ReadNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if ((double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
                     || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    && double.IsFinite(value))
                    return value;

                Console.WriteLine("Ошибка: введите конечное вещественное число.");
            }
        }

        /// <summary>Решает уравнение и проверяет найденный корень в исходном выражении.</summary>
        /// <param name="a">Параметр a исходного уравнения.</param>
        /// <param name="b">Параметр b исходного уравнения.</param>
        /// <param name="x">Абсцисса точки либо аргумент вычисляемой функции.</param>
        /// <param name="leftPart">Вычисленное значение левой части исходного уравнения.</param>
        /// <param name="message">Текст приглашения, который выводится перед вводом значения.</param>
        private static bool TrySolve(double a, double b, out double x, out double leftPart, out string message)
        {
            x = 0.0;
            leftPart = 0.0;

            if (!HasNonNegativeRightPart(b))
            {
                message = "Решений нет: правая часть квадратного корня должна быть неотрицательной (b >= 0).";
                return false;
            }

            if (!TryCalculateRoot(a, b, out x))
            {
                message = "Не удалось получить конечное значение корня из-за выхода за диапазон double.";
                return false;
            }

            if (!TryCalculateLeftPart(x, a, out leftPart))
            {
                message = "Полученный корень не удовлетворяет области допустимых значений x + a >= 0.";
                return false;
            }

            if (!VerifyEquation(leftPart, b))
            {
                message = "Полученный корень не прошёл проверку подстановкой в исходное уравнение.";
                return false;
            }

            message = "Решение найдено и проверено.";
            return true;
        }

        /// <summary>Проверяет необходимое условие существования решения.</summary>
        /// <param name="b">Параметр b исходного уравнения.</param>
        private static bool HasNonNegativeRightPart(double b) => b >= 0.0;

        /// <summary>Вычисляет x = b² - a и проверяет конечность результата.</summary>
        /// <param name="a">Параметр a исходного уравнения.</param>
        /// <param name="b">Параметр b исходного уравнения.</param>
        /// <param name="x">Абсцисса точки либо аргумент вычисляемой функции.</param>
        private static bool TryCalculateRoot(double a, double b, out double x)
        {
            double square = b * b;
            x = square - a;
            return double.IsFinite(square) && double.IsFinite(x);
        }

        /// <summary>Проверяет ОДЗ и вычисляет левую часть исходного уравнения.</summary>
        /// <param name="x">Абсцисса точки либо аргумент вычисляемой функции.</param>
        /// <param name="a">Параметр a исходного уравнения.</param>
        /// <param name="leftPart">Вычисленное значение левой части исходного уравнения.</param>
        private static bool TryCalculateLeftPart(double x, double a, out double leftPart)
        {
            double radicand = x + a;
            if (radicand < 0.0 || !double.IsFinite(radicand))
            {
                leftPart = 0.0;
                return false;
            }

            leftPart = Math.Sqrt(radicand);
            return double.IsFinite(leftPart);
        }

        /// <summary>Проверяет равенство левой и правой частей с относительным допуском.</summary>
        /// <param name="leftPart">Вычисленное значение левой части исходного уравнения.</param>
        /// <param name="rightPart">Значение правой части исходного уравнения.</param>
        private static bool VerifyEquation(double leftPart, double rightPart)
        {
            double scale = Math.Max(Math.Abs(leftPart), Math.Abs(rightPart));
            double difference = Math.Abs(leftPart - rightPart);
            return difference <= VerificationTolerance * Math.Max(1.0, scale);
        }
    }
}
