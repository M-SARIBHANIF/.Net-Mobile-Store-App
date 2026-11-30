//Analysis: The code defines a Category class in the MobileShop.Models namespace.
//It includes properties for Id, Name, Description, ImageUrl, DisplayOrder, IsActive, CreatedAt, and a collection of Products.
//Data annotations are used for validation and display purposes. The class is designed to represent a category in a mobile shop application.
using Stripe;
using System.ComponentModel.DataAnnotations;

namespace MobileShop.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(255)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}