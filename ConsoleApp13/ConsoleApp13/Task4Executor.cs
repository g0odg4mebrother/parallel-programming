using System;
using System.Linq;
using System.Threading.Tasks;

public static class Task4Executor
{
    public static void Execute()
    {
        Console.WriteLine("\n=== Задание 4: Анализ массива ===\n");

        int[] numbers = ArrayHelper.GenerateRandomArray(15, 1, 100);

        Console.WriteLine("Исходный массив:");
        ArrayHelper.PrintArray(numbers);
        Console.WriteLine();

        Task<double>[] tasks = new Task<double>[4];

        tasks[0] = Task.Run(() => (double)numbers.Min());
        tasks[1] = Task.Run(() => (double)numbers.Max());
        tasks[2] = Task.Run(() => numbers.Average());
        tasks[3] = Task.Run(() => (double)numbers.Sum());

        Task.WaitAll(tasks);

        Console.WriteLine("Результаты анализа массива:");
        Console.WriteLine($"Минимум: {tasks[0].Result}");
        Console.WriteLine($"Максимум: {tasks[1].Result}");
        Console.WriteLine($"Среднее арифметическое: {tasks[2].Result:F2}");
        Console.WriteLine($"Сумма всех элементов: {tasks[3].Result}");
    }
}