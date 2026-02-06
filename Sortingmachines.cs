using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sort
{
    class SortingMachines
    {
        public static event Action<List<int>>? RoundFinished;
        public static List<int> BubbleSort(List<int> n)
        {
            int temp;

            for (int j = 0; j < n.Count; j++)
            {
                for (int i = 0; i < n.Count - 1; i++)
                {
                    if (n[i] > n[i + 1])
                    {
                        temp = n[i + 1];
                        n[i + 1] = n[i];
                        n[i] = temp;
                        RoundFinished?.Invoke(n);
                    }
                }
            }
            return n;
        }


        //static List<int> BubbleSortDescending(List<int> n) // Optionale Descending Sorting (Übungszweck)
        //{
        //    int temp;
        //
        //    for (int j = 0; j < n.Count; j++)
        //    {
        //        for (int i = 0; i < n.Count - 1; i++)
        //        {
        //            if (n[i] < n[i + 1])
        //            {   
        //                temp = n[i];
        //                n[i] = n[i + 1];
        //                n[i + 1] = temp;
        //                RoundFinished?.Invoke(n);
        //            }
        //        }
        //    }
        //    return n;
        //}

        public static List<int> StalinSort(List<int> n)
        {
            List<int> sorted = new List<int>();
            int currentHighest = int.MinValue;

            for (int i = 0; i < n.Count; i++)
            {
                if (currentHighest < n[i])
                {
                    sorted.Add(n[i]);
                    currentHighest = n[i];
                    RoundFinished?.Invoke(sorted);
                }
            }
            n = sorted.ToList();
            return n;
        }

        //static void StalinSortDescendig(List<int> n) // Optionale Descending Sorting (Übungszweck)
        //{
        //    List<int> sorted = new List<int>();
        //    int currentHighest = int.MaxValue;
        
        //    for (int i = 0; i < n.Count; i++)
        //    {
        //        if (currentHighest > n[i])
        //        {
        //            sorted.Add(n[i]);
        //            currentHighest = n[i];
        //            //foreach (var p in sorted)
        //            //{
        //            //    Console.Write($"{p}  ");
        //            //}
        //            //Console.WriteLine("\n");
        //            //Console.WriteLine($"Operation:{_round += 1}");
        //        }
        //    }
        //    n = sorted.ToList();
        //    GameManager.ChoosePrint(n);
        //}

        public static List<int> CorrectionSort(List<int> n)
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
                    RoundFinished?.Invoke(n);

                }
                else { i++; }

            }

            return n;
        }
    }
}
