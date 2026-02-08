namespace Sort
{
    internal class PrintArrays  
    {
        public static void Ascending(List<int> numbers)  // Gibt die Liste in aufsteigender Reihenfolge aus.
        {
            Console.WriteLine("Ascending sorted:");
            foreach (int p in numbers)
                Console.Write($"{p}  ");
        }

        public static void Descending(List<int> numbers)  // Gibt die Liste rückwärts (absteigend) aus.
        {
            Console.WriteLine("Descending sorted:");
            for (int i = numbers.Count - 1; i >= 0; i--)
            {
                Console.Write($"{numbers[i]}  ");
            }
        }

        public static void ZigZag(List<int> numbers)  // Gibt abwechselnd von vorne und hinten aus (Zickzack).
        {
            int middleIndex = numbers.Count / 2;
            Console.WriteLine("ZigZag sorted:");

            for (int i = 0; i < numbers.Count / 2; i++)
            {
                Console.Write($"{numbers[i]}  ");
                Console.Write($"{numbers[numbers.Count - 1 - i]}  ");
            }

            if (numbers.Count % 2 != 0)
                Console.Write($"{numbers[middleIndex]}  ");
        }
    }
}
