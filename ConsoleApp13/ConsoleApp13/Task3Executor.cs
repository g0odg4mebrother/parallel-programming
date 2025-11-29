using System;
using System.Threading.Tasks;

public static class Task3Executor
{
    public static void Execute()
    {
        Console.WriteLine("\n=== Задание 3: Простые числа с передачей границ ===\n");

        try
        {
            Console.Write("Введите начальную границу: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("Введите конечную границу: ");
            int end = int.Parse(Console.ReadLine());

            if (start > end)
            {
                Console.WriteLine("Ошибка: начальная граница не может быть больше конечной!");
                return;
            }

            Task<int> task = Task.Run(() => FindPrimesCount(start, end));
            int primeCount = task.Result;

            Console.WriteLine($"\nКоличество простых чисел в диапазоне [{start}, {end}]: {primeCount}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: введите корректные числовые значения!");
        }
    }

    private static int FindPrimesCount(int start, int end)
    {
        int count = 0;

        for (int i = Math.Max(2, start); i <= end; i++)
        {
            if (PrimeHelper.IsPrime(i))
            {
                count++;
                Console.WriteLine($"Найдено простое число: {i}");
            }
        }

        return count;
    }
}