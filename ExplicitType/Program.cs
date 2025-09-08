using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExplicitType
{

    /*
     * Explicit type casting:
     * when we will go for explicit type casting:
     * Whenever we are assigning one type value into another type variable which is not possible by
     * implicit type casting then we have to go for explicit type castubg,
     * while explicit type casting programmer has to  follow 
     * some special type converison syntax:
     * in c# we have 3 ways.
     * 1)c++ style of type casting.
     * 2)parsing technique.
     * 3)convering technique.
     * 
     * 1)c++ style of type casting technique.
     * syntax:
     * <todatatype><tovaribale>=<todatatype><from varibale>;
     * 
     * parsing:
     * To implement parsing we will use pre defined method called parse
     * 
     * Parse():
     * It is apre defined member of every primitive data type structure.
     * 
     * parse method will accept string value and it will convert 
     * string value into given calling data type and that conveted
     * value it will return
     * 
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            //int i = 100;
            //byte b = (byte)i;
            //Console.WriteLine(b);
            Console.WriteLine("Enter a number");
            int age=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter ur weight");
            float weight = float.Parse(Console.ReadLine());
            Console.WriteLine("your age is " + age);
            Console.WriteLine("your weight is "+weight);

        }
    }
}
