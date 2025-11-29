using System;
using System.Linq;

public static class ArrayHelper
{
    public static int[] GenerateRandomArray(int size, int min, int max)
    {
        Random random = new Random();
        int[] array = new int[size];

        for (int i = 0; i < size; i++)
        {
            array[i] = random.Next(min, max + 1);
        }

        return array;
    }

    public static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(", ", array));
        Console.WriteLine($"Размер массива: {array.Length} элементов");
    }

    public static int[] RemoveDuplicates(int[] array)
    {
        Console.WriteLine("Начало удаления дубликатов...");
        int[] uniqueArray = array.Distinct().ToArray();
        Console.WriteLine("Массив после удаления дубликатов:");
        PrintArray(uniqueArray);
        Console.WriteLine($"Удалено {array.Length - uniqueArray.Length} дубликатов");
        return uniqueArray;
    }

    public static int[] SortArray(int[] array)
    {
        Console.WriteLine("Начало сортировки массива...");
        int[] sortedArray = array.OrderBy(x => x).ToArray();
        return sortedArray;
    }

    public static int BinarySearch(int[] array, int value)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (array[mid] == value)
                return mid;
            else if (array[mid] < value)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }
}