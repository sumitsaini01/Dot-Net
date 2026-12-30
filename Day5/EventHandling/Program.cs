namespace EventHandling
{
    internal class Program
    {
        static void Main1()
        {
            Class1 objClass1 = new Class1();
            objClass1.InvalidP1 += EventHandler;
            objClass1.P1 = 101;
        }
        static void EventHandler()
        {
            Console.WriteLine("event raised");
        }

        static void Main2()
        {
            Class1 objClass1 = new Class1();
            objClass1.InvalidP1 += ObjClass1_InvalidP1;
            objClass1.InvalidP1 += EventHandler;
            objClass1.P1 = 101;
        }

        private static void ObjClass1_InvalidP1()
        {
            Console.WriteLine("event handled here");
        }
    }

    //step 1 : create a delegate class that matches the signature of the event handler
    public delegate void InvalidP1EventHandler();
    public class Class1
    {
        //step 2 : declare the event of the the delegate type
        //(event is a delegate reference)
        public event InvalidP1EventHandler InvalidP1;
        private int p1;
        public int P1
        {
            get
            {
                return p1;
            }
            set
            {
                if (value <= 100)
                    p1 = value;
                else
                {
                    //step 3 : raise event here
                    if(InvalidP1!= null)
                        InvalidP1();
                }
            }
        }
    }
}


namespace EventHandling2
{
    internal class Program
    {
        

        static void Main()
        {
            Class1 objClass1 = new Class1();
            objClass1.InvalidP1 += ObjClass1_InvalidP1;
            objClass1.P1 = 101;
        }

        private static void ObjClass1_InvalidP1(int InvalidValue)
        {
            Console.WriteLine("invalid" + InvalidValue); 
        }
    }

    //step 1 : create a delegate class that matches the signature of the event handler
    public delegate void InvalidP1EventHandler(int InvalidValue);
    public class Class1
    {
        //step 2 : declare the event of the the delegate type
        //(event is a delegate reference)
        public event InvalidP1EventHandler InvalidP1;
        private int p1;
        public int P1
        {
            get
            {
                return p1;
            }
            set
            {
                if (value <= 100)
                    p1 = value;
                else
                {
                    //step 3 : raise event here
                    if (InvalidP1 != null)
                        InvalidP1(value);
                }
            }
        }
    }
}
