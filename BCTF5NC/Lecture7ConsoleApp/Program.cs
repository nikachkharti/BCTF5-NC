using Lecture7Logic.Models;

namespace Lecture7ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                const string filePath = @"C:\Users\User\Desktop\IT STEP\BCTF5-NC\BCTF5NC\Lecture7Logic\Data\vehicles.csv";
                var cars = TransformToVechicles(filePath);



            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR]: {ex.Message}.{ex?.InnerException?.Message}");
            }


        }

        private static List<Vehicle> TransformToVechicles(string filePath)
        {
            string[] fileInfoAsText = File.ReadAllLines(filePath);
            List<Vehicle> vehicles = new();
            for (int i = 1; i < fileInfoAsText.Length; i++)
                vehicles.Add(Vehicle.Parse(fileInfoAsText[i]));

            return vehicles;
        }
    }
}
