using System;
using System.Threading.Tasks;

public static class Task1Executor
{
    public static void Execute()
    {
        Console.WriteLine("\n=== Задание 1: Текущее время и дата ===\n");

        Console.WriteLine("Способ 1: Task.Start()");
        Task task1 = new Task(DisplayCurrentDateTime);
        task1.Start();
        task1.Wait();

        Console.WriteLine("Способ 2: Task.Factory.StartNew()");
        Task task2 = Task.Factory.StartNew(DisplayCurrentDateTime);
        task2.Wait();

        Console.WriteLine("Способ 3: Task.Run()");
        Task task3 = Task.Run(DisplayCurrentDateTime);
        task3.Wait();

        Console.WriteLine("Все три задачи завершены!");
    }

    private static void DisplayCurrentDateTime()
    {
        Console.WriteLine($"Текущее время: {DateTime.Now:HH:mm:ss}");
        Console.WriteLine($"Текущая дата: {DateTime.Now:dd.MM.yyyy}");
        Console.WriteLine($"ID потока: {Environment.CurrentManagedThreadId}");
        Console.WriteLine("---");
    }
}