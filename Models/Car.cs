using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphysim.Models
{
    public class Car
    {
        public string Model { get; set; }
        public int Year { get; set; }

        public Car(string model, int year)
        {
            Model = model; 
            Year = year;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Car Model: {Model}, Year: {Year}");
        }

        public virtual void StartEngine()
        {
            Console.WriteLine("Engine started");
        }

        protected virtual void Accelerate(int speed)
        {
            Console.WriteLine($"Accelerating at {speed} mph");
        }
        public void OperateVehicle(int v)
        {
            StartEngine();
            Accelerate(60);
            
        }
    }
}
