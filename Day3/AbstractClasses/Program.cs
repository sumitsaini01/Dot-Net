using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClasses
{
    internal class Program
    {
        static void Main()
        {
            //AbsCls1 obj = new AbsCls1(); //not allowed
            Derived1 o1 = new Derived1();
            o1.Display();
        }
    }

    public abstract class AbsCls1
    {
        public void Display()
        {
            Console.WriteLine("abs1 disp");
        }
    }
    public class Derived1 : AbsCls1
    {

    }

    public abstract class AbsCls2
    {
        public abstract void Display1(); //pure virtual function
        public abstract void Display2();
        public abstract void Display3();
    }
    public class Derived2 : AbsCls2
    {
        public override void Display1()
        {
            Console.WriteLine("displ1");
        }

        public override void Display2()
        {
            Console.WriteLine("displ2");
        }

        public override void Display3()
        {
            Console.WriteLine("displ3");
        }
    }

    public abstract class Derived3 : AbsCls2
    {
        public override void Display1()
        {
            Console.WriteLine("displ1");
        }
    }
}
/*
 			Can Inherit	Can Instantiate

Abstract Class		YES		NO
Sealed Class		NO		YES

TO DO IN LAB - create a sealed class 
 */