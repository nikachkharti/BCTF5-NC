namespace Lecture6
{

    //Positional Record
    public record User(string FirstName, string LastName, int Age);


    public class Person
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        private int age;
        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0)
                    age = value;
            }
        }

    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Person person1 = new()
            {
                FirstName = "Nika",
                LastName = "Chkhartishvili",
                Age = -17
            };
            Person person2 = new()
            {
                FirstName = "Nika",
                LastName = "Chkhartishvili",
                Age = -17
            };

            Console.WriteLine(person1 == person2);



            User user1 = new("Nika", "Chkharishvil", 31);
            User user2 = new("Nika", "Chkharishvil", 31);


            Console.WriteLine(user1 == user2);

        }

        static List<Person> FilterAdultPeople(List<Person> elements)
        {
            List<Person> adultPeople = new();

            foreach (Person element in elements)
            {
                if (element.Age >= 18)
                    adultPeople.Add(element);
            }

            return adultPeople;
        }

    }
}
