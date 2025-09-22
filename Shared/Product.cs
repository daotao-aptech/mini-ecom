using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents a product in the e-commerce system.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Gets or sets the unique identifier for the product.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the description of the product.
        /// </summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the price of the product.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        /// <summary>
        /// Gets or sets the current stock quantity of the product.
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// Gets or sets the foreign key for the product's category.
        /// </summary>
        public int CategoryId { get; set; }
        /// <summary>
        /// Gets or sets the navigation property for the product's category.
        /// </summary>
        public Category? Category { get; set; }
        /// <summary>
        /// Gets or sets the date and time when the product was created.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>
        /// Gets or sets the list of attributes associated with the product.
        /// </summary>
        public List<ProductAttribute>? ProductAttributes { get; set; }
    }
}
