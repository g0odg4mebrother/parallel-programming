using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public static class Task2Executor
{
    public static void Execute()
    {
        Console.WriteLine("\n=== Задание 2: Простые числа от 0 до 1000 ===\n");

        Task task = Task.Run(() => FindAndDisplayPrimes(0, 1000));
        task.Wait();

        Console.WriteLine("\nЗадача по поиску простых чисел завершена!");
    }

    private static void FindAndDisplayPrimes(int start, int end)
    {
        List<int> primes = new List<int>();
        int numbersPerLine = 10;
        int counter = 0;

        for (int i = Math.Max(2, start); i <= end; i++)
        {
            if (PrimeHelper.IsPrime(i))
            {
                primes.Add(i);
                Console.Write($"{i,4}");
                counter++;

                if (counter % numbersPerLine == 0)
                    Console.WriteLine();
            }
        }

        if (counter % numbersPerLine != 0)
            Console.WriteLine();

        Console.WriteLine($"\nВсего найдено простых чисел: {primes.Count}");
    }
}