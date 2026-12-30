namespace ArrayofObjects
{
    internal class Program
    {
        static void Main()
        {
            //int[] arri = new int[5];

            Employee[] arr = new Employee[5];
            //arr[0] = new Employee { Name = "a" };
            //arr[1] = new Employee { Name = "a" };
            //arr[2] = new Employee { Name = "a" };
            //arr[3] = new Employee { Name = "a" };
            //arr[4] = new Employee { Name = "a" };
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = new Employee();
            }
            foreach (Employee e in arr)
            {
                //e.Name = "a";

            }
        }
    }

    public class Employee
    {
        public int EmpNo { get; set; }
        public string? Name { get; set; }

    }
}
