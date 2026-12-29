namespace Lecture7Logic.Models
{
    public class Vehicle
    {
        public string? Make { get; set; }
        public string? Model { get; set; }
        public int Cylinder { get; set; }
        public double Engine { get; set; }
        public string? Drive { get; set; }
        public string? Transmission { get; set; }
        public int City { get; set; }
        public int Combined { get; set; }
        public int Highway { get; set; }

        private static Vehicle Parse(string arg)
        {
            Vehicle result = new();
            string[] carAsArray = arg.Split(',');

            result.Make = carAsArray[0];
            result.Model = carAsArray[1];
            result.Cylinder = Convert.ToInt32(carAsArray[2]);
            result.Engine = Convert.ToDouble(carAsArray[3]);
            result.Drive = carAsArray[4];
            result.Transmission = carAsArray[5];
            result.City = Convert.ToInt32(carAsArray[6]);
            result.Combined = Convert.ToInt32(carAsArray[7]);
            result.Highway = Convert.ToInt32(carAsArray[8]);

            return result;
        }


        public static List<Vehicle> TransformToVechicles(string filePath)
        {
            string[] fileInfoAsText = File.ReadAllLines(filePath);
            List<Vehicle> vehicles = new();
            for (int i = 1; i < fileInfoAsText.Length; i++)
                vehicles.Add(Parse(fileInfoAsText[i]));

            return vehicles;
        }

        public double CalculateFuelConsumption()
        {
            return Combined > 0 ? 100.0 / Combined : 0;
        }

    }
}
