using System;

namespace Practice1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Toyota", "Camry", 2024, 4, "Автомат");
            Motorcycle moto = new Motorcycle("Mercedes", "A700", 2025, "Спорт", true);

            Garage garage1 = new Garage();
            garage1.AddVehicle(car);
            garage1.AddVehicle(moto);

            Fleet fleet = new Fleet();
            fleet.AddGarage(garage1);

            Vehicle found = fleet.FindVehicle("Mercedes");
            Vehicle found1 = fleet.FindVehicle("Toyota");

            if (found != null)
            {
                Console.WriteLine($"Найдено транспортное средство: {found.Brand} {found.Model}");
                found.Start();
            }

            if (found1 != null)
            {
                Console.WriteLine($"Найдено транспортное средство: {found1.Brand} {found1.Model}");
                found1.Start();
                found1.Stop();
            }


            garage1.RemoveVehicle(moto);
            Console.WriteLine("Мотоцикл удалён из гаража");

            Console.ReadKey();
        }
    }
}
