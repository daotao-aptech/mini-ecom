namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents a best-selling product for reporting.
    /// </summary>
    public class BestSellingProduct
    {
        /// <summary>
        /// Gets or sets the ID of the product.
        /// </summary>
        public int ProductId { get; set; }
        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        public string ProductName { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the total quantity of the product sold.
        /// </summary>
        public int TotalQuantitySold { get; set; }
    }
}