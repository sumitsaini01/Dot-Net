namespace ThreadingExamples1
{
    internal class Program
    {
        static void Main1()
        {

            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(Func2);

            t1.Start();
            t2.Start();

            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("Main code : " + i);
            }
           
        }
        static void Main2()
        {
            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(new ThreadStart(Func2));
            t1.IsBackground = true;
            t2.IsBackground = true;
            t1.Start();
            t2.Start();
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Main : " + i);
            }
        }
        //background threads - Main thread does not wait for
        //it to finish executing and terminates the program
        //when the Main thread is over

        //foreground threads - Main thread WAITS for it to
        //finish executing and DOES NOT terminate the program
        //when the Main thread is over

        static void Main3()
        {
            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(new ThreadStart(Func2));
            t1.Start();
            t2.Start();
            for (int i = 0; i < 1; i++)
            {
                Console.WriteLine("Main : " + i);
            }
            t1.Join(); //waiting call - waits for t1 to complete
            Console.WriteLine("THIS LINE SHOULD RUN AFTER FUNC1 IS OVER");
        }
        static void Main4()
        {
            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(new ThreadStart(Func2));
            t1.Priority = ThreadPriority.Highest;
            t2.Priority = ThreadPriority.Lowest;

            t1.Start();
            t2.Start();
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("Main : " + i);
            }
        }
        static void Main5()
        {
            Thread t1 = new Thread(new ThreadStart(Func1));
            Thread t2 = new Thread(new ThreadStart(Func2));
           
            //if (t1.ThreadState == ThreadState.Unstarted )
            //    t1.Start();
            //t1.Abort();
            //t1.Suspend();
            //t1.Resume();

            //t2.Start();
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(3000);
                Console.WriteLine("Main : " + i);
            }
        }
        static void Main7()
        {
            AutoResetEvent wh = new AutoResetEvent(false);
            Thread t1 = new Thread(delegate ()
            {
                for (int i = 0; i < 200; i++)
                {
                    Console.WriteLine("f1:" + i);
                    if (i % 50 == 0)
                    {
                        //instead of Suspend, use this
                        Console.WriteLine("waiting");
                        wh.WaitOne();
                    }
                }
            });

            t1.Start();
            Thread.Sleep(5000);
            //Console.ReadLine();
            Console.WriteLine("resuming 1....");
            wh.Set();

            Thread.Sleep(5000);
            //Console.ReadLine();
            Console.WriteLine("resuming 2....");
            wh.Set();

            Thread.Sleep(5000);
            //Console.ReadLine();
            Console.WriteLine("resuming 3....");
            wh.Set();

            Thread.Sleep(5000);
            //Console.ReadLine();
            Console.WriteLine("resuming 4....");
            wh.Set();
        }
        static void Func1()
        {
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("First : " + i);
            }
        }
        static void Func2()
        {
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("Second : " + i);
            }
        }
    }
}
namespace ThreadingExamples2
{
    internal class Program
    {
        static void Main2()
        {

            Thread t1 = new Thread(new ParameterizedThreadStart(Func1));
            Thread t2 = new Thread(Func2);
            int[] arr = { 1, 2, 3 };
            //t1.Start(10);
            t1.Start(arr);
            t2.Start("aaa");

        }
        //to pass multiple values
        //create class/struct. pass object of that
        //create a collection/array/. pass that
        //dont pass. use anon method/lambda

        static void Func1(object obj)
        {
            int[] arr = (int[])obj;
                Console.WriteLine("First : " + arr[0]);
           
        }
        static void Func2(object obj)
        {
                 Console.WriteLine("Second : " + obj);
        }
    }
}

namespace ThreadPoolExample
{
    internal class Program
    {
        static void Main1()
        {
            
            ThreadPool.QueueUserWorkItem(new WaitCallback(Func1), "passed value");
            //ThreadPool.QueueUserWorkItem(Func1, "passed value");
            Console.WriteLine("main code");
            Console.ReadLine();
        }
        static void Main()
        {
            int workerthreads, iothreads;

            ThreadPool.GetAvailableThreads(out workerthreads, out iothreads);
            //ThreadPool.GetMaxThreads(out workerthreads, out iothreads);
            //ThreadPool.GetMinThreads(out workerthreads, out iothreads);
            //ThreadPool.SetMinThreads
            //ThreadPool.SetMaxThreads
            Console.WriteLine(workerthreads);
            Console.WriteLine(iothreads);

            Console.ReadLine();
        }
        static void Func1(object o)
        {
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("First : " + i + o);
            }
        }
    }
}

