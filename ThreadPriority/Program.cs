using System;
using System.Threading;

namespace ThreadPriorityApp
{
    class MyThreadClass
    {
        public static void ThreadProcessShort()
        {
            for (int i = 0; i <= 2; i++)
            {
                Thread t = Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + t.Name + " Process = " + i);
                Thread.Sleep(500);
            }
        }

        public static void ThreadProcessLong()
        {
            for (int i = 0; i <= 5; i++)
            {
                Thread t = Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + t.Name + " Process = " + i);
                Thread.Sleep(1000); 
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-Thread Starts-");
            Console.WriteLine();

            Thread threadA = new Thread(MyThreadClass.ThreadProcessShort);
            Thread threadB = new Thread(MyThreadClass.ThreadProcessLong);
            Thread threadC = new Thread(MyThreadClass.ThreadProcessShort);
            Thread threadD = new Thread(MyThreadClass.ThreadProcessLong);

            threadA.Name = "Thread A";
            threadB.Name = "Thread B";
            threadC.Name = "Thread C";
            threadD.Name = "Thread D";

            threadA.Priority = System.Threading.ThreadPriority.Highest;
            threadB.Priority = System.Threading.ThreadPriority.Normal;
            threadC.Priority = System.Threading.ThreadPriority.AboveNormal;
            threadD.Priority = System.Threading.ThreadPriority.BelowNormal;

            threadA.Start();
            threadB.Start();
            threadC.Start();
            threadD.Start();
            threadA.Join();
            threadB.Join();
            threadC.Join();
            threadD.Join();

            Console.WriteLine();
            Console.WriteLine("-End of Thread-");

            Console.ReadLine();
        }
    }
}
