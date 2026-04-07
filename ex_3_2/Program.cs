namespace ex_3_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Дочірній процес.");

            if (args.Length == 0)
            {
                Console.WriteLine("Немає аргументів командного рядка.");
                return;
            }

            string mtxName = args[0];
            bool init = false;

            Mutex newMutex = new Mutex(init, mtxName);

            for (int j = 10; j <= 20; j++)
            {
                newMutex.WaitOne();
                for (int i = 0; i< 10; i++)
                {
                    Console.Write($"{j} ");
                    Thread.Sleep(100);
                }
                Console.WriteLine();
                newMutex.ReleaseMutex();
                Thread.Sleep(10);
            }
        }
    }
}
