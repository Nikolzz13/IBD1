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
        /// <param name="message">Приглашение, которое выводится перед запросом очередного коэффициента.</param>
        /// <returns>Введённое конечное вещественное число.</returns>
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
        /// <param name="a">Коэффициент a в подкоренном выражении x + a.</param>
        /// <param name="b">Правая часть уравнения √(x + a) = b.</param>
        /// <param name="x">Выходной параметр для найденного значения неизвестной x.</param>
        /// <param name="leftPart">Выходной параметр для вычисленного значения √(x + a).</param>
        /// <param name="message">Результирующее сообщение: причина отказа или подтверждение успешной проверки.</param>
        /// <returns><see langword="true"/>, если решение найдено и прошло проверку подстановкой.</returns>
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
        /// <param name="b">Правая часть уравнения √(x + a) = b.</param>
        /// <returns><see langword="true"/>, если правая часть неотрицательна и уравнение может иметь решение.</returns>
        private static bool HasNonNegativeRightPart(double b) => b >= 0.0;

        /// <summary>Вычисляет x = b² - a и проверяет конечность результата.</summary>
        /// <param name="a">Параметр a исходного уравнения.</param>
        /// <param name="b">Параметр b исходного уравнения.</param>
        /// <param name="x">Выходной параметр для найденного значения неизвестной x.</param>
        /// <returns><see langword="true"/>, если квадрат b и найденное x представимы конечными значениями типа <see cref="double"/>.</returns>
        private static bool TryCalculateRoot(double a, double b, out double x)
        {
            double square = b * b;
            x = square - a;
            return double.IsFinite(square) && double.IsFinite(x);
        }

        /// <summary>Проверяет ОДЗ и вычисляет левую часть исходного уравнения.</summary>
        /// <param name="x">Кандидат на решение уравнения.</param>
        /// <param name="a">Параметр a из подкоренного выражения x + a.</param>
        /// <param name="leftPart">Выходной параметр для значения √(x + a).</param>
        /// <returns><see langword="true"/>, если подкоренное выражение неотрицательно и его корень конечен.</returns>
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
        /// <param name="leftPart">Вычисленное значение левой части √(x + a).</param>
        /// <param name="rightPart">Введённое значение правой части b.</param>
        /// <returns><see langword="true"/>, если разность частей не превышает заданный относительный допуск.</returns>
        private static bool VerifyEquation(double leftPart, double rightPart)
        {
            double scale = Math.Max(Math.Abs(leftPart), Math.Abs(rightPart));
            double difference = Math.Abs(leftPart - rightPart);
            return difference <= VerificationTolerance * Math.Max(1.0, scale);
        }
    }
}
