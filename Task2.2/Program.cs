using System.Globalization;

namespace Task2_2
{
    internal static class Program
    {
        private const double ComparisonTolerance = 1e-12;

        /// <summary>Точка входа: вводит координаты, рассчитывает расстояния и определяет более удалённую точку.</summary>
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Задание 2-2 — вариант 16");

            double x1 = ReadNumber("Введите x1: ");
            double y1 = ReadNumber("Введите y1: ");
            double x2 = ReadNumber("Введите x2: ");
            double y2 = ReadNumber("Введите y2: ");

            double distance1 = CalculateDistance(x1, y1);
            double distance2 = CalculateDistance(x2, y2);
            PrintDistances(x1, y1, distance1, x2, y2, distance2);

            int comparison = CompareDistances(x1, y1, x2, y2);
            PrintComparison(comparison);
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

        /// <summary>Вычисляет евклидово расстояние с масштабированием координат.</summary>
        /// <param name="x">Абсцисса точки либо аргумент вычисляемой функции.</param>
        /// <param name="y">Ордината точки либо вычисленное значение функции.</param>
        private static double CalculateDistance(double x, double y)
        {
            GetScaledNorm(x, y, out double scale, out double factor);
            return scale * factor;
        }

        /// <summary>Сравнивает расстояния с относительным допуском, не возводя большие координаты в квадрат.</summary>
        /// <param name="x1">Абсцисса первой точки A.</param>
        /// <param name="y1">Ордината первой точки A.</param>
        /// <param name="x2">Абсцисса второй точки B.</param>
        /// <param name="y2">Ордината второй точки B.</param>
        private static int CompareDistances(double x1, double y1, double x2, double y2)
        {
            GetScaledNorm(x1, y1, out double scale1, out double factor1);
            GetScaledNorm(x2, y2, out double scale2, out double factor2);

            if (scale1 <= 0.0)
                return scale2 <= 0.0 ? 0 : -1;
            if (scale2 <= 0.0)
                return 1;

            double commonScale = Math.Max(scale1, scale2);
            double normalized1 = (scale1 / commonScale) * factor1;
            double normalized2 = (scale2 / commonScale) * factor2;

            if (AreApproximatelyEqual(normalized1, normalized2))
                return 0;

            return normalized1 > normalized2 ? 1 : -1;
        }

        /// <summary>Представляет норму как произведение масштаба и ограниченного множителя.</summary>
        /// <param name="x">Абсцисса точки либо аргумент вычисляемой функции.</param>
        /// <param name="y">Ордината точки либо вычисленное значение функции.</param>
        /// <param name="scale">Масштабный множитель для устойчивого вычисления нормы.</param>
        /// <param name="factor">Ограниченный множитель нормы после масштабирования.</param>
        private static void GetScaledNorm(double x, double y, out double scale, out double factor)
        {
            scale = Math.Max(Math.Abs(x), Math.Abs(y));
            double smallerCoordinate = Math.Min(Math.Abs(x), Math.Abs(y));

            if (scale <= 0.0)
            {
                factor = 0.0;
                return;
            }

            double ratio = smallerCoordinate / scale;
            factor = Math.Sqrt(1.0 + ratio * ratio);
        }

        /// <summary>Проверяет равенство с относительным допуском для вещественных вычислений.</summary>
        /// <param name="first">Первое значение или первая переменная, участвующая в операции.</param>
        /// <param name="second">Второе значение или вторая переменная, участвующая в операции.</param>
        private static bool AreApproximatelyEqual(double first, double second)
        {
            double difference = Math.Abs(first - second);
            double scale = Math.Max(Math.Abs(first), Math.Abs(second));
            return difference <= ComparisonTolerance * scale;
        }

        /// <summary>Выводит расстояния для обеих точек.</summary>
        /// <param name="x1">Абсцисса первой точки A.</param>
        /// <param name="y1">Ордината первой точки A.</param>
        /// <param name="distance1">Значение параметра distance1, используемое методом PrintDistances.</param>
        /// <param name="x2">Абсцисса второй точки B.</param>
        /// <param name="y2">Ордината второй точки B.</param>
        /// <param name="distance2">Значение параметра distance2, используемое методом PrintDistances.</param>
        private static void PrintDistances(double x1, double y1, double distance1,
            double x2, double y2, double distance2)
        {
            Console.WriteLine($"Расстояние от точки A({x1}; {y1}) до начала координат: {distance1:G17}");
            Console.WriteLine($"Расстояние от точки B({x2}; {y2}) до начала координат: {distance2:G17}");
        }

        /// <summary>Выводит результат сравнения.</summary>
        /// <param name="comparison">Результат сравнения расстояний: 1, -1 или 0.</param>
        private static void PrintComparison(int comparison)
        {
            switch (comparison)
            {
                case 1:
                    Console.WriteLine("Дальше от начала координат находится точка A.");
                    break;
                case -1:
                    Console.WriteLine("Дальше от начала координат находится точка B.");
                    break;
                default:
                    Console.WriteLine("Точки находятся на одинаковом расстоянии от начала координат (с учётом допуска).");
                    break;
            }
        }
    }
}
