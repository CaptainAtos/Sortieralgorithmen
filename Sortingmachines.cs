using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sort
{
    class SortingMachines
    {
        public static event Action<List<int>>? RoundFinished;  // Event: wird nach jedem Sortierschritt ausgelöst.
        public static List<int> BubbleSort(List<int> numbers) // Sortiert die Liste mit BubbleSort also tauscht direkte Nachbarn wenn Bedingung erfüllt ist und geht ein Index weiter
        {
            int temp;

            for (int j = 0; j < numbers.Count; j++)
            {
                for (int i = 0; i < numbers.Count - 1; i++)
                {
                    if (numbers[i] > numbers[i + 1])
                    {
                        temp = numbers[i + 1];
                        numbers[i + 1] = numbers[i];
                        numbers[i] = temp;
                        RoundFinished?.Invoke(numbers);
                    }
                }
            }
            return numbers;
        }


        public static List<int> StalinSort(List<int> numbers)  // StalinSort: behält nur Zahlen, die größer als die vorherige sind.
        {
            List<int> sorted = new List<int>();
            int currentHighest = int.MinValue;

            for (int i = 0; i < numbers.Count; i++)
            {
                if (currentHighest < numbers[i])
                {
                    sorted.Add(numbers[i]);
                    currentHighest = numbers[i];
                    RoundFinished?.Invoke(sorted);
                }
            }
            numbers = sorted.ToList();
            return numbers;
        }

        public static List<int> CorrectionSort(List<int> numbers) // Sortiert durch Rückspringen nach jedem Tausch
        {
            int temp;
            Console.WriteLine("CorrectionSort sorting:");

            for (int i = 0; i < numbers.Count;)
            {
                if (i < numbers.Count - 1 && i >= 0 && numbers[i] > numbers[i + 1])
                {
                    temp = numbers[i];
                    numbers[i] = numbers[i + 1];
                    numbers[i + 1] = temp;
                    i--;
                    RoundFinished?.Invoke(numbers);

                }
                else { i++; }

            }

            return numbers;
        }
    }
}
