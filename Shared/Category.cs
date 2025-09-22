namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents a product category in the e-commerce system.
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Gets or sets the unique identifier for the category.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the name of the category.
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the description of the category.
        /// </summary>
        public string Description { get; set; } = string.Empty;
    }
}