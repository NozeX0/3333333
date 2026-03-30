using System;
using System.Threading;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static object lockObject = new object();

    static void Main()
    {
        Console.WriteLine("=== Заданя на потоки ===\n");

        bool run = true;
        while (run)
        {
            Console.WriteLine("\nВыбери задание:");
            Console.WriteLine("1 - Задание 1");
            Console.WriteLine("2 - Задание 2");
            Console.WriteLine("3 - Задание 3");
            Console.WriteLine("4 - Задание 4");
            Console.WriteLine("5 - Задание 5");
            Console.WriteLine("0 - Выход");
            Console.Write("Выбор: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        Task1();
                        break;
                    case 2:
                        Task2();
                        break;
                    case 3:
                        Task3();
                        break;
                    case 4:
                        Task4();
                        break;
                    case 5:
                        Task5();
                        break;
                    case 0:
                        run = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        Console.WriteLine("Пока");
    }

    static void Task1()
    {
        Console.WriteLine("\n--- Задание 1 ---\n");

        Thread thread = new Thread(() =>
        {
            for (int i = 0; i <= 50; i++)
            {
                lock (lockObject)
                {
                    Console.Write(i + " ");
                }
                Thread.Sleep(50);
            }
        });

        thread.Start();
        thread.Join();

        Console.WriteLine("\nГотово\n");
    }

    static void Task2()
    {
        Console.WriteLine("\n--- Задание 2 ---\n");

        Console.Write("Начало: ");
        if (!int.TryParse(Console.ReadLine(), out int start))
        {
            Console.WriteLine("Ошибка");
            return;
        }

        Console.Write("Конец: ");
        if (!int.TryParse(Console.ReadLine(), out int end))
        {
            Console.WriteLine("Ошибка");
            return;
        }

        if (start > end)
        {
            int temp = start;
            start = end;
            end = temp;
        }

        Thread thread = new Thread(() =>
        {
            for (int i = start; i <= end; i++)
            {
                lock (lockObject)
                {
                    Console.Write(i + " ");
                }
                Thread.Sleep(30);
            }
        });

        thread.Start();
        thread.Join();

        Console.WriteLine("\nГотово\n");
    }

    static void Task3()
    {
        Console.WriteLine("\n--- Задание 3 ---\n");

        Console.Write("Начало: ");
        if (!int.TryParse(Console.ReadLine(), out int start))
        {
            Console.WriteLine("Ошибка");
            return;
        }

        Console.Write("Конец: ");
        if (!int.TryParse(Console.ReadLine(), out int end))
        {
            Console.WriteLine("Ошибка");
            return;
        }

        Console.Write("Сколько потоков: ");
        if (!int.TryParse(Console.ReadLine(), out int threadCount) || threadCount <= 0)
        {
            Console.WriteLine("Ошибка");
            return;
        }

        if (start > end)
        {
            int temp = start;
            start = end;
            end = temp;
        }

        List<Thread> threads = new List<Thread>();
        int rangePerThread = (end - start + 1) / threadCount;

        for (int t = 0; t < threadCount; t++)
        {
            int threadStart = start + t * rangePerThread;
            int threadEnd = (t == threadCount - 1) ? end : threadStart + rangePerThread - 1;
            int num = t + 1;

            Thread thread = new Thread(() =>
            {
                lock (lockObject)
                {
                    Console.WriteLine($"Поток {num} ({threadStart}-{threadEnd}):");
                }

                List<int> result = new List<int>();
                for (int i = threadStart; i <= threadEnd; i++)
                {
                    result.Add(i);
                    Thread.Sleep(20);
                }

                lock (lockObject)
                {
                    foreach (int num2 in result)
                    {
                        Console.Write(num2 + " ");
                    }
                    Console.WriteLine();
                }
            });

            threads.Add(thread);
            thread.Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        Console.WriteLine("Готово\n");
    }

    static void Task4()
    {
        Console.WriteLine("\n--- Задание 4 ---\n");

        int[] numbers = new int[10000];
        Random random = new Random();

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 1001);
        }

        int max = int.MinValue;
        int min = int.MaxValue;
        double average = 0;

        Thread maxThread = new Thread(() =>
        {
            max = numbers.Max();
            lock (lockObject)
            {
                Console.WriteLine($"Макс: {max}");
            }
        });

        Thread minThread = new Thread(() =>
        {
            min = numbers.Min();
            lock (lockObject)
            {
                Console.WriteLine($"Мин: {min}");
            }
        });

        Thread avgThread = new Thread(() =>
        {
            average = numbers.Average();
            lock (lockObject)
            {
                Console.WriteLine($"Среднее: {average:F2}");
            }
        });

        maxThread.Start();
        minThread.Start();
        avgThread.Start();

        maxThread.Join();
        minThread.Join();
        avgThread.Join();

        Console.WriteLine($"\nРезультаты:");
        Console.WriteLine($"Макс: {max}");
        Console.WriteLine($"Мин: {min}");
        Console.WriteLine($"Среднее: {average:F2}");
        Console.WriteLine("Готово\n");
    }

    static void Task5()
    {
        Console.WriteLine("\n--- Задание 5 ---\n");

        int[] numbers = new int[10000];
        Random random = new Random();

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 1001);
        }

        int max = int.MinValue;
        int min = int.MaxValue;
        double average = 0;

        Thread maxThread = new Thread(() =>
        {
            max = numbers.Max();
            lock (lockObject)
            {
                Console.WriteLine($"Макс: {max}");
            }
        });

        Thread minThread = new Thread(() =>
        {
            min = numbers.Min();
            lock (lockObject)
            {
                Console.WriteLine($"Мин: {min}");
            }
        });

        Thread avgThread = new Thread(() =>
        {
            average = numbers.Average();
            lock (lockObject)
            {
                Console.WriteLine($"Среднее: {average:F2}");
            }
        });

        Thread fileThread = new Thread(() =>
        {
            Thread.Sleep(500);

            try
            {
                using (StreamWriter writer = new StreamWriter("results.txt"))
                {
                    writer.WriteLine("Результаты");
                    writer.WriteLine($"Время: {DateTime.Now}");
                    writer.WriteLine($"Макс: {max}");
                    writer.WriteLine($"Мин: {min}");
                    writer.WriteLine($"Среднее: {average:F2}");
                    writer.WriteLine("\nЧисла:");

                    for (int i = 0; i < numbers.Length; i++)
                    {
                        writer.Write(numbers[i]);
                        if ((i + 1) % 20 == 0)
                            writer.WriteLine();
                        else
                            writer.Write(" ");
                    }
                }

                lock (lockObject)
                {
                    Console.WriteLine("Сохранено в файл");
                }
            }
            catch (Exception ex)
            {
                lock (lockObject)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        });

        maxThread.Start();
        minThread.Start();
        avgThread.Start();
        fileThread.Start();

        maxThread.Join();
        minThread.Join();
        avgThread.Join();
        fileThread.Join();

        Console.WriteLine($"\nРезультаты:");
        Console.WriteLine($"Макс: {max}");
        Console.WriteLine($"Мин: {min}");
        Console.WriteLine($"Среднее: {average:F2}");
        Console.WriteLine("Готово\n");
    }
}