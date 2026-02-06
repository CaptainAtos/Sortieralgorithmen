namespace Sort
{
    internal class PrintArrays
    {
        public static void Ascending(List<int> n)
        {
            Console.WriteLine("Ascending sorted:");
            foreach (int p in n)
                Console.Write($"{p}  ");
        }

        public static void Descending(List<int> n)
        {
            Console.WriteLine("Descending sorted:");
            for (int i = n.Count - 1; i >= 0; i--)
            {
                Console.Write($"{n[i]}  ");
            }
        }

        public static void ZigZag(List<int> n)
        {
            int middleNumber = n.Count / 2;
            Console.WriteLine("ZigZag sorted;");
            for (int i = 0; i < n.Count / 2; i++)
            {
                Console.WriteLine(n[i]);
                Console.WriteLine(n[n.Count - 1 - i]);
            }
            if (n.Count % 2 != 0)
                Console.WriteLine(middleNumber);
        }
    }
}
