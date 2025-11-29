using System;
using System.Linq;
using System.Threading.Tasks;

public static class Task5Executor
{
    public static void Execute()
    {
        Console.WriteLine("\n=== Задание 5: Обработка массива с Continuation Tasks ===\n");

        int[] numbers = { 5, 2, 8, 2, 9, 1, 5, 3, 7, 2, 8, 4, 6, 1, 9, 10, 3, 7 };

        Console.WriteLine("Исходный массив:");
        ArrayHelper.PrintArray(numbers);
        Console.WriteLine();

        Task<int[]> processTask = Task.Run(() => ArrayHelper.RemoveDuplicates(numbers))
            .ContinueWith(previousTask =>
            {
                Console.WriteLine("Удаление дубликатов завершено");
                return previousTask.Result;
            })
            .ContinueWith(previousTask => ArrayHelper.SortArray(previousTask.Result))
            .ContinueWith(previousTask =>
            {
                int[] sortedArray = previousTask.Result;
                Console.WriteLine("Сортировка массива завершена");
                Console.WriteLine("\nОтсортированный массив после удаления дубликатов:");
                ArrayHelper.PrintArray(sortedArray);
                return sortedArray;
            });

        processTask.Wait();
        int[] finalArray = processTask.Result;

        Console.Write("\nВведите число для бинарного поиска: ");
        try
        {
            int searchValue = int.Parse(Console.ReadLine());

            Task<int> searchTask = Task.Run(() => ArrayHelper.BinarySearch(finalArray, searchValue));
            searchTask.Wait();

            int position = searchTask.Result;
            if (position >= 0)
            {
                Console.WriteLine($"Число {searchValue} найдено на позиции {position} (индекс начинается с 0)");
            }
            else
            {
                Console.WriteLine($"Число {searchValue} не найдено в массиве");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: введите корректное число!");
        }
    }
}