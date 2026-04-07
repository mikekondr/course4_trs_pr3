namespace ex_3_4
{
    internal class Program
    {
        static ManualResetEvent newEvnt = new ManualResetEvent(false);

        static void Run()
        {
            Console.WriteLine("Новий потік з використанням подій з ручним скиданням.");
            for (int i = 0; i <= 10; i++)
            {
                Console.Write($"{i} ");
                if (i == 4)
                {
                    newEvnt.Set();
                    Thread.Sleep(100);
                    newEvnt.WaitOne();
                    Console.WriteLine();
                }
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Головний потік.");

            Thread newThrd = new Thread(Run);
            newThrd.Start();

            newEvnt.WaitOne();
            newEvnt.Reset();

            Console.WriteLine("\nПоловина роботи виконана.");
            Console.WriteLine("Натисніть будь-яку клавішу для продовження...");
            Console.ReadKey();

            newEvnt.Set();
            newThrd.Join();
        }
    }
}
