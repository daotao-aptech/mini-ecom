using System.ComponentModel.DataAnnotations.Schema;

namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents an item within an order.
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Gets or sets the unique identifier for the order item.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the ID of the order this item belongs to.
        /// </summary>
        public int OrderId { get; set; }
        /// <summary>
        /// Gets or sets the navigation property for the associated order.
        /// </summary>
        public Order? Order { get; set; }
        /// <summary>
        /// Gets or sets the ID of the product in this order item.
        /// </summary>
        public int ProductId { get; set; }
        /// <summary>
        /// Gets or sets the navigation property for the associated product.
        /// </summary>
        public Product? Product { get; set; }
        /// <summary>
        /// Gets or sets the quantity of the product in this order item.
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// Gets or sets the unit price of the product at the time of the order.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }
}