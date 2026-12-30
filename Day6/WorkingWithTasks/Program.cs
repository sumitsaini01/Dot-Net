namespace WorkingWithTasks111
{
    internal class Program
    {
        static void Main1()
        {
            Console.WriteLine("Hello, World!");
            //Task t = new Task(new Action(Func1));
            Task t = new Task(Func1);
            t.Start();
            t.Wait(); //like Thread.Join();
        }
        static void Func1()
        {
            Thread.Sleep(3000);
            Console.WriteLine("Func1 called");
        }
    }
}

//calling a method with void return type using TaskObject.Start();

namespace WorkingWithTasks
{
    internal class Program
    {
        static void Main1()
        {
            //Task t1 = new Task(new Action(Func1));
            Task t1 = new Task(Func1);
            t1.Start();

            Console.ReadLine();
        }
        static void Func1()
        {
            for (int i = 0; i < 1000; i++)
            {
                Console.WriteLine("First : " + i);
            }
        }
    }
}

//calling a method with void return type using Task.Run and Task.Factory.StartNew

namespace Example2
{
    class Program
    {
        static void Main1()
        {
            Task t1 = Task.Run(Func1);
            Task t2 = Task.Factory.StartNew(Func2);
            Console.ReadLine();
        }
        static void Func1()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("first Func called from {0},{1}", Thread.CurrentThread.ManagedThreadId, i);
            }
        }
        static void Func2()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("second Func called from {0},{1}", Thread.CurrentThread.ManagedThreadId, i);
            }
        }
    }
}

//calling a method with void return type and parameters

namespace Example3
{
    class Program
    {
        static void Main3()
        {
            //Task t1 = new Task(new Action<object>(Func1), "passed value");
            Task t1 = new Task(Func1, "passed value");
            t1.Start();

            //Task.Factory.StartNew(new Action<object>(Func1), "aaaa");
            Task.Factory.StartNew(Func1, "aaaa");

            //Task.Run - cannot be used with parameters. 
            //use anonymous methods instead to access variables declared in calling code

            //Task.Run()
            Console.ReadLine();
        }
        static void Func1(object o)
        {
            Console.WriteLine(o);
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("first Func called from {0},{1}", Thread.CurrentThread.ManagedThreadId, i);
            }
        }
        static void Func2(object o)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("second Func called from {0},{1}", Thread.CurrentThread.ManagedThreadId, i);
            }
        }
    }
}


namespace Example4
{
    class Program
    {
        static void Main()
        {
            //Task<int> t1 = new Task<int>(new Func<object, int>(Func1), "passed value");
            Task<int> t1 = new Task<int>(Func1, "passed value");

            t1.Start();
            Console.WriteLine("other code");

            //if (!t1.IsCompleted)
            //    t1.Wait();

            Console.WriteLine(t1.Result); //waiting call
            Console.WriteLine("after t1.Result");
            Console.ReadLine();
        }
        static int Func1(object o)
        {
            Console.WriteLine(o);
            int i;
            for (i = 0; i < 10000; i++)
            {
                Console.WriteLine("first Func called " + i);
            }
            return i;
        }
       
    }
}
