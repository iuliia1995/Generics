using System;

namespace ConsoleApp1
{
    class Program
    {
        public static class ArrayUtils
        {
            public static T[] SwapHalves<T>(T[] array)
            {
                if (array == null || array.Length == 0)
                    return array;

                int mid = array.Length / 2;

                T[] result = new T[array.Length];

                Array.Copy(array, mid, result, 0, array.Length - mid);

                Array.Copy(array, 0, result, array.Length - mid, mid);

                return result;
            }

            public static void PrintWithComma<T>(T[] array)
            {
                if (array == null || array.Length == 0)
                {
                    Console.WriteLine("Массив пустой");
                    return;
                }

                Console.WriteLine(string.Join(", ", array));
            }

            public static void PrintWithIndex<T>(T[] array)
            {
                if (array == null || array.Length == 0)
                {
                    Console.WriteLine("Массив пустой");
                    return;
                }

                for (int i = 0; i < array.Length; i++)
                {
                    Console.Write($"[{i}]:{array[i]}");
                    if (i < array.Length - 1)
                        Console.Write(", ");
                }
                Console.WriteLine();
            }
        }

        static void Main()
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            string[] words = { "яблоко", "банан", "вишня", "дыня", "ежевика" };

            Console.WriteLine("работа с числами");
            int[] swappedNumbers = ArrayUtils.SwapHalves(numbers);

            Console.WriteLine("1.1 через запятую");
            ArrayUtils.PrintWithComma(swappedNumbers);

            Console.WriteLine("1.2 с индексами");
            ArrayUtils.PrintWithIndex(swappedNumbers);

            Console.WriteLine("\nработа со строками");
            string[] swappedWords = ArrayUtils.SwapHalves(words);

            Console.WriteLine("1.1 через запятую");
            ArrayUtils.PrintWithComma(swappedWords);

            Console.WriteLine("1.2 с индексами:");
            ArrayUtils.PrintWithIndex(swappedWords);
        }
    }
}