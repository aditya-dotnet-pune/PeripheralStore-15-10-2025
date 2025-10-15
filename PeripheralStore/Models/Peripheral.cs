using System;
using System.ComponentModel.DataAnnotations;

namespace PeripheralStore.Models
{
    public class Peripheral
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Peripheral name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } // e.g., Keyboard, Mouse, Monitor

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be non-negative")]
        public int QuantityInStock { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}
