using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 
using CarManagementApp.Models;

namespace CarManagementApp.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous] 
    public class CarsApiController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarsApiController(ICarService carService)
        {
            _carService = carService;
        }
        
        [HttpGet]
        public IActionResult GetCars()
        {
            var cars = _carService.GetCars();
            return Ok(cars);
        }
        
        [HttpGet("{id}")]
        public IActionResult GetCar(int id)
        {
            var car = _carService.GetCarById(id);
            if (car == null)
            {
                return NotFound();
            }
            return Ok(car);
        }
        
        [HttpPost]
        public IActionResult PostCar([FromBody] Car car)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _carService.AddCar(car);
            return CreatedAtAction(nameof(GetCar), new { id = car.Id }, car);
        }
        
        [HttpPut("{id}")]
        public IActionResult PutCar(int id, [FromBody] Car car)
        {
            if (id != car.Id)
            {
                return BadRequest();
            }

            if (_carService.UpdateCar(car))
            {
                return NoContent();
            }
            return NotFound();
        }
        
        [HttpDelete("{id}")]
        public IActionResult DeleteCar(int id)
        {
            if (_carService.DeleteCarById(id))
            {
                return NoContent();
            }
            return NotFound();
        }
    }
}