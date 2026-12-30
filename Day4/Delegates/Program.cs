namespace Delegates
{

    //step1 : create a delegate class that matches the signature of the func to be called
    public delegate void Del1();
    //Object
    //Delegate
    //MulticastDelegate
    //Del1
    public delegate int DelAdd(int a, int b);
    internal class Program
    {
        static void Main1()
        {
            //step2 : create a delegate reference and a delegate object.
            //Pass the func name as a parameter to the object
            Del1 objDel = new Del1(Display);

            //step3 :  call the func via the delegate reference
            objDel();

        }
        static void Main2()
        {
            
            Del1 objDel = new Del1(Display);
            objDel();

            objDel = new Del1(Show);
            objDel();

        }
        static void Main3()
        {
            Del1 objDel = Display;
            objDel();

            Console.WriteLine();
            objDel += Show;
            objDel();

            Console.WriteLine();
            objDel += Display;
            objDel();

            Console.WriteLine();
            objDel -= Display;
            objDel();

            Console.WriteLine();
            objDel -= Show;
            objDel();

            Console.WriteLine();
            objDel -= Display;
            objDel();

        }
        static void Display()
        {
            Console.WriteLine("display called");
        }
        static void Show()
        {
            Console.WriteLine("Show called");
        }

        static void Main4()
        {
            DelAdd objAdd = Add;
            objAdd += Subtract;

            Console.WriteLine(objAdd(10, 5));

            //int ans = Add(10, 5);
            //ans = Subtract(10, 5);
            //Console.WriteLine(ans);
        }

        static void Main6()
        {


            //DelAdd objAdd = X.Add;
            //Console.WriteLine(objAdd(10, 5));

            //X o = new X();
            //objAdd = o.Subtract;
            //Console.WriteLine(objAdd(10, 5));



        }
        static int Add(int a, int b)
        {
            return a + b;
        }
        static int Subtract(int a, int b)
        {
            return a - b;
        }

        static void Main()
        {
            Console.WriteLine(CallArithmeticFunction(Add,6,3));
            Console.WriteLine(CallArithmeticFunction(Subtract,5,1));
        }

        //pass a func(to be called) name as a parameter
        static int CallArithmeticFunction(DelAdd objMath,int a,int b) //objMath = Subtract
        {
            return objMath(a, b);
        }
    }

    public class X
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }
        public  int Subtract(int a, int b)
        {
            return a - b;
        }
    }

}
