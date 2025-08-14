using System.Security.Cryptography.X509Certificates;
using CarControllerPractice.InMemoryDataLayer;
using CarControllerPractice.Modals;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarControllerPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly ICarRepository carRepository;

        public CarsController(ICarRepository carRepository)
        {
            this.carRepository = carRepository;
        }

        //Diaplaying all the cars data 

        [HttpGet]
        [Route("Ashish")]
        public ActionResult GetAllCars()
        {
            return Ok(carRepository.GetCars());
        }
        // getting all the cars by id 
        [HttpGet("{id}")]
        [Route("Ranjan")]
        public IActionResult GetCarById(int id)
        {
            var car = carRepository.GetCarById(id);
            if (car == null)
            {
                return NotFound($"Car with ID {id} not found.");
            }
            return Ok(car);
        }
        // Adding new car
        //    [HttpPost]
        //    public IActionResult AddCar([FromBody] CarModal car)
        //    {
        //        if (car == null)
        //        {
        //            return BadRequest();
        //        }
        //        return Ok(carRepository.AddCar(car));
        //    }

        //    // Deleting car by id
        //    [HttpDelete("{id}")]
        //    public ActionResult DeleteCar(int id)
        //    {
        //        if (id > 0)
        //        {
        //            return Ok(carRepository.DeleteCar(id));
        //        }
        //        else { return NotFound($"Car with ID {id} not found."); }
        //    }

        //    // Updating the car by id
        //    [HttpPut("{id}")]
        //    public IActionResult UpdateCar(int id, [FromBody] CarModal car)
        //    {
        //        if (car == null)
        //        {
        //            return BadRequest();
        //        }
        //        var updatedCar = carRepository.UpdateCar(id, car);
        //        if (updatedCar != null)
        //        {
        //            return Ok(updatedCar);
        //        }
        //        return NotFound($"Car with ID {id} not found.");
        //    }
        //}
    }
}
        //{

        //    //public static List<CarModal> Cars = new()
        //    //{
        //    //    new() { id = 1, CarName = "Swift", Comapany = "Maruti", DOM = DateTime.Now, Price = 500000},
        //    //    new() { id = 2, CarName = "Baleno", Comapany = "Maruti", DOM = DateTime.Now, Price = 700000},
        //    //    new() { id = 3, CarName = "Creta", Comapany = "Hyundai", DOM = DateTime.Now, Price = 1000000},
        //    //    new() { id = 4, CarName = "XUV", Comapany = "Mahindra", DOM = DateTime.Now, Price = 1200000},
        //    //    new() { id = 5, CarName = "Innova", Comapany = "Toyota", DOM = DateTime.Now, Price = 1500000},
        //    //};

        //    //Displaying All Cars
        //    [HttpGet]
        //    public IActionResult Get()
        //    {
        //        return Ok(Cars);
        //    }
        //    //Adding new car
        //    [HttpPost]
        //    public IActionResult Post([FromBody] CarModal newCar)
        //    {
        //        if (newCar == null)
        //        {
        //            return BadRequest();
        //        }
        //        Cars.Add(newCar);
        //        return Ok(Cars);
        //    }
        //    //Deleting by id
        //    [HttpDelete("{id}")]
        //    public IActionResult Delete(int id)
        //    {
        //        var ca = Cars.FirstOrDefault(c => c.id == id);
        //        if (ca == null)
        //        {
        //            return NotFound($"Car with ID {id} not found.");
        //        }

        //        Cars.Remove(ca);
        //        return Ok(Cars);
        //    }
        //    //searching by id
        //    [HttpGet("{id}")]
        //    public IActionResult GetbyId(int id)
        //    {
        //        var cs = Cars.Where(c => c.id == id);
        //        if(cs == null)
        //        {
        //            return NotFound($"Car with ID {id} not found.");
        //        }
        //        return Ok(cs);
        //    }

        //    //Updating an existing car
        //    [HttpPut("{id}")]
        //    public IActionResult Put(int id, [FromBody] CarModal updatedCar)
        //    {
        //        if (updatedCar == null)
        //        {
        //            return BadRequest("Car data is null.");
        //        }

        //        var ca = Cars.FirstOrDefault(c => c.id == id);
        //        if (ca == null)
        //        {
        //            return NotFound($"Car with ID {id} not found.");
        //        }

        //        ca.CarName = updatedCar.CarName;
        //        ca.Comapany = updatedCar.Comapany;
        //        ca.Price = updatedCar.Price;

        //        return Ok(Cars);
        //    }


        //}
    
