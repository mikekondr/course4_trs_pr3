namespace ex_3_5
{
    internal class Program
    {
        static int[] arr = new int[10];
        static Semaphore newSem = new Semaphore(0, 1);

        static void Run()
        {
            for (int i = 0; i < 10; i++)
            {
                arr[i] = i + 1;
                Thread.Sleep(70);
            }
        }

        static void RunSem()
        {
            for (int i = 0; i < 10; i++)
            {
                arr[i] = i + 1;
                newSem.Release();
                Thread.Sleep(500);
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("\t---=== БЕЗ використання Семафора ===---\n");

            Console.Write("Початковий стан масиву: ");
            for (int i = 0; i < 10; i++)
                Console.Write(arr[i] + " ");
            Console.WriteLine();
            
            Thread newThrd = new Thread(Run);
            newThrd.Start();
            Console.Write("Модифікований масив: ");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(arr[i] + " ");
                Thread.Sleep(70);
            }
            Console.WriteLine();
            newThrd.Join();

            Console.WriteLine("\t---=== ІЗ використанням Семафора ===---\n");
            arr = new int[10];

            Console.Write("Початковий стан масиву: ");
            for (int i = 0; i < 10; i++)
                Console.Write(arr[i] + " ");
            Console.WriteLine();
            newThrd = new Thread(RunSem);
            newThrd.Start();
            Console.Write("Модифікований масив: ");
            for (int i = 0; i < 10; i++)
            {
                newSem.WaitOne();
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            newThrd.Join();
        }
    }
}
