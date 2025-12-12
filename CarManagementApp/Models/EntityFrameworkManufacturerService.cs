using Microsoft.EntityFrameworkCore;
using CarManagementApp.Data;
using CarManagementApp.Models;

namespace CarManagementApp.Models
{
    public class EntityFrameworkManufacturerService : IManufacturerService
    {
        private readonly AppDbContext _context;

        public EntityFrameworkManufacturerService(AppDbContext context)
        {
            _context = context;
        }

        public List<Manufacturer> GetAllManufacturers()
        {
            return _context.Manufacturers
                .Include(m => m.Cars)
                .OrderBy(m => m.Name)
                .ToList();
        }

        public Manufacturer? GetManufacturerById(int id)
        {
            return _context.Manufacturers
                .Include(m => m.Cars)
                .FirstOrDefault(m => m.Id == id);
        }

        public void AddManufacturer(Manufacturer manufacturer)
        {
            _context.Manufacturers.Add(manufacturer);
            _context.SaveChanges();
        }

        public bool UpdateManufacturer(Manufacturer manufacturer)
        {
            try
            {
                _context.Manufacturers.Update(manufacturer);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteManufacturer(int id)
        {
            var manufacturer = _context.Manufacturers.Find(id);
            if (manufacturer != null)
            {
                _context.Manufacturers.Remove(manufacturer);
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}