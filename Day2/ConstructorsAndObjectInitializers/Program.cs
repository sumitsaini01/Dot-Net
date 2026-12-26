using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorsAndObjectInitializers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            class1 a = new class1();       // default constructor given by the comipler with default values
            class2 b = new class2(15, "Sumit", true, 56.2);
            class3 c = new class3(10, "Vishal", true, 75.6);
            class4 d = new class4();      // Because we pass default parameters, one constructor can work as different constructors
            class4 e = new class4(11);
            class4 f = new class4(13, "Swapnil");
            class4 g = new class4(12, "om", true);
            class4 h = new class4(15, "Rahil", true, 86.9);


            //================================================================================================================================
            //Object Initializer
            //instead calling individual setter function for every variable, we use object initializer
            class1 i = new class1() { I = 15, J = 65, K = 94 };   //Here, { } is object initializer      SYNTAX 1
            class1 j = new class1 { I = 65, J = 85, K = 69 };     // SYNTAX 2

            a = null;
            b = null;
            c = null;
            d = null;
            e = null;
            f = null;
            g = null;
            h = null;
            i = null;
            j = null;

            //GC.Collect();   // This will call garbage collector 
            //But we shouldn't call garbage collector because it slow down the processor 
        }
    }
    /*
     Constructors
     If we don't define a constructor, the compiler gives us a default constructor with defualt values
     we need constructor to initilize the object variables 
     If we create/ define alteast one constructor then compiler will not give us the default constructor
     */

    public class class1{
        private int i;
        public int I
        {
            set { i = value; }
            get { return i; }
        }

        private int j;
        public int J {
            set { j = value; } 
            get { return j; }
        }

        private int k;
        public int K
        {
            set { k = value; }
            get { return k; }
        }

        ~class1()
        {
            Console.WriteLine("Destructor called for class 1");
            Console.WriteLine("We will not write anything in destructor because we don't know when will garbage collector runs");
        }

    }

    public class class2 {

        public class2(int a, string b, bool c, double d)    // Parameterized Constructor but with wrong practice 
        {
            Roll = a;           // we can use property to assign values like this
            Name = b;
            IsStudent = c;
            marks = d;
        }
        private int roll;
        public int Roll
        {
            set
            {
                if (value < 100)
                {
                    roll = value;
                }
            }
            get
            {
                return roll;
            }
        }

        private string name;
        public string Name
        {
            set
            { 
                name = value;
            }
            get
            {
                return name;
            }
        }
        private bool isStudent;
        public bool IsStudent
        {
            set
            {
                 
                if (value == true)
                {
                    isStudent = value;
                }
            }
            get
            {
                return isStudent;
            }
        }
        private double marks;
        public double I
        {
            set
            {
                if (value < 100)
                {
                    marks = value;
                }
            }
            get
            {
                return marks;
            }
        }

        ~class2()
        {
            Console.WriteLine("Destructor called for class 2");
            Console.WriteLine("We will not write anything in destructor because we don't know when will garbage collector runs");
        }

    }

    public class class3
    {

        public class3(int roll, string name, bool isStudent, double marks)    // Parameterized Constructor with best practice  
        {
            this.Roll = roll;
            this.Name = name;
            this.IsStudent = isStudent;
            this.Marks= marks;
        }

        private int roll;
        public int Roll
        {
            set
            {
                if (value < 100)
                {
                    roll = value;
                }
            }
            get
            {
                return roll;
            }
        }

        private string name;
        public string Name
        {
            set
            {
                name = value;
            }
            get
            {
                return name;
            }
        }
        private bool isStudent;
        public bool IsStudent
        {
            set
            {

                if (value == true)
                {
                    isStudent = value;
                }
            }
            get
            {
                return isStudent;
            }
        }
        private double marks;
        public double Marks
        {
            set
            {
                if (value < 100)
                {
                    marks = value;
                }
            }
            get
            {
                return marks;
            }
        }
        ~class3()
        {
            Console.WriteLine("Destructor called for class 3");
            Console.WriteLine("We will not write anything in destructor because we don't know when will garbage collector runs");
        }
    }

    public class class4
    {

        public class4(int roll = 15, string name = "Sumit", bool isStudent = true, double marks = 88.5)    // we should always pass validate values in optional/ default parameters 
        {
            this.Roll = roll;
            this.Name = name;
            this.IsStudent = isStudent;
            this.Marks = marks;
        }

        private int roll;
        public int Roll
        {
            set
            {
                if (value < 100)
                {
                    roll = value;
                }
            }
            get
            {
                return roll;
            }
        }

        private string name;
        public string Name
        {
            set
            {
                name = value;
            }
            get
            {
                return name;
            }
        }
        private bool isStudent;
        public bool IsStudent
        {
            set
            {

                if (value == true)
                {
                    isStudent = value;
                }
            }
            get
            {
                return isStudent;
            }
        }
        private double marks;
        public double Marks
        {
            set
            {
                if (value < 100)
                {
                    marks = value;
                }
            }
            get
            {
                return marks;
            }
        }
        ~class4()
        {
            Console.WriteLine("Destructor called for class 4");
            Console.WriteLine("We will not write anything in destructor because we don't know when will garbage collector runs");
            Console.Read();
        }

    }
}
