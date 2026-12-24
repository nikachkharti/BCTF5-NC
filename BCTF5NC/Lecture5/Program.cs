namespace Lecture5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();

            int[] numbers = new int[5];
            string[] names = new string[3]
            {
                "John",
                "Jane",
                "Jack"
            };

            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rnd.Next(1, 101);


            //1. ინდექსის ძებნა int - ებში
            int numberToFind = InputNumberToFind();
            int index = SearchIndexInIntegers(numbers, numberToFind);



            //2. ინდექსის ძებნა string - ებში
            string nameToFind = InputNameToFind();
            var nameIndex = SearchIndexInStrings(names, nameToFind);


            PrintCompleteInfo(numberToFind, index, nameToFind, nameIndex);
        }


        static void PrintCompleteInfo(int numberToFind, int numberIndex, string nameToFind, int nameIndex)
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine($"{numberToFind} found at index {numberIndex}\n{nameToFind} found at index {nameIndex}");
        }


        static int InputNumberToFind()
        {
            Console.Write("Number to find: ");
            return int.Parse(Console.ReadLine());
        }
        static int SearchIndexInIntegers(int[] numbersArray, int elementToFind)
        {
            for (int i = 0; i < numbersArray.Length; i++)
            {
                if (numbersArray[i] == elementToFind)
                {
                    return i;
                }
            }

            return -1;
        }


        static string InputNameToFind()
        {
            Console.Write("Name to find: ");
            return Console.ReadLine();
        }
        static int SearchIndexInStrings(string[] namesArray, string elementToFind)
        {
            for (int i = 0; i < namesArray.Length; i++)
            {
                if (namesArray[i] == elementToFind)
                {
                    return i;
                }
            }

            return -1;
        }


    }
}
