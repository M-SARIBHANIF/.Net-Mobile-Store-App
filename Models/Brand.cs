//Analysis: The code defines a C# class named `Brand` within the `MobileShop.Models` namespace.
//This class represents a brand entity in a mobile shop application and includes various properties to store information about the brand,
//such as its name, description, logo URL, country of origin, official website, and status (active or inactive).
//The class also includes data annotations for validation and display purposes, as well as a navigation property to associate products with the brand.
using Stripe;
using System.ComponentModel.DataAnnotations;

namespace MobileShop.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Brand Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(255)]
        [Display(Name = "Logo URL")]
        public string? LogoUrl { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(255)]
        [Display(Name = "Official Website")]
        public string? WebsiteUrl { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}