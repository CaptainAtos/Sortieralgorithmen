using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sort
{
    class Sortingmachines
    {
        public static void BubbleSort(List<int> n)
        {
            int temp;

            for (int j = 0; j < n.Count; j++)
            {
                for (int i = 0; i < n.Count - 1; i++)
                {
                    if (n[i] > n[i + 1])
                    {
                        //foreach (int p in n)
                        //{
                        //    Console.Write($"{p}  ");
                        //}
                        //Console.WriteLine("\n");
                        //Console.WriteLine($"Operation:{_round += 1}");
                        temp = n[i + 1];
                        n[i + 1] = n[i];
                        n[i] = temp;
                    }
                }
            }
            Console.WriteLine("Bubble sorted:");
            foreach (int p in n)
                Console.Write($"{p}  ");
            Console.WriteLine("\n");
            Inputhandler.ChoosePrint(n);

        }


        static void BubbleSortDescending(List<int> n)
        {
            int temp;
            int _round = 0;
            Console.WriteLine("Bubblesort descenting:");

            for (int j = 0; j < n.Count; j++)
            {
                for (int i = 0; i < n.Count - 1; i++)
                {
                    if (n[i] < n[i + 1])
                    {
                        //foreach (int p in n)
                        //{
                        //    Console.Write($"{p}  ");
                        //}
                        //Console.WriteLine("\n");
                        //Console.WriteLine($"Operation:{_round += 1}");
                        temp = n[i];
                        n[i] = n[i + 1];
                        n[i + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Bubble sorted:");
            foreach (int p in n)
                Console.Write($"{p}  ");
            Console.WriteLine("\n");
        }

        public static void StalinSort(List<int> n)
        {
            List<int> sorted = new List<int>();
            int currentHighest = int.MinValue;
            Console.WriteLine("StalinSort ascending : ");

            for (int i = 0; i < n.Count; i++)
            {
                if (currentHighest < n[i])
                {
                    sorted.Add(n[i]);
                    currentHighest = n[i];

                    //foreach (var p in sorted)
                    //{
                    //    Console.Write($"{p}  ");
                    //}
                    //Console.WriteLine("\n");
                    //Console.WriteLine($"Operation:{_round += 1}");
                }
            }
            n = sorted.ToList();
           
            Inputhandler.ChoosePrint(n);
        }

        //static void StalinSortDescendig(List<int> n)
        //{
        //    List<int> sorted = new List<int>();
        //    int currentHighest = int.MaxValue;
        //    int _round = 0;
        //    Console.WriteLine("StalinSort descending : ");
        //
        //    for (int i = 0; i < n.Count; i++)
        //    {
        //        if (currentHighest > n[i])
        //        {
        //            sorted.Add(n[i]);
        //            currentHighest = n[i];
        //
        //            //foreach (var p in sorted)
        //            //{
        //            //    Console.Write($"{p}  ");
        //            //}
        //            //Console.WriteLine("\n");
        //            //Console.WriteLine($"Operation:{_round += 1}");
        //        }
        //    }
        //    n = sorted.ToList();
        //
        //    Console.WriteLine("StalinSort sorted:");
        //
        //    foreach (int p in n)
        //        Console.Write($"{p}  ");
        //    Console.WriteLine("\n");
        //}

        public static void CorrectionSort(List<int> n)
        {
            int temp;
            Console.WriteLine("CorrectionSort sorting:");

            for (int i = 0; i < n.Count;)
            {
                if (i < n.Count - 1 && i >= 0 && n[i] > n[i + 1])
                {
                    temp = n[i];
                    n[i] = n[i + 1];
                    n[i + 1] = temp;
                    i--;
                    //foreach (int p in n)
                    //{
                    //    Console.Write($"{p}  ");
                    //}
                    //Console.WriteLine("\n");
                    //Console.WriteLine($"Operation:{_round += 1}");

                }
                else { i++; }

            }
            foreach (int p in n)
            {
                Console.Write($"{p}  ");
            }
            Console.WriteLine("\n");
            Inputhandler.ChoosePrint(n);
        }
    }
}
