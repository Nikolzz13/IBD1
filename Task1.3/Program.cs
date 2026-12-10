using System.Globalization;

namespace Task1_3
{
    internal static class Program
    {
        /// <summary>Точка входа: получает исходные данные, проверяет их и выводит расчёт.</summary>
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Задание 1.3 — вариант 16");
            double voltage = ReadNumber("Введите напряжение U (В): ", allowZero: true);
            double totalCurrent = ReadNumber("Введите общий ток I (А): ", allowZero: false);
            double firstCurrent = ReadNumber("Введите ток первой лампы I1 (А): ", allowZero: true);

            if (!IsValidCurrentDistribution(totalCurrent, firstCurrent))
            {
                Console.WriteLine("Ошибка: ток первой лампы должен быть меньше общего тока.");
                return;
            }

            double secondCurrent = CalculateSecondCurrent(totalCurrent, firstCurrent);
            double secondResistance = CalculateResistance(voltage, secondCurrent);
            PrintResults(secondCurrent, secondResistance);
        }

        /// <summary>Считывает положительное либо неотрицательное конечное число.</summary>
        private static double ReadNumber(string message, bool allowZero)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if ((double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
                     || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    && double.IsFinite(value)
                    && (allowZero ? value >= 0.0 : value > 0.0))
                    return value;

                Console.WriteLine(allowZero
                    ? "Ошибка: введите конечное число не меньше нуля."
                    : "Ошибка: введите конечное число больше нуля.");
            }
        }

        /// <summary>Проверяет физический смысл распределения общего тока по ветвям.</summary>
        private static bool IsValidCurrentDistribution(double totalCurrent, double firstCurrent) =>
            firstCurrent >= 0.0 && firstCurrent < totalCurrent;

        /// <summary>Вычисляет ток второй лампы по первому закону Кирхгофа.</summary>
        private static double CalculateSecondCurrent(double totalCurrent, double firstCurrent) =>
            totalCurrent - firstCurrent;

        /// <summary>Вычисляет сопротивление второй лампы по закону Ома.</summary>
        private static double CalculateResistance(double voltage, double current) => voltage / current;

        /// <summary>Выводит рассчитанные ток и сопротивление второй лампы.</summary>
        private static void PrintResults(double secondCurrent, double secondResistance)
        {
            Console.WriteLine($"Ток второй лампы: I2 = I - I1 = {secondCurrent.ToString("G", CultureInfo.CurrentCulture)} А");
            Console.WriteLine($"Сопротивление второй лампы: R2 = U / I2 = {secondResistance.ToString("G", CultureInfo.CurrentCulture)} Ом");
        }
    }
}
