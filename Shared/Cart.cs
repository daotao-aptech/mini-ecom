using System.Collections.Generic;

namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents a shopping cart for a user.
    /// </summary>
    public class Cart
    {
        /// <summary>
        /// Gets or sets the unique identifier for the cart.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the ID of the user who owns this cart.
        /// </summary>
        public int UserId { get; set; }
        /// <summary>
        /// Gets or sets the navigation property for the user who owns this cart.
        /// </summary>
        public User? User { get; set; }
        /// <summary>
        /// Gets or sets the list of items in the cart.
        /// </summary>
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}