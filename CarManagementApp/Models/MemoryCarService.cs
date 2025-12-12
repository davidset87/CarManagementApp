namespace CarManagementApp.Models
{
    public class MemoryCarService : ICarService
    {
        private readonly Dictionary<int, Car> _cars = new Dictionary<int, Car>();
        private readonly IDateTimeProvider _dateTimeProvider;
        private int _nextId = 1;

        public MemoryCarService(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
            
            // Sample data for testing
            AddCar(new Car
            {
                Model = "Test Car 1",
                ManufacturerName = "Test Manufacturer",
                EngineCapacity = 2.0,
                HorsePower = 150,
                EngineType = "Gasoline",
                LicensePlate = "TEST001",
                Owner = "Test Owner 1",
                Priority = Priority.Normal,
                ManufacturerId = 1
            });
            
            AddCar(new Car
            {
                Model = "Test Car 2",
                ManufacturerName = "Test Manufacturer",
                EngineCapacity = 1.6,
                HorsePower = 120,
                EngineType = "Diesel",
                LicensePlate = "TEST002",
                Owner = "Test Owner 2",
                Priority = Priority.High,
                ManufacturerId = 2
            });
        }

        public void AddCar(Car car)
        {
            car.Id = _nextId++;
            car.Created = _dateTimeProvider.GetCurrentDateTime();
            _cars.Add(car.Id, car);
        }

        public bool DeleteCarById(int id)
        {
            return _cars.Remove(id);
        }

        public bool UpdateCar(Car car)
        {
            if (_cars.ContainsKey(car.Id))
            {
                _cars[car.Id] = car;
                return true;
            }
            return false;
        }

        public List<Car> GetCars()
        {
            return _cars.Values.OrderBy(c => c.Id).ToList();
        }

        public Car? GetCarById(int id)
        {
            return _cars.ContainsKey(id) ? _cars[id] : null;
        }

        public List<Car> GetPaginatedCars(int page, int pageSize, out int totalCount)
        {
            totalCount = _cars.Count;
            return _cars.Values
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
    }
}