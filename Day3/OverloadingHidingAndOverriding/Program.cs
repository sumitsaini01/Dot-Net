using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OverloadingHidingAndOverriding
{
    internal class Program
    {
        static void Main1()
        {
            DerivedClass obj = new DerivedClass();
            obj.Display1();
            obj.Display1("a");

            obj.Display2();
            obj.Display3();
        }

        static void Main()
        {
            BaseClass o;

            o = new BaseClass();
            o.Display2(); //depends on how the reference is declared -- early binding/compile time binding
            o.Display3();//depends on what object the reference is pointing to -- late binding/run time binding

            Console.WriteLine();
            o = new DerivedClass();
            o.Display2(); //depends on how the reference is declared -- early binding/compile time binding
            o.Display3();//depends on what object the reference is pointing to -- late binding/run time binding

            Console.WriteLine();
            o = new SubDerivedClass();
            o.Display2(); //depends on how the reference is declared -- early binding/compile time binding
            o.Display3();//depends on what object the reference is pointing to -- late binding/run time binding

            Console.WriteLine();
            o = new SubSubDerivedClass();
            o.Display2(); //depends on how the reference is declared -- early binding/compile time binding
            o.Display3();//depends on what object the reference is pointing to -- late binding/run time binding

        }
    }

    public class BaseClass
    {
        public void Display1()
        {
            Console.WriteLine("base Display 1");
        }
        public void Display2()
        {
            Console.WriteLine("base Display 2");
        }
        public virtual void Display3()
        {
            Console.WriteLine("base Display 3");
        }
    }
    public class DerivedClass : BaseClass
    {

        //overloading
        public void Display1(string s)
        {
            Console.WriteLine("derived Display 1" + s);
        }

        //hiding
        //public void Display2()
        public new void Display2()
        {
            Console.WriteLine("derived Display 2");
        }

        //overriding
        public override void Display3()
        {
            Console.WriteLine("derived Display 3");

        }

    }

    public class SubDerivedClass : DerivedClass
    {
        //overriding
        public sealed override void Display3()
        {
            Console.WriteLine("sub derived Display 3");

        }

    }

    public class SubSubDerivedClass : SubDerivedClass
    {
        //overriding
        public new void Display3()
        {
            Console.WriteLine("sub sub derived Display 3");

        }

    }
}
