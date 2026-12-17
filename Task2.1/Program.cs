using System.Globalization;

namespace Task2_1
{
    /// <summary>Допустимые способы обмена значениями.</summary>
    internal enum SwapMethod
    {
        /// <summary>Способ обмена ещё не выбран; значение по умолчанию.</summary>
        None,

        /// <summary>Обмен значений с использованием временной переменной.</summary>
        WithTemporaryVariable,

        /// <summary>Обмен значений без временной переменной с помощью XOR.</summary>
        WithoutTemporaryVariable
    }

    internal static class Program
    {
        /// <summary>Точка входа: выбирает способ, вводит числа и выполняет обмен.</summary>
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Задание 2-1 — вариант 16");

            PrintAvailableMethods();
            SwapMethod method = ReadSwapMethod();

            long first = ReadInteger("Введите первое целое число: ");
            long second = ReadInteger("Введите второе целое число: ");

            PrintValues("До обмена", first, second);
            SwapValues(ref first, ref second, method);
            PrintValues("После обмена", first, second);
        }

        /// <summary>Возвращает все доступные способы обмена, кроме значения по умолчанию.</summary>
        /// <returns>Массив способов обмена, объявленных в перечислении.</returns>
        private static SwapMethod[] GetAvailableMethods() =>
            Enum.GetValues<SwapMethod>()
                .Where(method => method != SwapMethod.None)
                .ToArray();

        /// <summary>Возвращает описание выбранного способа обмена.</summary>
        /// <param name="method">Способ обмена, для которого требуется описание.</param>
        /// <returns>Текстовое описание способа обмена.</returns>
        private static string GetMethodDescription(SwapMethod method) =>
            method switch
            {
                SwapMethod.WithTemporaryVariable => "обмен с помощью третьей переменной",
                SwapMethod.WithoutTemporaryVariable => "обмен без третьей переменной (XOR)",
                _ => throw new ArgumentOutOfRangeException(nameof(method), "Неизвестный способ обмена.")
            };

        /// <summary>Выводит доступные способы обмена, используя значения перечисления.</summary>
        private static void PrintAvailableMethods()
        {
            foreach (SwapMethod method in GetAvailableMethods())
                Console.WriteLine($"{Convert.ToInt32(method)} — {GetMethodDescription(method)}");
        }

        /// <summary>Считывает и проверяет выбранный способ обмена.</summary>
        /// <returns>Выбранный способ обмена, объявленный в перечислении SwapMethod.</returns>
        private static SwapMethod ReadSwapMethod()
        {
            SwapMethod[] availableMethods = GetAvailableMethods();
            string choices = string.Join(
                " или ",
                availableMethods.Select(method => Convert.ToInt32(method)));

            while (true)
            {
                Console.Write($"Выберите способ ({choices}): ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int choice))
                {
                    SwapMethod selectedMethod = (SwapMethod)choice;
                    if (availableMethods.Contains(selectedMethod))
                        return selectedMethod;
                }

                Console.WriteLine("Ошибка: выберите один из предложенных способов.");
            }
        }

        /// <summary>Считывает целое число типа Int64.</summary>
        /// <param name="message">Приглашение, которое выводится перед вводом целого числа.</param>
        /// <returns>Введённое целое число в диапазоне типа <see cref="long"/>.</returns>
        private static long ReadInteger(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (long.TryParse(Console.ReadLine(), NumberStyles.Integer,
                    CultureInfo.CurrentCulture, out long value))
                    return value;

                Console.WriteLine("Ошибка: введите целое число в диапазоне Int64.");
            }
        }

        /// <summary>Меняет местами значения выбранным способом.</summary>
        /// <param name="first">Первая переменная; после вызова содержит исходное значение второй.</param>
        /// <param name="second">Вторая переменная; после вызова содержит исходное значение первой.</param>
        /// <param name="method">Способ обмена, выбранный из перечисления SwapMethod.</param>
        private static void SwapValues(ref long first, ref long second, SwapMethod method)
        {
            switch (method)
            {
                case SwapMethod.WithTemporaryVariable:
                    SwapWithTemporaryVariable(ref first, ref second);
                    break;
                case SwapMethod.WithoutTemporaryVariable:
                    SwapWithXor(ref first, ref second);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(method), "Способ обмена не выбран.");
            }
        }

        /// <summary>Обменивает значения с использованием временной переменной.</summary>
        /// <param name="first">Первая переменная, значение которой нужно поменять местами со второй.</param>
        /// <param name="second">Вторая переменная, значение которой нужно поменять местами с первой.</param>
        private static void SwapWithTemporaryVariable(ref long first, ref long second)
        {
            long temporary = first;
            first = second;
            second = temporary;
        }

        /// <summary>Обменивает значения с помощью побитового XOR.</summary>
        /// <param name="first">Первая переменная, значение которой нужно поменять местами со второй.</param>
        /// <param name="second">Вторая переменная, значение которой нужно поменять местами с первой.</param>
        private static void SwapWithXor(ref long first, ref long second)
        {
            if (first == second)
                return;

            first ^= second;
            second ^= first;
            first ^= second;
        }

        /// <summary>Выводит текущие значения переменных.</summary>
        /// <param name="caption">Подпись состояния, например «До обмена» или «После обмена».</param>
        /// <param name="first">Текущее значение первой переменной.</param>
        /// <param name="second">Текущее значение второй переменной.</param>
        private static void PrintValues(string caption, long first, long second) =>
            Console.WriteLine($"{caption}: a = {first}, b = {second}");
    }
}
