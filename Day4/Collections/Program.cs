using System.Collections;

namespace Collections
{
    internal class Program
    {
        static void Main1()
        {
            ArrayList objArrayList = new ArrayList();
            objArrayList.Add(10); //obj = 10
            objArrayList.Add("aaa");
            objArrayList.Add(true);
            objArrayList.Add(1.234);
            objArrayList.Insert(0,"inserted");

            ArrayList objArrayList2 = new ArrayList() { "a", "b" };
            objArrayList.AddRange(objArrayList2);
            objArrayList.InsertRange(0,objArrayList2);

            //objArrayList.RemoveAt(1);
            //objArrayList.Remove(10);
            //objArrayList.RemoveRange(0, 3); //start, count

            foreach (object item in objArrayList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine(objArrayList.Count);

            object[] arr = new object[objArrayList.Count];
            objArrayList.CopyTo(arr);

            object[] arr2 =  objArrayList.ToArray();

            //objArrayList2 = objArrayList.GetRange(0,3)
            objArrayList[0] = "changed value";
            //objArrayList.this[0] = "changed value";  //indexer
            Console.WriteLine(objArrayList[0]);
            //Console.WriteLine(objArrayList.this[0]);

        }

        static void Main2()
        {
            ArrayList objArrayList = new ArrayList();

            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");



            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

            objArrayList.Add("a");
            Console.WriteLine($"Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");


            objArrayList.TrimToSize();
            Console.WriteLine($"after trim - Count={objArrayList.Count}, Capacity={objArrayList.Capacity}");

        }

        static void Main3()
        {
            //Hashtable objDictionary = new Hashtable();
            SortedList objDictionary = new SortedList();
            objDictionary.Add(30, "c");
            objDictionary.Add(10, "a");
            objDictionary.Add(20, "b");
            //objDictionary.Add(20, "b"); //error

            //objDictionary.this[30] = "d"; //add
            objDictionary[30] = "d"; //add
            objDictionary[10] = "changed"; //update

            //objDictionary.Remove[key]
            //objDictionary.RemoveAt[index]

            

            foreach (DictionaryEntry item in objDictionary)
            {
                Console.Write(item.Key+ ":");
                Console.WriteLine(item.Value);

            }
            IList keys = objDictionary.GetKeyList();
            keys = objDictionary.GetValueList();

        }
        static void Main4()
        {
            Stack s = new Stack();
            s.Push(1);
            Console.WriteLine(s.Peek());
            Console.WriteLine(s.Pop());

            Queue q = new Queue();
            q.Enqueue(1);
            Console.WriteLine(q.Peek());
            Console.WriteLine(q.Dequeue());

        }

        static void Main5()
        {
            List<int> list1 = new List<int>();
            list1.Add(10);
            foreach (int item in list1)
            {

            }

            List<Employee> lstEmps = new List<Employee>();
            lstEmps.Add(new Employee { EmpNo = 1, Name = "aa" });


            foreach (Employee item in lstEmps)
            {
                Console.WriteLine(item.Name);
            }
        }
        static void Main6()
        {
            SortedList<int, string> list1 = new SortedList<int, string>();
            list1.Add(1, "a");
            list1.Add(2, "b");
            list1.Add(3, "c");
            foreach (KeyValuePair<int,string> item in list1)
            {
                Console.WriteLine(item.Key);
                Console.WriteLine(item.Value);
            }

            SortedList<int,Employee> list2 = new SortedList<int,Employee>();
            list2.Add(1, new Employee { EmpNo = 1, Name = "a" });
            list2.Add(2, new Employee { EmpNo = 2, Name = "b" });
            list2.Add(3, new Employee { EmpNo = 3, Name = "c" });

            foreach (KeyValuePair<int,Employee> item in list2)
            {
                Console.WriteLine(item.Key);
                Console.WriteLine(item.Value.Name);
            }

        }

        static void Main()
        {
            Stack<int> s = new Stack<int>();
            Queue<int> q = new Queue<int>();    

        }
    }

    public class Employee
    {
        public int EmpNo { get; set; }
        public string? Name { get; set; }
    }
}
