using System.ComponentModel.DataAnnotations;

namespace CarServiceAPI.Models
{
    public class Owner
    {
        [Key]
        public int OwnerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        // Navigation Property - One owner can have multiple cars
        public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}