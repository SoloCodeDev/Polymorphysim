using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphysim.Models
{
    public class ElectricCar : Car
    {

        public ElectricCar(string model, int year) : base(model, year) { }

        public override void DisplayInfo()
        {
           
            Console.WriteLine($"Electric Car - Model: {Model}, Year: {Year}");
        }

        public override void StartEngine()
        {
           Console.WriteLine("Starting electric motor!");
        }
        protected override void Accelerate(int speed)
        {
            Console.WriteLine($"Accelerating silently at {speed} mph");
        }
    }
    
}
