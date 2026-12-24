namespace Lecture5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] testArray = [10, 2, 30, 7, 3];
            int[] testArray2 = [3, 3, 1, 5, 7];
            int[] testArray3 = [3, 3, 1, 5, 7];


            var orderedArray = OrderBy(testArray2);



            string[] names = ["John", "Jane", "Jack"];
            int[] numbers = ArrayGenerator(5);


            //1. ინდექსის ძებნა int - ებში
            int numberToFind = InputNumberToFind();
            int index = IndexOfInt(numbers, numberToFind);



            //2. ინდექსის ძებნა string - ებში
            string nameToFind = InputNameToFind();
            var nameIndex = IndexOfString(names, nameToFind);


            PrintCompleteInfo(numberToFind, index, nameToFind, nameIndex);
        }

        static int[] OrderBy(int[] arrayToSort)
        {
            for (int i = 0; i < arrayToSort.Length - 1; i++)
            {
                for (int j = i + 1; j < arrayToSort.Length; j++)
                {
                    if (arrayToSort[j] < arrayToSort[i])
                    {
                        int temp = arrayToSort[i];
                        arrayToSort[i] = arrayToSort[j];
                        arrayToSort[j] = temp;
                    }
                }
            }

            return arrayToSort;
        }
        static int LastIndexOfInt(int[] numbersArray, int elementToFind)
        {
            for (int i = numbersArray.Length - 1; i >= 0; i--)
            {
                if (numbersArray[i] == elementToFind)
                    return i;
            }

            return -1;
        }
        static int[] ArrayGenerator(int size)
        {
            Random rnd = new Random();
            int[] numbers = new int[size];
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rnd.Next(1, 101);

            return numbers;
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
        static int IndexOfInt(int[] numbersArray, int elementToFind)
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
        static int IndexOfString(string[] namesArray, string elementToFind)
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
