using Lecture7Logic.Models;

namespace Lecture7Logic.Service
{
    public class VehicleService
    {
        public List<Vehicle> GetAllMercedeses(List<Vehicle> allCars)
        {
            //var result = allCars.Where(car => car.Make.Contains("Mercedes", StringComparison.OrdinalIgnoreCase));


            List<Vehicle> result = new();
            foreach (var car in allCars)
            {
                if (car.Make.Contains("Mercedes", StringComparison.OrdinalIgnoreCase))
                    result.Add(car);
            }

            return result;
        }
        public List<Vehicle> GetAllBmws(List<Vehicle> allCars)
        {
            List<Vehicle> result = new();
            foreach (var car in allCars)
            {
                if (car.Make.Contains("Bmw", StringComparison.OrdinalIgnoreCase))
                    result.Add(car);
            }

            return result;
        }
        public List<Vehicle> GetAllAutomaticBmws(List<Vehicle> allCars)
        {
            List<Vehicle> result = new();
            foreach (var car in allCars)
            {
                if (car.Make.Contains("Bmw", StringComparison.OrdinalIgnoreCase) && car.Transmission.Contains("Automatic"))
                    result.Add(car);
            }

            return result;
        }



    }
}
