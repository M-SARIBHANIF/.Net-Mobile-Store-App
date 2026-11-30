//Analysis: The provided code defines a C# class named `ProductSpecification` within the `MobileShop.Models` namespace.
//This class represents a specification associated with a product in a mobile shop application. It includes properties for the specification's name, value, group name, and display order.
//The class also establishes a foreign key relationship with the `Product` class, indicating that each `ProductSpecification` is linked to a specific product.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileShop.Models
{
    public class ProductSpecification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Specification Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Display(Name = "Specification Value")]
        public string Value { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Group Name")]
        public string? GroupName { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        // Foreign Key
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
}