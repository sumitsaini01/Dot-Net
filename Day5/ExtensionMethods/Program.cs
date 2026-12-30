namespace ExtensionMethods
{
    internal class Program
    {
        static void Main1()
        {
            int i = 10;
            
            i = i.Add(10);
            i.Display();
            i.ExtMethodForBaseClass();

            string s = "aa";
            s.Show();
            s.ExtMethodForBaseClass();
        }

        static void Main2()
        {
            int i = 10;
            MyExtClass.Display(i);
            i = MyExtClass.Add(i, 10);


            string s = "aa";
            MyExtClass.Show(s);
        }

        static void Main()
        {
            ClsMaths objMaths = new ClsMaths();
            Console.WriteLine(objMaths.Add(10, 5));
            Console.WriteLine(objMaths.Multiply(10, 5));
            Console.WriteLine(objMaths.Subtract(10, 5));

        }
    }
    //create a static method in a static class
    public static class MyExtClass
    {
        public static int Add(this int i, int j)
        {
            return i + j;
        }
        //1st parameter must be the Type you are writing an extension method for, 
        //preceded by the 'this' keyword
        public static void Display(this int i)
        {
            Console.WriteLine(i);
        }
        public static void Show(this string s)
        {
            Console.WriteLine(s);
        }
        //if you add an ext method for the base class,
        //it is also available for the derived class
        public static void ExtMethodForBaseClass(this object o)
        {
            Console.WriteLine(o);
        }
        //if you add an ext method for the interface
        //it is also available for all classes that implement the interface
        public static int Subtract(this IMathOperations oIM, int a, int b)
        {
            return a - b;
        }
    }

    public interface IMathOperations
    {
        int Add(int a, int b);
        int Multiply(int a, int b);
    }
    public class ClsMaths : IMathOperations
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
        public int Multiply(int a, int b)
        {
            return a * b;
        }
    }
}
