using System;
using System.ComponentModel.DataAnnotations;

namespace Flight.Models
{
    public class FlightModel
    {
        [Key]
        [Required]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "From city is required")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "To city is required")]
        public string To { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Price is required")]
        [Range(0, 10000, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }
    }
}