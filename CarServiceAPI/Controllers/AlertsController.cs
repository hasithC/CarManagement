using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarServiceAPI.Data;
using CarServiceAPI.Models;

namespace CarServiceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertsController : ControllerBase
    {
        private readonly CarServiceDbContext _context;

        public AlertsController(CarServiceDbContext context)
        {
            _context = context;
        }

        // GET: api/Alerts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAlerts()
        {
            var alerts = await _context.ServiceAlerts
                .Include(sa => sa.Car)
                    .ThenInclude(c => c.User)
                .Include(sa => sa.Car)
                    .ThenInclude(c => c.Owner)
                .Select(sa => new
                {
                    sa.AlertId,
                    sa.CarId,
                    CarNumberPlate = sa.Car.NumberPlate,
                    UserName = sa.Car.User.Name,
                    UserEmail = sa.Car.User.Email,
                    UserPhone = sa.Car.User.PhoneNumber,
                    OwnerEmail = sa.Car.Owner.Email,
                    sa.CurrentKm,
                    sa.AlertKm,
                    sa.ServiceDueKm,
                    sa.EmailSent,
                    sa.SmsSent,
                    sa.AlertSentDate,
                    sa.CreatedDate
                })
                .OrderByDescending(sa => sa.CreatedDate)
                .ToListAsync();

            return Ok(alerts);
        }

        // GET: api/Alerts/pending
        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<object>>> GetPendingAlerts()
        {
            var pendingAlerts = await _context.Cars
                .Include(c => c.User)
                .Include(c => c.Owner)
                .Where(c => c.CurrentKilometers >= 900 && !c.IsAlertSent)
                .Select(c => new
                {
                    c.CarId,
                    c.NumberPlate,
                    c.CurrentKilometers,
                    c.NextServiceKm,
                    UserName = c.User.Name,
                    UserEmail = c.User.Email,
                    UserPhone = c.User.PhoneNumber,
                    OwnerEmail = c.Owner.Email,
                    OwnerName = c.Owner.Name,
                    AlertMessage = $"Your car {c.NumberPlate} has reached {c.CurrentKilometers}km. Please schedule service before {c.NextServiceKm}km."
                })
                .ToListAsync();

            return Ok(pendingAlerts);
        }

        // POST: api/Alerts/send-email/{carId}
        [HttpPost("send-email/{carId}")]
        public async Task<IActionResult> SendEmailAlert(int carId)
        {
            var car = await _context.Cars
                .Include(c => c.User)
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.CarId == carId);

            if (car == null)
            {
                return NotFound("Car not found.");
            }

            if (car.CurrentKilometers < 900)
            {
                return BadRequest("Alert not due yet. Car must have 900+ kilometers.");
            }

            try
            {
                // Simulate email sending (in real implementation, use EmailService)
                var emailContent = GenerateEmailContent(car);
                
                // Create or update service alert
                var existingAlert = await _context.ServiceAlerts
                    .FirstOrDefaultAsync(sa => sa.CarId == carId && sa.AlertKm == 900);

                if (existingAlert != null)
                {
                    existingAlert.EmailSent = true;
                    existingAlert.AlertSentDate = DateTime.UtcNow;
                }
                else
                {
                    var newAlert = new ServiceAlert
                    {
                        CarId = carId,
                        CurrentKm = car.CurrentKilometers,
                        AlertKm = 900,
                        ServiceDueKm = car.NextServiceKm,
                        EmailSent = true,
                        AlertSentDate = DateTime.UtcNow
                    };
                    _context.ServiceAlerts.Add(newAlert);
                }

                // Mark alert as sent in car record
                car.IsAlertSent = true;
                car.UpdatedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = "Email alert sent successfully", 
                    emailContent = emailContent,
                    sentTo = car.User.Email 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error sending email: {ex.Message}");
            }
        }

        // POST: api/Alerts/send-sms/{carId}
        [HttpPost("send-sms/{carId}")]
        public async Task<IActionResult> SendSmsAlert(int carId)
        {
            var car = await _context.Cars
                .Include(c => c.User)
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.CarId == carId);

            if (car == null)
            {
                return NotFound("Car not found.");
            }

            if (car.CurrentKilometers < 900)
            {
                return BadRequest("Alert not due yet. Car must have 900+ kilometers.");
            }

            try
            {
                // Simulate SMS sending (in real implementation, use SMSService)
                var smsContent = GenerateSmsContent(car);
                
                // Update service alert
                var existingAlert = await _context.ServiceAlerts
                    .FirstOrDefaultAsync(sa => sa.CarId == carId && sa.AlertKm == 900);

                if (existingAlert != null)
                {
                    existingAlert.SmsSent = true;
                    existingAlert.AlertSentDate = DateTime.UtcNow;
                }
                else
                {
                    var newAlert = new ServiceAlert
                    {
                        CarId = carId,
                        CurrentKm = car.CurrentKilometers,
                        AlertKm = 900,
                        ServiceDueKm = car.NextServiceKm,
                        SmsSent = true,
                        AlertSentDate = DateTime.UtcNow
                    };
                    _context.ServiceAlerts.Add(newAlert);
                }

                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = "SMS alert sent successfully", 
                    smsContent = smsContent,
                    sentTo = car.User.PhoneNumber 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error sending SMS: {ex.Message}");
            }
        }

        private string GenerateEmailContent(Car car)
        {
            return $@"
Dear {car.User.Name},

Your car with number plate {car.NumberPlate} has reached {car.CurrentKilometers} kilometers.

It's time to schedule your car service! Please bring your car for servicing before it reaches {car.NextServiceKm} kilometers.

Car Details:
- Number Plate: {car.NumberPlate}
- Current Kilometers: {car.CurrentKilometers}
- Service Due At: {car.NextServiceKm} km

Please contact us to schedule your appointment.

Best regards,
{car.Owner.Name}
{car.Owner.Email}
{car.Owner.PhoneNumber}
";
        }

        private string GenerateSmsContent(Car car)
        {
            return $"Hi {car.User.Name}, your car {car.NumberPlate} ({car.CurrentKilometers}km) needs service before {car.NextServiceKm}km. Contact {car.Owner.Name} at {car.Owner.PhoneNumber}";
        }
    }
}