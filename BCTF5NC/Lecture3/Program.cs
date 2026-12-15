namespace Lecture3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //for (int i = 1; i <= 100; i++)
            //{
            //    if (i % 2 != 0)
            //    {
            //        Console.WriteLine($"Iterator: {i}");
            //    }
            //}


            //for (int i = 100; i >= 1; i--)
            //{
            //    if (i % 2 != 0)
            //    {
            //        Console.WriteLine($"Iterator: {i}");
            //    }
            //}


            //int i = 1;
            //while (i <= 5)
            //{
            //    if (i % 2 != 0)
            //        Console.WriteLine($"Iterator: {i}");
            //    i++;
            //}



            //int i = 1;
            //do
            //{
            //    Console.WriteLine($"Iterator: {i}");
            //    i++;
            //}
            //while (i <= 5);


            //string[] friends = ["John", "Jane", "Bob"];

            //foreach (var firend in friends)
            //{
            //    Console.WriteLine($"Friend: {firend}");
            //}



            //try
            //{
            //    int x = 10;
            //    int y = 0;

            //    Console.WriteLine(x / y);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"[ERROR]: {ex.Message}");
            //}
            //finally
            //{
            //    Console.WriteLine("Finally block executed.");
            //}


            //try
            //{
            //    int age = int.Parse(Console.ReadLine());

            //    if (age < 18)
            //    {
            //        throw new ArgumentException("You must be at least 18 years old.");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}


            Console.WriteLine("...CALCULATOR...");

            while (true)
            {
                try
                {
                    Console.Write("NUM-1: ");
                    int firstNumber = int.Parse(Console.ReadLine());

                    Console.Write("[+ - * / q for exit]: ");
                    char operation = char.Parse(Console.ReadLine());

                    Console.Write("NUM-2: ");
                    int secondNumber = int.Parse(Console.ReadLine());

                    switch (operation)
                    {
                        case '+':
                            Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
                            break;
                        case '-':
                            Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
                            break;
                        case '*':
                            Console.WriteLine($"{firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
                            break;
                        case '/':
                            Console.WriteLine($"{firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
                            break;
                        case 'q':
                        case 'Q':
                            break;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR]: {ex.Message}");
                }
            }


        }

    }
}
