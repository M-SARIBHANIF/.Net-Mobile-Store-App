//Analysis: The provided code defines a C# class named `ProductImage` within the `MobileShop.Models` namespace.
//This class represents an image associated with a product in a mobile shop application. It includes properties for the image's URL,
//alternative text, display order, and whether it is the main image for the product.
//The class also establishes a foreign key relationship with the `Product` class, indicating that each `ProductImage` is linked to a specific product.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileShop.Models
{
    public class ProductImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(200)]
        public string? AltText { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Is Main Image")]
        public bool IsMainImage { get; set; } = false;

        // Foreign Key
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
}