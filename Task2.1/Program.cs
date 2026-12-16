using System.Globalization;

namespace Task2_1
{
    /// <summary>Допустимые способы обмена значениями.</summary>
    internal enum SwapMethod
    {
        /// <summary>Способ обмена ещё не выбран; значение по умолчанию.</summary>
        None = 0,

        /// <summary>Обмен значений с использованием временной переменной.</summary>
        WithTemporaryVariable = 1,

        /// <summary>Обмен значений без временной переменной с помощью XOR.</summary>
        WithoutTemporaryVariable = 2
    }

    internal static class Program
    {
        private const int TemporaryMethodChoice = (int)SwapMethod.WithTemporaryVariable;
        private const int XorMethodChoice = (int)SwapMethod.WithoutTemporaryVariable;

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

        /// <summary>Выводит доступные способы обмена.</summary>
        private static void PrintAvailableMethods()
        {
            Console.WriteLine($"{TemporaryMethodChoice} — обмен с помощью третьей переменной");
            Console.WriteLine($"{XorMethodChoice} — обмен без третьей переменной (XOR)");
        }

        /// <summary>Считывает и проверяет выбранный способ обмена.</summary>
        private static SwapMethod ReadSwapMethod()
        {
            while (true)
            {
                Console.Write("Выберите способ (1 или 2): ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int choice)
                    && Enum.IsDefined(typeof(SwapMethod), choice)
                    && (SwapMethod)choice != SwapMethod.None)
                    return (SwapMethod)choice;

                Console.WriteLine("Ошибка: выберите один из предложенных способов.");
            }
        }

        /// <summary>Считывает целое число типа Int64.</summary>
        /// <param name="message">Текст приглашения, который выводится перед вводом значения.</param>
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
        /// <param name="first">Первое значение или первая переменная, участвующая в операции.</param>
        /// <param name="second">Второе значение или вторая переменная, участвующая в операции.</param>
        /// <param name="method">Выбранный способ обмена значениями.</param>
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
        /// <param name="first">Первое значение или первая переменная, участвующая в операции.</param>
        /// <param name="second">Второе значение или вторая переменная, участвующая в операции.</param>
        private static void SwapWithTemporaryVariable(ref long first, ref long second)
        {
            long temporary = first;
            first = second;
            second = temporary;
        }

        /// <summary>Обменивает значения с помощью побитового XOR.</summary>
        /// <param name="first">Первое значение или первая переменная, участвующая в операции.</param>
        /// <param name="second">Второе значение или вторая переменная, участвующая в операции.</param>
        private static void SwapWithXor(ref long first, ref long second)
        {
            if (first == second)
                return;

            first ^= second;
            second ^= first;
            first ^= second;
        }

        /// <summary>Выводит текущие значения переменных.</summary>
        /// <param name="caption">Подпись, описывающая выводимые значения.</param>
        /// <param name="first">Первое значение или первая переменная, участвующая в операции.</param>
        /// <param name="second">Второе значение или вторая переменная, участвующая в операции.</param>
        private static void PrintValues(string caption, long first, long second) =>
            Console.WriteLine($"{caption}: a = {first}, b = {second}");
    }
}
