using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace Sort
{
    class Inputhandler
    {
        public static List<int> ChooseRndorMan()
        {
            int number = 0;
            Console.WriteLine("Wähle 1 um zufällige Zahlen zu generieren oder 2 um manuell zahlen einzugeben");
            string Input = Console.ReadLine();
            bool sucess = int.TryParse(Input, out number);

            switch (number)
            {
                case 1:
                    return FillRandomNumbers();
                    
                case 2:
                    return InputNumbers();

                default:
                    return new List<int>();
            }
            //if (!sucess) 
            //{
            //    Input = Console.ReadLine()!;
            //}
            
        }

        public static void ChooseSort(List<int> n)
        {
            int number = 0;
            Console.WriteLine("Wähle 1 für den BubbleSort \n Wähle 2 für den StalinSort \n Wähle 3 für den eigenen CorrectionSort");
            string Input = Console.ReadLine();
            bool sucess = int.TryParse(Input, out number);

            switch (number)
            {
                case 1:
                    Sortingmachines.BubbleSort(n);
                    break;
                case 2:
                    Sortingmachines.StalinSort(n);
                    break;
                case 3:
                    Sortingmachines.CorrectionSort(n);
                    break;
            }

        }

        public static void ChoosePrint(List<int> n)
        {
            int number = 0;
            Console.WriteLine(" Wähle 1 für Aufsteigende Sortierung \n Wähle 2 für absteigende Sortierung \n Wähle 3 für die ZickZack Sortierung");
            string Input = Console.ReadLine();
            bool sucess = int.TryParse(Input, out number);

            switch (number)
            {
                case 1:
                    Print.PrintAscending(n);
                    break;
                case 2:
                    Print.PrintDescending(n);
                    break;
                case 3:
                    Print.PrintZigZag(n);
                    break;
            }

        }


        public static List<int> InputNumbers()
        {
            List<int> n = new List<int>();
            int _numbers;
            bool isValid;
            bool endInput = false;
            string _input;
            int _value = 1;

            do
            {
                Console.WriteLine("Know Enter you Numbers, if you are done Enter E to go on");
                _input = Console.ReadLine()!;
                isValid = int.TryParse(_input, out _numbers);
                
                if(_input == "E" && !isValid && n.Count > 0) 
                {
                    endInput = true;
                    break;
                }

                if (!isValid)
                {
                    Console.WriteLine("Please use NUMBERS :)");
                    _input = Console.ReadLine();
                }
                
                    n.Add(_numbers);
                    Console.WriteLine($"Number no.{_value++} added: {_numbers}");

            } while (!endInput);

            ChooseSort(n);
            return n;
        }

        public static List<int> FillRandomNumbers()
        {
            List<int> n = new List<int>();
            Random rnd = new Random();
            Console.WriteLine("Eine Liste mit 10 zufälligen Zahlen wird generiert");
            for (int i = 0; i < 10; i++)
            {
                int rndNumbers = rnd.Next(100);
                n.Add(rndNumbers);
            }
            foreach (int p in n)
                Console.Write($"{p}  ");
            Console.WriteLine("\n");
            ChooseSort(n);
            return n;

        }

    }
}
