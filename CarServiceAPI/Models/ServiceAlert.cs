using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarServiceAPI.Models
{
    public class ServiceAlert
    {
        [Key]
        public int AlertId { get; set; }

        [Required]
        public int CarId { get; set; }

        [Required]
        public int CurrentKm { get; set; }

        [Required]
        public int AlertKm { get; set; } = 900; // Alert at 900km for 1000km service

        [Required]
        public int ServiceDueKm { get; set; } = 1000; // Service due at 1000km

        public bool EmailSent { get; set; } = false;

        public bool SmsSent { get; set; } = false;

        public DateTime AlertSentDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation Property
        [ForeignKey("CarId")]
        public virtual Car Car { get; set; } = null!;
    }
}