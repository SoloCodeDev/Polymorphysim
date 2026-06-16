using Polymorphysim.Models;

namespace Polymorphysim
{
    public class Program
    {
        static void Main(string[] args)
        {
            Car regularCar = new Car("Sedan", 2022);
            SportCar sportsCar = new SportCar("Supercar", 2023);
            ElectricCar electricCar = new ElectricCar("Tesla", 2022);

            regularCar.DisplayInfo();
            sportsCar.DisplayInfo();
            electricCar.DisplayInfo();


            Console.WriteLine();

            regularCar.OperateVehicle(60);
            sportsCar.OperateVehicle(120);
            electricCar.OperateVehicle(70);

        }
    }
}
