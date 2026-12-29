using Lecture7Logic.Models;
using Lecture7Logic.Service;

namespace Lecture7ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                const string filePath = @"C:\Users\User\Desktop\IT STEP\BCTF5-NC\BCTF5NC\Lecture7Logic\Data\vehicles.csv";
                VehicleService vs = new();

                var cars = Vehicle.TransformToVechicles(filePath);

                //var allMercedeses = vs.GetAllMercedeses(cars);
                //var allBmws = vs.GetAllBmws(cars);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR]: {ex.Message}.{ex?.InnerException?.Message}");
            }


        }


    }
}
