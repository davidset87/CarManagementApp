namespace CarManagementApp.Models
{
    public interface ICarService
    {
        void AddCar(Car car);
        bool DeleteCarById(int id);
        bool UpdateCar(Car car);
        List<Car> GetCars();
        Car? GetCarById(int id);
        List<Car> GetPaginatedCars(int page, int pageSize, out int totalCount);
    }
}