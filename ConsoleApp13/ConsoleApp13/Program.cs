using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== ПРАКТИЧЕСКОЕ ЗАДАНИЕ ПО TASK ===\n");

        while (true)
        {
            Console.WriteLine("Выберите задание:");
            Console.WriteLine("1 - Текущее время и дата (3 способа запуска)");
            Console.WriteLine("2 - Простые числа от 0 до 1000");
            Console.WriteLine("3 - Простые числа с передачей границ");
            Console.WriteLine("4 - Анализ массива (минимум, максимум, среднее, сумма)");
            Console.WriteLine("5 - Обработка массива с Continuation Tasks");
            Console.WriteLine("0 - Выход");

            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Task1Executor.Execute();
                    break;
                case "2":
                    Task2Executor.Execute();
                    break;
                case "3":
                    Task3Executor.Execute();
                    break;
                case "4":
                    Task4Executor.Execute();
                    break;
                case "5":
                    Task5Executor.Execute();
                    break;
                case "0":
                    Console.WriteLine("Выход из программы...");
                    return;
                default:
                    Console.WriteLine("Неверный выбор! Попробуйте снова.");
                    break;
            }

            Console.WriteLine("\n" + new string('=', 50) + "\n");
        }
    }
}