using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CarManagementApp.Models;


[AllowAnonymous] 
public class ManufacturerController : Controller
{
    private readonly IManufacturerService _manufacturerService;

    public ManufacturerController(IManufacturerService manufacturerService)
    {
        _manufacturerService = manufacturerService;
    }
    
    public IActionResult Index()
    {
        var manufacturers = _manufacturerService.GetAllManufacturers();
        return View(manufacturers);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Manufacturer manufacturer)
    {
        if (ModelState.IsValid)
        {
            _manufacturerService.AddManufacturer(manufacturer);
            return RedirectToAction("Index");
        }
        return View(manufacturer);
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var manufacturer = _manufacturerService.GetManufacturerById(id);
        if (manufacturer == null)
        {
            return NotFound();
        }
        return View(manufacturer);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Manufacturer manufacturer)
    {
        if (ModelState.IsValid)
        {
            if (_manufacturerService.UpdateManufacturer(manufacturer))
            {
                return RedirectToAction("Index");
            }
            return NotFound();
        }
        return View(manufacturer);
    }
    
    [HttpGet]
    public IActionResult Details(int id)
    {
        var manufacturer = _manufacturerService.GetManufacturerById(id);
        if (manufacturer == null)
        {
            return NotFound();
        }
        return View(manufacturer);
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var manufacturer = _manufacturerService.GetManufacturerById(id);
        if (manufacturer == null)
        {
            return NotFound();
        }
        return View(manufacturer);
    }
    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (_manufacturerService.DeleteManufacturer(id))
        {
            return RedirectToAction("Index");
        }
        return NotFound();
    }
}