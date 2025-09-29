using System.ComponentModel.DataAnnotations;

namespace PD421_MVC_Shop.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Вкажіть ім'я")]
        [MaxLength(50, ErrorMessage = "Максимально довжина 50 символів")]
        public required string Name { get; set; }

        public List<Product> Products { get; set; } = []; // Initialize to an empty collection
    }
}
