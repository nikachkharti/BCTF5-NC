using System.Net;

namespace Lecture2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// + - * / %
            //const int a = 10;
            //const int b = 3;

            //Console.WriteLine(a + b);
            //Console.WriteLine(a - b);
            //Console.WriteLine(a * b);
            //Console.WriteLine(a / b); // 2
            //Console.WriteLine(a % b); // 0


            // =  +=  -=  *=  /=  %=

            //int x = 5;
            //x += 5; // Equivalent to x = x + 5
            //x -= 5; // Equivalent to x = x - 5
            //x *= 5; // Equivalent to x = x * 5
            //x /= 5; // Equivalent to x = x / 5
            //x %= 5; // Equivalent to x = x % 5






            // == != > < >= <=
            //int x = 2;
            //int y = 2;

            //Console.WriteLine(x == y); //TRUE
            //Console.WriteLine(x != y); //FALSE
            //Console.WriteLine(x > y); //FALSE
            //Console.WriteLine(x < y); //FALSE
            //Console.WriteLine(x >= y); //TRUE
            //Console.WriteLine(x <= y); //TRUE



            // && ---> და
            // || ---> ან
            // ! ---> არა


            //int age = 20;
            //bool passExam = false;

            //bool canEnterUniversity = age >= 18 && passExam;

            ////Console.WriteLine(canEnterUniversity);


            //bool isVip = false;
            //bool hasCoupon = true;

            //bool getDiscount = (isVip || hasCoupon) && canEnterUniversity;

            //Console.WriteLine(getDiscount);



            // if
            // if - else
            // if - else if - else 
            // switch case
            // Ternary (? :)


            //int age = 20;

            //if (age >= 18) //TRUE
            //    Console.WriteLine("You are adult.");
            //else
            //    Console.WriteLine("You are not adult");


            //int score = 60;
            //string totalScore = default;

            //if (score >= 90)
            //    totalScore = "A";
            //else if (score >= 80)
            //    totalScore = "B";
            //else if (score >= 70)
            //    totalScore = "C";
            //else if (score >= 60)
            //    totalScore = "D";
            //else
            //    totalScore = "F";



            //switch (score)
            //{
            //    case >= 90:
            //        totalScore = "A";
            //        break;
            //    case >= 80:
            //        totalScore = "B";
            //        break;
            //    case >= 70:
            //        totalScore = "C";
            //        break;
            //    case >= 60:
            //        totalScore = "D";
            //        break;
            //    default:
            //        totalScore = "F";
            //        break;
            //}




            //Console.WriteLine($"Final Score: {totalScore}");



            //int age = 20;
            //string result = age >= 18
            //    ? "You are adult."
            //    : "You are not adult";

            //if (age >= 18) //TRUE
            //    Console.WriteLine("You are adult.");
            //else
            //    Console.WriteLine("You are not adult");



            // HOMEWORK //


            //            სავარჯიშო №5 — სტუდენტის შეფასება
            //შექმენით პროგრამა, რომელიც მიიღებს სტუდენტის ქულას 0 - დან 100 - მდე.
            //განსაზღვრეთ შეფასება შემდეგი წესებით:
            //ქულა შეფასება
            //90 - 100  A
            //80 - 89   B
            //70 - 79   C
            //50 - 69   D
            //0 - 49    F
            //თუ მომხმარებელმა შეიყვანა 0 - ზე ნაკლები ან 100 - ზე მეტი რიცხვი, დაბეჭდეთ Invalid score.
            //გამოიყენეთ: if-else if-else, შედარების ოპერატორები.


            Console.Write("Hello Teacher. Please enter the student's score: ");
            int score = Convert.ToInt32(Console.ReadLine());

            if (score < 0 || score > 100)
                Console.WriteLine("Invalid score.");
            else if (score >= 90)
                Console.WriteLine("Grade: A");
            else if (score >= 80)
                Console.WriteLine("Grade: B");
            else if (score >= 70)
                Console.WriteLine("Grade: C");
            else if (score >= 50)
                Console.WriteLine("Grade: D");
            else
                Console.WriteLine("Grade: F");


            switch (score)
            {
                case < 0:
                case > 100:
                    Console.WriteLine("Invalid score.");
                    break;
                case >= 90:
                    Console.WriteLine("Grade: A");
                    break;
                case >= 80:
                    Console.WriteLine("Grade: B");
                    break;
                case >= 70:
                    Console.WriteLine("Grade: C");
                    break;
                case >= 50:
                    Console.WriteLine("Grade: D");
                    break;
                default:
                    Console.WriteLine("Grade: F");
                    break;
            }



            //int value = 5;

            //switch (value)
            //{
            //    case int n when n >= 4 && n <= 6:
            //        Console.WriteLine("Value is between 4 and 6");
            //        break;
            //}

            //if (value >= 4 && value <= 6)
            //{
            //    Console.WriteLine("Value is between 4 and 6");
            //}


        }
    }
}
