using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace LR1
{
    class LR1
    {
        static double HeavyFragment()
        {
            double x = 12345.6789;
            for (int i = 0; i < 10000; i++)
                for (int j = 0; j < 10000; j++)
                {
                    x = Math.Sqrt(x);
                    x = x + 0.000000001;
                    x = Math.Pow(x, 2);
                }
            return x;
        }

        static void FragmentWithLabel(object obj)
        {
            if (!(obj is char label)) label = '?';
            double result = HeavyFragment();
            Console.WriteLine($"{label}: {result}");
        }

        static void RunSequential(int blocks)
        {
            Console.WriteLine($"--- Последовательно: {blocks} блок(ов) ---");
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < blocks; i++)
            {
                char label = (char)('A' + i);
                double r = HeavyFragment();
                Console.WriteLine($"{label}: {r}");
            }
            sw.Stop();
            Console.WriteLine($"Time: {sw.Elapsed}");
        }

        static void RunThreadsLambda(int blocks)
        {
            Console.WriteLine($"--- Многопоточно (lambda), {blocks} поток(ов) ---");
            Thread[] threads = new Thread[blocks];
            CountdownEvent cde = new CountdownEvent(blocks);
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < blocks; i++)
            {
                char label = (char)('A' + i);
                threads[i] = new Thread(() =>
                {
                    double r = HeavyFragment();
                    Console.WriteLine($"{label}: {r}");
                    cde.Signal();
                });
                threads[i].Start();
            }

            cde.Wait();
            sw.Stop();
            Console.WriteLine($"Time: {sw.Elapsed}");
        }

        static void RunThreadsStaticMethod(int blocks)
        {
            Console.WriteLine($"--- Многопоточно (static method), {blocks} поток(ов) ---");
            Thread[] threads = new Thread[blocks];
            CountdownEvent cde = new CountdownEvent(blocks);
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < blocks; i++)
            {
                char label = (char)('A' + i);
                // Передаём label как параметр через объект
                threads[i] = new Thread(new ParameterizedThreadStart(obj =>
                {
                    FragmentWithLabel(obj);
                    cde.Signal();
                }));
                threads[i].Start(label);
            }

            cde.Wait();
            sw.Stop();
            Console.WriteLine($"Time: {sw.Elapsed}");
        }

        static void RunThreadPool(int blocks)
        {
            Console.WriteLine($"--- Многопоточно (ThreadPool), {blocks} задач(и) ---");
            CountdownEvent cde = new CountdownEvent(blocks);
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < blocks; i++)
            {
                char label = (char)('A' + i);
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    double r = HeavyFragment();
                    Console.WriteLine($"{label}: {r}");
                    cde.Signal();
                });
            }

            cde.Wait();
            sw.Stop();
            Console.WriteLine($"Time: {sw.Elapsed}");
        }

        static void RunWithPriorities(int blocks)
        {
            Console.WriteLine($"--- Тест приоритетов потоков, {blocks} поток(ов) ---");
            Thread[] threads = new Thread[blocks];
            CountdownEvent cde = new CountdownEvent(blocks);

            // Набор приоритетов (циклически)
            ThreadPriority[] priorities = (ThreadPriority[])Enum.GetValues(typeof(ThreadPriority));
            for (int i = 0; i < blocks; i++)
            {
                char label = (char)('A' + i);
                ThreadPriority p = priorities[i % priorities.Length];
                threads[i] = new Thread(() =>
                {
                    double r = HeavyFragment();
                    Console.WriteLine($"{label} (prio={p}): {r}");
                    cde.Signal();
                });
                threads[i].Priority = p;
                threads[i].Start();
                Console.WriteLine($"Поток {label} запущен с приоритетом: {threads[i].Priority}");
            }

            cde.Wait();
            Console.WriteLine("Все потоки завершены (приоритетный тест).");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("LR1. Процессор: AMD Ryzen 5 5600H (предполагаем 6 физических ядер / 12 логических)");
            int processorCount = Environment.ProcessorCount;
            Console.WriteLine($"Environment.ProcessorCount = {processorCount}");

            // Повторяем измерения для блоков 1..N+1 (N = физ. ядер = 6) — возьмём до 7 блоков
            int N = 6;
            int maxBlocks = N + 1;

            // 1) Последовательно: записать времена для 1..maxBlocks
            for (int blocks = 1; blocks <= maxBlocks; blocks++)
                RunSequential(blocks);

            // 2) Многопоточно: lambda
            for (int blocks = 1; blocks <= maxBlocks; blocks++)
                RunThreadsLambda(blocks);

            // 3) Многопоточно: static method
            for (int blocks = 1; blocks <= maxBlocks; blocks++)
                RunThreadsStaticMethod(blocks);

            // 4) ThreadPool
            for (int blocks = 1; blocks <= maxBlocks; blocks++)
                RunThreadPool(blocks);

            // 5) Приоритеты — примеры для M < N, M == N, M > N
            Console.WriteLine("\n--- Приоритеты: М=5 (<N), М=6 (=N), М=10 (>N) ---");
            RunWithPriorities(5);
            RunWithPriorities(6);
            RunWithPriorities(10);
            
        }
    }


}
