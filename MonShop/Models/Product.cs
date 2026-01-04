using System.ComponentModel.DataAnnotations;

namespace MonShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "La description est obligatoire")]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Le prix doit être entre 0.01 et 100000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "La catégorie est obligatoire")]
        public string Category { get; set; }

        [Required]
        [Range(0, 10000, ErrorMessage = "Le stock doit être entre 0 et 10000")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "L'URL de l'image est obligatoire")]
        public string ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}