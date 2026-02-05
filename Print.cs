using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sort
{
    internal class Print
    {
        public static void PrintAscending(List<int> n)
        {
            Console.WriteLine("Bubble asceending sorted:");
            foreach (int p in n)
                Console.Write($"{p}  ");
            Console.WriteLine("\n Drücke Enter um von Vorne zu beginnen");
            Console.ReadLine();
            Inputhandler.ChooseRndorMan();
        }

        public static void PrintDescending(List<int> n)
        {
            Console.WriteLine("Bubble descending sorted:");
            for (int i = n.Count - 1; i >= 0; i--)
            {
                Console.Write($"{n[i]}  ");
            }
            Console.WriteLine("\nDrücke Enter um von Vorne zu beginnen");
            Console.ReadLine();
            Inputhandler.ChooseRndorMan();
        }

        public static void PrintZigZag(List<int> n)
        {
            int middleNumber = n.Count / 2;

            for (int i = 0; i < n.Count / 2; i++)
            {
                Console.WriteLine(n[i]);
                Console.WriteLine(n[n.Count - 1 - i]);
            }
            if (n.Count % 2 != 0)
                Console.WriteLine(middleNumber);
            Console.ReadLine();
            Inputhandler.ChooseRndorMan();

        }
    }
}
