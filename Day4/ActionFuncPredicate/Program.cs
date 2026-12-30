namespace ActionFuncPredicate
{
    internal class Program
    {
        static void Main1()
        {
            Action o1 = Display;
            o1();
            Action<string> o2 = Display;
            o2("Vikram");

            Action<string, int, bool> o3 = Display;
            o3("a", 1, true);

        }
        static void Display()
        {
            Console.WriteLine("display called");
        }

        static void Display(string s)
        {
            Console.WriteLine("display called" + s);
        }

        static void Display(string s,int i, bool b)
        {
            Console.WriteLine("display called" + s);
        }
        static void Main()
        {
            Func<string> o1 = GetTime;
            Console.WriteLine(o1());

            Func<int, int> o2 = MakeDouble;
            Console.WriteLine(o2(10));

            Func<int, int, int> o3 = Add;
            Console.WriteLine(o3(10,3));

            Func<int, bool> o4 = IsEven;
            Console.WriteLine(o4(10));

            Predicate<int> o5 = IsEven;
            Console.WriteLine(o5(10));

        }
        static int Add(int a, int b)
        {
            return a + b;
        }
        static string GetTime()
        {
            return DateTime.Now.ToLongTimeString();
        }
        static int MakeDouble(int a)
        {
            return a * 2;
        }
        static bool IsEven(int a)
        {
            if (a % 2 == 0)
                return true;
            else
                return false;
        }
    }
}
