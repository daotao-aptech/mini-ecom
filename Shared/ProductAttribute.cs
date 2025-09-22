namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents an attribute of a product, such as color, size, or weight.
    /// </summary>
    public class ProductAttribute
    {
        /// <summary>
        /// Gets or sets the unique identifier for the product attribute.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the ID of the product this attribute belongs to.
        /// </summary>
        public int ProductId { get; set; }
        /// <summary>
        /// Gets or sets the name of the attribute (e.g., "Color", "Size").
        /// </summary>
        public string AttributeName { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the value of the attribute (e.g., "Red", "Large").
        /// </summary>
        public string AttributeValue { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the navigation property for the associated product.
        /// </summary>
        public Product? Product { get; set; }
    }
}