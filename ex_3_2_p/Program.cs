using System.Diagnostics;

namespace ex_3_2_p
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Батьківський процес.");

            bool initOwn = false;
            string mtxName = "MyMutex";
            string appName = "ex_3_2.exe";

            Mutex newMutex = new Mutex(initOwn, mtxName);

            Process newProc = new Process();
            newProc.StartInfo.FileName = appName;
            newProc.StartInfo.Arguments = mtxName;
            newProc.Start();

            for (int j = 0; j < 10; j++)
            {
                newMutex.WaitOne();
                for (int i = 0; i <= 10; i++)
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
