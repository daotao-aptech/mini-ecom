using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents an order placed by a user in the e-commerce system.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Gets or sets the unique identifier for the order.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the ID of the user who placed the order.
        /// </summary>
        public int UserId { get; set; }
        /// <summary>
        /// Gets or sets the navigation property for the user who placed the order.
        /// </summary>
        public User? User { get; set; }
        /// <summary>
        /// Gets or sets the date and time when the order was placed.
        /// </summary>
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        /// <summary>
        /// Gets or sets the total amount of the order.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// Gets or sets the payment method used for the order (e.g., "COD", "BankTransfer").
        /// </summary>
        public string PaymentMethod { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the current status of the order (e.g., "Pending", "Paid", "Shipped", "Completed", "Cancelled").
        /// </summary>
        public string Status { get; set; } = "Pending"; // Pending, Paid, Shipped, Completed, Cancelled
        /// <summary>
        /// Gets or sets the list of items included in the order.
        /// </summary>
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}