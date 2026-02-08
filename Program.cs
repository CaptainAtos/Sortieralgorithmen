namespace Sort
{
    internal class Program
    {
        static void Main() // Einstiegspunkt des Programms: startet den GameLoop und ermöglicht einen Neustart per Enter.
        {
            GameManager manager = new GameManager();
            while (true)
            {
                Console.Clear();
                manager.Run();

                if (!RepeatGame())
                    return;
            }
        }

        private static bool RepeatGame()
        {
            Console.WriteLine("\n Drücke Enter um von Vorne zu beginnen");
            var pressedKey = Console.ReadKey(true);

            return pressedKey.Key == ConsoleKey.Enter;
        }
    }
}

//TestingOVonBubble();  // Test ob der die BestCase Laufzeit wirklich O(n) ist. 

//private static void TestingOVonBubble()
//{
//    int iterations = 0;
//
//    for (int i = 0; i < 10; i++)   // 10 * 10  = 100    ... 10 ~ Count .. bzw n -> O(n²) 
//    {
//        for (int j = 0; j < 10; j++)
//        {
//            iterations++;
//        }
//    }
//
//    Console.WriteLine(iterations);
//
//    iterations = 0;
//
//    for (int i = 0; i < 10; i++)  
//    {
//        iterations++;
//    }
//
//    for (int i = 0; i < 10; i++)
//    {
//        iterations++;
//    }
//
//    Console.WriteLine(iterations);
//}

