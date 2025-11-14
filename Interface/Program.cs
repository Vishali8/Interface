using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    interface ITestInterface
    {
        void Add(int a, int b);
        void Sub(int a, int b);
    }
    public class implementationClass : ITestInterface
    {
        public void Add(int a, int b)
        {
            Console.WriteLine($"Addition of a and b is {a+b}");
        }
        void ITestInterface.Sub(int a, int b)
        {
            Console.WriteLine($"Subtraction of a and b is {a - b}");

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            implementationClass obj = new implementationClass();
            //Using obj we can call the Add method directly because
            //It is implemented using public access specifier
            obj.Add(1, 2);
            //We need to typecast obj1 to ITestInterface1 to call the Sub
            //method because Sub method is implemented using Interface name
            ((ITestInterface)obj).Sub(2, 1);
            //We can call the method directly using the interface reference
            //Typecasting is not required in this case
            ITestInterface obj2 = new implementationClass();
            obj2.Add(3, 4);
            obj2.Sub(5, 2);

            Console.ReadKey();
        }
    }
}
