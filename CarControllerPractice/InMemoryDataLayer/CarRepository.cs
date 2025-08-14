using CarControllerPractice.Controllers;
using CarControllerPractice.Modals;

namespace CarControllerPractice.InMemoryDataLayer
{
    public class CarRepository: ICarRepository
    {
        public static List<CarModal> Cars { get; } = new()
            {
                new CarModal { id = 1, CarName = "Swift", Comapany = "Maruti", DOM = DateTime.Now, Price = 500000},
                new CarModal { id = 2, CarName = "Baleno", Comapany = "Maruti", DOM = DateTime.Now, Price = 700000},
                new CarModal { id = 3, CarName = "Creta", Comapany = "Hyundai", DOM = DateTime.Now, Price = 1000000},
                new CarModal { id = 4, CarName = "XUV", Comapany = "Mahindra", DOM = DateTime.Now, Price = 1200000},
                new CarModal { id = 5, CarName = "Innova", Comapany = "Toyota", DOM = DateTime.Now, Price = 1500000},
            };

        public List<CarModal> AddCar(CarModal car)
        {
            Cars.Add(car);
            return Cars;
        }

        public List<CarModal> DeleteCar(int id)
        {
            var car = Cars.Where(c => c.id == id).FirstOrDefault();
            if (car != null)
            {
                Cars.Remove(car);
            }
            return Cars;
        }

        public CarModal GetCarById(int id)
        {
            var car =Cars.Where(c => c.id == id).FirstOrDefault();
            return car;
        }

        public List<CarModal> GetCars()
        {
            return Cars;
        }

       

        public int UpdateCar(int id, CarModal car)
        {
            var ca = Cars.Where(c => c.id == id).FirstOrDefault();
            if (car != null)
            {
                ca.CarName = car.CarName;
                ca.Comapany = car.Comapany;
                ca.DOM = car.DOM;
                ca.Price = car.Price;
                return 1;
            }
            return 0;
        }
    }
}
