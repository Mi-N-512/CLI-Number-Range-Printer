using System.Security.Cryptography.X509Certificates;

namespace FunctionProg2a_Lesson1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int start =-10;
            int end = 10;
            Console.WriteLine("Enter number start");
            string onevalue = Console.ReadLine();
            Console.WriteLine("Enter number end");
            string twovalue = Console.ReadLine();
           // start = onevalue;
           // end = twovalue;
            calc(start, end);
            Console.WriteLine(start);

        }
        public static void calc(int start , int end)
        {
            int tempans;
            for (int x = start; x <= end ; x++)
            {
                tempans = x * x - 2 * x + 1;
                Console.Out.WriteLine(tempans + " ");
            }

        }

    }
}
