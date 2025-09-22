namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents an item within a shopping cart.
    /// </summary>
    public class CartItem
    {
        /// <summary>
        /// Gets or sets the unique identifier for the cart item.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the ID of the cart this item belongs to.
        /// </summary>
        public int CartId { get; set; }
        /// <summary>
        /// Gets or sets the navigation property for the associated cart.
        /// </summary>
        public Cart? Cart { get; set; }
        /// <summary>
        /// Gets or sets the ID of the product in this cart item.
        /// </summary>
        public int ProductId { get; set; }
        /// <summary>
        /// Gets or sets the navigation property for the associated product.
        /// </summary>
        public Product? Product { get; set; }
        /// <summary>
        /// Gets or sets the quantity of the product in this cart item.
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// Gets or sets the unit price of the product when it was added to the cart.
        /// </summary>
        public decimal UnitPrice { get; set; }
    }
}