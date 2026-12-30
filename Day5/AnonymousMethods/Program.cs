namespace AnonymousMethods
{
    internal class Program
    {
        static void Main()
        {
            //Action o1 = Display;
            //o1();
            int i = 0;
            Action o1 = delegate ()
            {
                Console.WriteLine(++i); //can access local variables
                Console.WriteLine("method called");
            };
            o1();
            Console.WriteLine(i);
            Action<string> o2 = delegate (string s)
            {
                Console.WriteLine(s);
            };
            o2("hello");
            Func<int, int, int> o3 = delegate (int a, int b)
            {
                return a + b;
            };
            Console.WriteLine(o3(10,5));
        }
        //static void Display()
        //{
        //    Console.WriteLine("method called");
        //}
        static void Display(string s)
        {
            Console.WriteLine("display called" + s);
        }
        static int Add(int a, int b)
        {
            return a + b;
        }
    }
}
