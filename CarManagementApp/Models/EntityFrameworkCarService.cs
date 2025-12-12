using Microsoft.EntityFrameworkCore;
using CarManagementApp.Data;
using CarManagementApp.Models;

namespace CarManagementApp.Models
{
    public class EntityFrameworkCarService : ICarService
    {
        private readonly AppDbContext _context;
        private readonly IDateTimeProvider _dateTimeProvider;

        public EntityFrameworkCarService(AppDbContext context, IDateTimeProvider dateTimeProvider)
        {
            _context = context;
            _dateTimeProvider = dateTimeProvider;
        }

        public void AddCar(Car car)
        {
            car.Created = _dateTimeProvider.GetCurrentDateTime();
            _context.Cars.Add(car);
            _context.SaveChanges();
        }

        public bool DeleteCarById(int id)
        {
            var car = _context.Cars.Find(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public bool UpdateCar(Car car)
        {
            try
            {
                _context.Cars.Update(car);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Car> GetCars()
        {
            return _context.Cars
                .Include(c => c.Manufacturer)
                .OrderBy(c => c.Id)
                .ToList();
        }

        public Car? GetCarById(int id)
        {
            return _context.Cars
                .Include(c => c.Manufacturer)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<Car> GetPaginatedCars(int page, int pageSize, out int totalCount)
        {
            totalCount = _context.Cars.Count();
            
            return _context.Cars
                .Include(c => c.Manufacturer)
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
    }
}