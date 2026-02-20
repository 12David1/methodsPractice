using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodsPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your age:");
            int age = Convert.ToInt32(Console.ReadLine());

            int newAge = In10Years(age);   // save returned value

            Console.WriteLine("In 10 years you will be " + newAge + " years old.");

            Console.ReadKey();
        }
        static int In10Years(int age)
        {
            return age + 10;   // return the new age
        }
    }
}
