using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gitt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Как вас зовут");
            String name = Console.ReadLine();
            Console.WriteLine($"Привет{name}");
            Console.WriteLine(name.ToUpper());
            if (name != "")
            {
                Console.WriteLine("Hello World");
            }
        }
    }
}
