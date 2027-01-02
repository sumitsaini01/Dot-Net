using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//using System.Diagnostics.Metrics;

namespace Interfaces1
{
    internal class Program
    {
        static void Main1()
        {
            Class1 obj = new Class1();
            obj.Display();
            //method 1
            obj.Insert();
            obj.Update();
            obj.Delete();

            //method 2
            IDbFunctions oIDb;  //explicit reference
            oIDb = obj;
            oIDb.Insert();
            oIDb.Update();
            oIDb.Delete();

            //method 3
            ((IDbFunctions)obj).Insert(); //implicit reference
            ((IDbFunctions)obj).Delete(); //implicit reference
            ((IDbFunctions)obj).Update(); //implicit reference

            //method 4
            (obj as IDbFunctions).Insert();

        }
    }

    public interface IDbFunctions
    {
        void Insert();
        void Update();
        void Delete();
    }
    public class Class1 : IDbFunctions
    {
        public void Display()
        {
            Console.WriteLine("Display");
        }
        public void Delete()
        {
            Console.WriteLine("Idb.Delete from Class1");
        }

        public void Insert()
        {
            Console.WriteLine("Idb.Insert from Class1");
        }

        public void Update()
        {
            Console.WriteLine("Idb.Update from Class1");
        }
    }

}
namespace Interfaces2
{
    internal class Program
    {
        static void Main2()
        {
            Class1 obj = new Class1();
            obj.Display();
            //method 1
            obj.Insert();
            obj.Update();
            obj.Open();
            obj.Close();

            IFileFunctions oIFile;
            oIFile = obj;
            oIFile.Open();
            oIFile.Close();
            oIFile.Delete();

            ((IFileFunctions)obj).Open();

            //method 2
            IDbFunctions oIDb;  //explicit reference
            oIDb = obj;
            oIDb.Insert();
            oIDb.Update();
            oIDb.Delete();

            //method 3
            ((IDbFunctions)obj).Insert(); //implicit reference
            ((IDbFunctions)obj).Delete(); //implicit reference
            ((IDbFunctions)obj).Update(); //implicit reference

            //method 4
            (obj as IDbFunctions).Insert();

        }
    }

    public interface IDbFunctions
    {
        void Insert();
        void Update();
        void Delete();
    }

    public interface IFileFunctions
    {
        void Open();
        void Close();
        void Delete();
    }
    public class Class1 : IDbFunctions, IFileFunctions
    {
        public void Display()
        {
            Console.WriteLine("Display");
        }
        void IDbFunctions.Delete()
        {
            Console.WriteLine("Idb.Delete from Class1");
        }

        public void Insert()
        {
            Console.WriteLine("Idb.Insert from Class1");
        }

        public void Update()
        {
            Console.WriteLine("Idb.Update from Class1");
        }

        public void Open()
        {
            Console.WriteLine("IFile.Open from Class1");
        }

        public void Close()
        {
            Console.WriteLine("IFile.Close from Class1");
        }

        void IFileFunctions.Delete()
        {
            Console.WriteLine("IFile.Delete from Class1");
        }

        //public void Open()
        //{
        //    Console.WriteLine("IFile.Open from Class1");
        //}

        //public void Close()
        //{
        //    Console.WriteLine("IFile.Close from Class1");
        //}
    }

}

namespace Interfaces3
{
    internal class Program
    {
        static void Main()
        {
            Class1 obj = new Class1();

            Class2 obj2 = new Class2();

            IDbFunctions oIDb;
            oIDb = obj;
            oIDb.Insert();

            oIDb = obj2;
            oIDb.Insert();


        }
    }

    public interface IDbFunctions
    {
        void Insert();
        void Update();
        void Delete();
    }

    public interface IFileFunctions
    {
        void Open();
        void Close();
        void Delete();
    }
    public class Class1 : IDbFunctions
    {
        public void Display()
        {
            Console.WriteLine("Display");
        }
        public void Delete()
        {
            Console.WriteLine("Idb.Delete from Class1");
        }

        public void Insert()
        {
            Console.WriteLine("Idb.Insert from Class1");
        }
        public void Update()
        {
            Console.WriteLine("Idb.Update from Class1");
        }

    }

    public class Class2 : IDbFunctions
    {
        public void Show()
        {
            Console.WriteLine("Show");
        }
        public void Delete()
        {
            Console.WriteLine("Idb.Delete from Class2");
        }

        public void Insert()
        {
            Console.WriteLine("Idb.Insert from Class2");
        }
        public void Update()
        {
            Console.WriteLine("Idb.Update from Class2");
        }

    }

}