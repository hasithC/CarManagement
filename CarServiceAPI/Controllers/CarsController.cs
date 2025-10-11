using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarServiceAPI.Data;
using CarServiceAPI.Models;

namespace CarServiceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly CarServiceDbContext _context;

        public CarsController(CarServiceDbContext context)
        {
            _context = context;
        }

        // GET: api/Cars
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCars()
        {
            try
            {
                var cars = await _context.Cars
                    .Include(c => c.User)
                    .Include(c => c.Owner)
                    .Select(c => new
                    {
                        CarId = c.CarId,
                        NumberPlate = c.NumberPlate,
                        CurrentKilometers = c.CurrentKilometers,
                        NextServiceKm = c.NextServiceKm,
                        LastServiceDate = c.LastServiceDate,
                        IsAlertSent = c.IsAlertSent,
                        UserName = c.User.Name,
                        UserEmail = c.User.Email,
                        UserPhone = c.User.PhoneNumber,
                        OwnerName = c.Owner.Name,
                        ServiceDue = c.CurrentKilometers >= (c.NextServiceKm - 100),
                        AlertDue = c.CurrentKilometers >= 900 && !c.IsAlertSent
                    })
                    .ToListAsync();

                return Ok(cars);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // GET: api/Cars/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetCar(int id)
        {
            var car = await _context.Cars
                .Include(c => c.User)
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.CarId == id);

            if (car == null)
            {
                return NotFound();
            }

            return car;
        }

        // PUT: api/Cars/5/kilometers
        [HttpPut("{id}/kilometers")]
        public async Task<IActionResult> UpdateKilometers(int id, [FromBody] UpdateKilometersRequest request)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null)
            {
                return NotFound();
            }

            // Update kilometers
            car.CurrentKilometers = request.Kilometers;
            car.UpdatedDate = DateTime.UtcNow;

            // Check if alert should be sent (at 900km for 1000km service)
            if (car.CurrentKilometers >= 900 && !car.IsAlertSent)
            {
                car.IsAlertSent = true;
                
                // Create service alert record
                var alert = new ServiceAlert
                {
                    CarId = car.CarId,
                    CurrentKm = car.CurrentKilometers,
                    AlertKm = 900,
                    ServiceDueKm = car.NextServiceKm,
                    AlertSentDate = DateTime.UtcNow
                };
                
                _context.ServiceAlerts.Add(alert);
                
                // TODO: Send email/SMS alert here
                // This will be implemented in the service layer
            }

            // Update next service milestone if current service is completed
            if (car.CurrentKilometers >= car.NextServiceKm)
            {
                car.NextServiceKm += 1000; // Next service after 1000km
                car.LastServiceDate = DateTime.UtcNow;
                car.IsAlertSent = false; // Reset for next service
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Cars
        [HttpPost]
        public async Task<ActionResult<Car>> PostCar(CreateCarRequest request)
        {
            // Check if number plate already exists
            if (await _context.Cars.AnyAsync(c => c.NumberPlate == request.NumberPlate))
            {
                return BadRequest("A car with this number plate already exists.");
            }

            // Check if user exists
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
            {
                return BadRequest("User not found.");
            }

            // Check if owner exists
            var owner = await _context.Owners.FindAsync(request.OwnerId);
            if (owner == null)
            {
                return BadRequest("Owner not found.");
            }

            var car = new Car
            {
                NumberPlate = request.NumberPlate,
                CurrentKilometers = request.CurrentKilometers,
                LastServiceDate = DateTime.UtcNow,
                NextServiceKm = 1000,
                UserId = request.UserId,
                OwnerId = request.OwnerId
            };

            _context.Cars.Add(car);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCar", new { id = car.CarId }, car);
        }

        // DELETE: api/Cars/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null)
            {
                return NotFound();
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CarExists(int id)
        {
            return _context.Cars.Any(e => e.CarId == id);
        }
    }

    public class UpdateKilometersRequest
    {
        public int Kilometers { get; set; }
    }

    public class CreateCarRequest
    {
        public string NumberPlate { get; set; } = string.Empty;
        public int CurrentKilometers { get; set; }
        public int UserId { get; set; }
        public int OwnerId { get; set; }
    }
}