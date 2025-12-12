namespace CarManagementApp.Models
{
    public interface IManufacturerService
    {
        List<Manufacturer> GetAllManufacturers();
        Manufacturer? GetManufacturerById(int id);
        void AddManufacturer(Manufacturer manufacturer);
        bool UpdateManufacturer(Manufacturer manufacturer);
        bool DeleteManufacturer(int id);
    }
}