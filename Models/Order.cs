using System.ComponentModel.DataAnnotations;

namespace ABC_RETAIL.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        // Foreign keys
        public int UserId { get; set; }      // FK to User
        public int ProductId { get; set; }   // FK to EFProduct

        // Order details
        [Required]
        public string CustomerName { get; set; }  // FIXED: needed for CartController
        [Required]
        public string ProductName { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public string Status { get; set; } = "Pending";

        // Navigation properties
        public User User { get; set; }
        public EFProduct Product { get; set; }
    }
}
