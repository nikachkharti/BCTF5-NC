namespace Lecture4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Array

            //int[] studentGrades = [90, 85, 70, 95, 100];


            //string[] studentNames = new string[5];
            //studentNames[0] = "John";
            //studentNames[1] = "Jane";
            //studentNames[2] = "Bob";
            //studentNames[3] = "Alice";
            //studentNames[4] = "Tom";


            //Console.WriteLine(studentNames.Length);


            //for (int i = 0; i < studentNames.Length; i++)
            //{
            //    Console.WriteLine(studentNames[i]);
            //}



            //Random random = new Random();

            //int[] numberMassive = new int[10];

            //// შევსება
            //for (int i = 0; i < numberMassive.Length; i++)
            //{
            //    numberMassive[i] = random.Next(1, 100);
            //    Console.WriteLine(numberMassive[i]);
            //}


            #region მინიმალური რიცხვის პოვნა
            //int minNumber = numberMassive[0];
            //for (int i = 0; i < numberMassive.Length; i++)
            //{
            //    if (numberMassive[i] < minNumber)
            //        minNumber = numberMassive[i];
            //}

            //Console.WriteLine($"The minimum number is: {minNumber}"); 
            #endregion



            //var sum = numberMassive.Sum();
            //var average = numberMassive.Average();



            //int[] x = new int[3];
            //Array.Resize(ref x, 5);





            List<int> intList = new List<int>();
            intList.Add(10);
            intList.Add(20);
            intList.Add(30);
            intList.Add(320);
            intList.Add(16);
            intList.AddRange
            (
                new int[3] { 40, 50, 60 }
            );
            intList.Add(16);

            //intList.TrimExcess();



            //Console.WriteLine($"COUNT= {intList.Count}"); // რამდენი ელემენტი წერია ლისტში
            //Console.WriteLine($"CAPACITY= {intList.Capacity}"); // რამდენია ლისტის რეალური მოცულობა




            //intList.RemoveRange(index: 1, count: 3); // წაშლის ელემენტებს ინდექსებიდან 0-დან 3-მდე

            //bool contains7 = intList.Contains(16);
            //int indexOf16 = intList.IndexOf(16);
            //int lastIndexOf16 = intList.LastIndexOf(16);
            //intList.Clear();
            //intList.Sort(0, 5, default);


        }
    }
}
