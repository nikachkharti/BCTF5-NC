using Lecture7Logic.Models;
using System.Text.Json;

namespace Lecture7DesktopApp
{
    public partial class Form1 : Form
    {
        const string filePath = @"C:\Users\User\Desktop\IT STEP\BCTF5-NC\BCTF5NC\Lecture7Logic\Data\vehicles.csv";


        public Form1()
        {
            InitializeComponent();
        }

        private void testBtn_Click(object sender, EventArgs e)
        {
            var allCars = Vehicle.TransformToVechicles(filePath);

            var allCarsInJson = JsonSerializer.Serialize(allCars, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}
