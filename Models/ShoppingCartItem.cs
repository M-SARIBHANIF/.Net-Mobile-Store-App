//Analysis: The code defines a C# class named `ShoppingCartItem` that represents an item in a shopping cart for a mobile shop application.
//It includes properties for the item's ID, cart ID, quantity, creation date, and a foreign key reference to a `Product`.
//The class also has a computed property to calculate the total price based on the product's sale price and quantity.
//Data annotations are used for validation and database mapping.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileShop.Models
{
    public class ShoppingCartItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CartId { get; set; } = string.Empty;

        [Required]
        public int Quantity { get; set; } = 1;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign Key
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        // Navigation Properties
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;

        // Computed Properties
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice => Product != null ? Product.SalePrice * Quantity : 0;
    }
}