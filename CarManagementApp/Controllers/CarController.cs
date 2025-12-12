using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using CarManagementApp.Models;


[AllowAnonymous] 
public class CarController : Controller
{
    private readonly ICarService _carService;
    private readonly IManufacturerService _manufacturerService;

    public CarController(ICarService carService, IManufacturerService manufacturerService)
    {
        _carService = carService;
        _manufacturerService = manufacturerService;
    }
    
    public IActionResult Index(int page = 1)
    {
        const int pageSize = 10;
        var cars = _carService.GetPaginatedCars(page, pageSize, out int totalCount);
        
        var model = new PaginationModel<Car>
        {
            Items = cars,
            PageNumber = page,
            PageSize = pageSize,
            TotalItems = totalCount
        };
        
        return View(model);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        var model = new Car();
        LoadManufacturers(model);
        return View(model);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Car car)
    {
        if (ModelState.IsValid)
        {
            var manufacturer = _manufacturerService.GetManufacturerById(car.ManufacturerId);
            if (manufacturer != null)
            {
                car.ManufacturerName = manufacturer.Name;
            }
            
            _carService.AddCar(car);
            return RedirectToAction("Index");
        }
        
        LoadManufacturers(car);
        return View(car);
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var car = _carService.GetCarById(id);
        if (car == null)
        {
            return NotFound();
        }
        
        LoadManufacturers(car);
        return View(car);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Car car)
    {
        if (ModelState.IsValid)
        {
            var manufacturer = _manufacturerService.GetManufacturerById(car.ManufacturerId);
            if (manufacturer != null)
            {
                car.ManufacturerName = manufacturer.Name;
            }
            
            if (_carService.UpdateCar(car))
            {
                return RedirectToAction("Index");
            }
            return NotFound();
        }
        
        LoadManufacturers(car);
        return View(car);
    }
    
    [HttpGet]
    public IActionResult Details(int id)
    {
        var car = _carService.GetCarById(id);
        if (car == null)
        {
            return NotFound();
        }
        return View(car);
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var car = _carService.GetCarById(id);
        if (car == null)
        {
            return NotFound();
        }
        return View(car);
    }
    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (_carService.DeleteCarById(id))
        {
            return RedirectToAction("Index");
        }
        return NotFound();
    }

    private void LoadManufacturers(Car car)
    {
        car.Manufacturers = _manufacturerService.GetAllManufacturers()
            .Select(m => new SelectListItem 
            { 
                Value = m.Id.ToString(), 
                Text = m.Name 
            })
            .ToList();
    }
}