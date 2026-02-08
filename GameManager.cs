namespace Sort
{
    class GameManager
    {
        private List<int>? m_myList;

        private int m_rounds = 0;
        public void Run() // Führt den kompletten Ablauf des Programms aus.
        {
            ChooseRandomOrManualNumbers();
            ChoosePrintOperationsDuringSort();
            ChooseSortingMethod();
            ChoosePrintingMethod();
            Reset();
        }

        private void Reset() // Setzt List und Rundenzähler zurück.
        {
            m_myList = null;
            m_rounds = 0;
        }

        private void PrintOperations(List<int> numbers) // Gibt jeden Sortierschritt + Rundennummer aus.
        {
            Console.WriteLine($"Operation:{++m_rounds}");
            foreach (int p in numbers)
            {
                Console.Write($"{p}  ");
            }
            Console.WriteLine("\n");
        }

        private void ChoosePrintOperationsDuringSort() // Legt fest, ob Sortierschritte währenddessen ausgegeben werden.
        {
            while (true)
            {
                Console.WriteLine("Choose 1 to print every operation during ascend sorting, 2 for continue without printing operations.");
                string Input = Console.ReadLine()!;
                bool sucess = int.TryParse(Input, out int number);

                switch (number)
                {
                    case 1:
                        SortingMachines.RoundFinished += PrintOperations;
                        return;
                    case 2:
                        SortingMachines.RoundFinished -= PrintOperations;
                        return;
                }
            }
        }

        private void ChooseRandomOrManualNumbers() // Auswahl: Zufallszahlen generieren oder eigene eingeben.
        {
            while (true)
            {
                Console.WriteLine("Choose 1 to generate random numbers, choose 2 if you want to add personal numbers");
                string Input = Console.ReadLine()!;
                bool sucess = int.TryParse(Input, out int number);

                switch (number)
                {
                    case 1:
                        FillRandomNumbers();
                        return;
                    case 2:
                        InputNumbers();
                        return;
                }
            }
        }

        private void FillRandomNumbers() // Erstellt eine Liste mit 10 zufälligen Zahlen.
        {
            List<int> n = new List<int>();
            Random rnd = new Random();
            Console.WriteLine("Generating list with 10 random numbers");
            for (int i = 0; i < 10; i++)
            {
                int rndNumbers = rnd.Next(100);
                n.Add(rndNumbers);
            }
            foreach (int p in n)
                Console.Write($"{p}  ");
            Console.WriteLine("\n");

            m_myList = n;
        }
        private void InputNumbers() // Liest Zahlen ein, bis der Nutzer "E" eingibt.
        {
            List<int> n = new List<int>();
            int _numbers;
            bool isValid;
            bool endInput = false;
            string _input;
            int _value = 1;

            do
            {
                Console.WriteLine("Enter now your numbers, if you are done, type E to go on");
                _input = Console.ReadLine()!;
                isValid = int.TryParse(_input, out _numbers);

                if (_input == "E" && !isValid && n.Count > 0)
                {
                    endInput = true;
                    break;
                }

                if (!isValid)
                {
                    Console.WriteLine("Please use NUMBERS :3");
                    _input = Console.ReadLine()!;
                }

                n.Add(_numbers);
                Console.WriteLine($"Number no.{_value++} added: {_numbers}");

            } while (!endInput);

            m_myList = n;
        }
        private void ChooseSortingMethod() // Auswahl des Sortieralgorithmus.
        {
            while (true)
            {
                int number = 0;
                Console.WriteLine("Choose 1 for BubbleSort \n Choose 2 for StalinSort \n Choose 3 for CorrectionSort. Or anything else for no sort");
                string Input = Console.ReadLine()!;
                bool sucess = int.TryParse(Input, out number);

                m_myList = number switch
                {
                    1 => SortingMachines.BubbleSort(m_myList!),
                    2 => SortingMachines.StalinSort(m_myList!),
                    3 => SortingMachines.CorrectionSort(m_myList!),
                    _ => m_myList
                };

                return;
            }
        }
        private void ChoosePrintingMethod() // Auswahl, wie die Liste ausgegeben werden soll.
        {
            while (true)
            {
                int number = 0;
                Console.WriteLine(" Choose 1 for Ascending sorting \n Choose 2 for Descending sorting \n Choose 3 for ZigZag sorting");
                string Input = Console.ReadLine()!;
                bool success = int.TryParse(Input, out number);

                switch (number)
                {
                    case 1:
                        PrintArrays.Ascending(m_myList!);
                        return;
                    case 2:
                        PrintArrays.Descending(m_myList!);
                        return;
                    case 3:
                        PrintArrays.ZigZag(m_myList!);
                        return;
                }
            }
        }
    }
}
