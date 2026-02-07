using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_23_Reverse_a_string_using_stack
{
    internal class Program
    {
        public static void ReverseString(string ToReverse)
        {
            Stack<char> chars = new Stack<char>(ToReverse);

            while(chars.Count > 0)
            {
                Console.Write(chars.Pop());
            }
        }
        static void Main(string[] args)
        {
            string OriginalString = "Hello";
            Console.WriteLine("Original string is : \n" + OriginalString);
            Console.WriteLine("\nReversed is : ");
            ReverseString(OriginalString);

            Console.ReadKey();
        }
    }
}
