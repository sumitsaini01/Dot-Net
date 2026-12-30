namespace Lambdas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<int, int> o1 = MakeDouble;
            Console.WriteLine(o1(10));

            Func<int, int> o2 = delegate(int a)
            {
                return a * 2;
            };
            Console.WriteLine(o2(10));


            Func<int, int> o3 =  a => a * 2;
            Console.WriteLine(o3(10));

            Func<int,int,int> o4 = (a,b)=> a + b;
            Console.WriteLine(o4(10,5));

            Func<string> o5 = ()=> DateTime.Now.ToLongTimeString();
            Console.WriteLine(o5());

            Func<int, bool> o6 = a =>
            {
                if (a % 2 == 0)
                    return true;
                else
                    return false;
            };
            Console.WriteLine(o6(10));

            Predicate<int> o7 = a => a % 2 == 0;

        }
        static int MakeDouble(int a)
        {
            return a * 2;
        }
        static int Add(int a, int b)    {            return a + b;        }
        static string GetTime()  {  return DateTime.Now.ToLongTimeString();       }
        static bool IsEven(int a)
        {
            if (a % 2 == 0)
                return true;
            else
                return false;
        }
    }
}
