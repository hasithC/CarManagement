using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarServiceAPI.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required]
        [StringLength(20)]
        public string NumberPlate { get; set; } = string.Empty;

        [Required]
        public int CurrentKilometers { get; set; }

        [Required]
        public DateTime LastServiceDate { get; set; }

        public int NextServiceKm { get; set; } = 1000; // First service at 1000km

        public bool IsAlertSent { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int UserId { get; set; }

        // Navigation Property
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        // Foreign Key
        public int OwnerId { get; set; }

        // Navigation Property
        [ForeignKey("OwnerId")]
        public virtual Owner Owner { get; set; } = null!;
    }
}