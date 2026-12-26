using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using BasicClassConcept;

/*
 If we have two class and both classes have their own main function 
we can choose which main would be the entry point for the program from Properties (Startup Object)
 */

namespace BasicClassConcept
{
    internal class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("Hello World");
            System.Console.WriteLine("Sumit Saini");

            Console.WriteLine("Creating Object of class Program to call Function");
            Program o;            // o is reference of Program type
            o = new Program();    // new Program is the object of Program class
            o.Function();

            //We can achieve the same effect as method overloading using optional or default parameters by allowing a method to accept different numbers of arguments.
            //But it is not a method overloading 
            Console.WriteLine("Using Optional/Default Parameters");
            Console.WriteLine(o.add1());
            o.add1(10);
            o.add1(10, 20);
            o.add1(10, 20, 30);

            // Method Overloading 
            Console.WriteLine("Using Method Overloading");
            o.add(10, 20);
            o.add(10, 20, 30);

            /*
             Local Function --> A Function that is define inside another Function and by default local Functions are Private impilicitly 
                                Method overloading of Local Function is not allowed  
             */

            Console.WriteLine("Starting Local Function calls");

            void Funtion1()
            {
                //int a = 0;--> this will give error as in for loop the first statement is initialization

                Console.WriteLine("Function1");
                int a;                                          //Local Varibale

                void Function2()                                //-->Local Function
                {
                    Console.WriteLine("Function2");

                    int c = 10;
                    Console.WriteLine(c);
                }

                void Function3()                                // This is a Local Function and Only accessible inside Function1 body
                {
                    Console.WriteLine("Function3");

                    int b = 10;

                    void Function4()                            // This is a Local Function and Only accessible inside Function2 body
                    {
                        Console.WriteLine("Function4");
                                                                // Can Only Access the varibles for parent Function(The Function in which it is Define)
                        for (a = 1; a <= b; a++)
                        {
                            Console.WriteLine(a);
                            int c = b;
                            if (a == c)
                            {
                                Console.WriteLine("End of Loop");
                            }
                        }
                    }
                    Console.WriteLine("Calling Function4 From Function3");
                    Function4();
                }

                Console.WriteLine("Calling Function2 From Function1");
                Function2();

                Console.WriteLine("Calling Function3 From Function1");
                Function3();
            }

            Console.WriteLine("Calling Function1 From Main");
            Funtion1();
        }

        void Function()
        {
            Console.WriteLine("Funtion");
            string i = Console.ReadLine();
            Console.WriteLine(i);
        }

        int add(int a, int b, int c)           // Named parameters
        {
            return a + b + c;
        }

        int add(int a, int b)                 // Named parameters
        {
            return a + b;
        }
        int add1(int a=0,int b=0, int c = 0)    // Optional/Default Parameters and start giving default/optioonal parameters from right side
        {
            return a + b + c;
        }
    }
}
