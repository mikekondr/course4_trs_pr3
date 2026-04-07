namespace ex_3_1
{
    internal class Program
    {
        static object lockOn = new object();

        static void Run()
        {
            Console.WriteLine("Новий потік запущено.");
            lock (lockOn)
            {
                Console.Write("Підрахунок: ");
                for (int i = 0; i < 10; i++)
                {
                    Console.Write(i + " ");
                    Thread.Sleep(200);
                }
                Console.WriteLine();
            }
        }
        
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Thread newThrd = new Thread(Run);
            Thread newThrd1 = new Thread(Run);

            newThrd.Start();
            newThrd1.Start();

            newThrd.Join();
            newThrd1.Join();
        }
    }
}
