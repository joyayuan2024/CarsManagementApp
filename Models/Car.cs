using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarsManagementApp.Models
{
    [Table("Cars")]
    public class Car
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CarId { get; set; }

        [Required]
        [MaxLength(17)]
        [Display(Name = "VIN Number")]
        public string VIN { get; set; }

        [Required]
        [MaxLength(50)]
        public string Make { get; set; }

        [Required]
        [MaxLength(50)]
        public string Model { get; set; }

        [Required]
        [Range(1900, 2100)]
        public int Year { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 9999999.99)]
        public decimal Price { get; set; }

        [MaxLength(50)]
        public string Color { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } // Available, Sold, Reserved

        public DateTime DateAdded { get; set; }

        // Constructor
        public Car()
        {
            DateAdded = DateTime.Now;
            Status = "Available";
            VIN = string.Empty;
            Make = string.Empty;
            Model = string.Empty;
            Color = string.Empty;
        }
    }
}