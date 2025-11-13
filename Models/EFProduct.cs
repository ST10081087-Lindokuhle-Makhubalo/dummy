using System.ComponentModel.DataAnnotations;

namespace ABC_RETAIL.Models
{
    public class EFProduct
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public double Price { get; set; }

        [Required]
        public int Stock { get; set; }

        public string? ImageUrl { get; set; }
    }
}

   

