using CarControllerPractice.Modals;

namespace CarControllerPractice.InMemoryDataLayer
{
    public interface ICarRepository
    {
        List<CarModal> GetCars();
        CarModal GetCarById(int id);
        List<CarModal> AddCar(CarModal car);
        List<CarModal> DeleteCar(int id);

        int UpdateCar( int id,CarModal car);

    }
}
