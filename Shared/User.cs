namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents a user in the e-commerce system.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the unique identifier for the user.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Gets or sets the username of the user.
        /// </summary>
        public string Username { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the hashed password of the user.
        /// </summary>
        public byte[] PasswordHash { get; set; } = new byte[0];
        /// <summary>
        /// Gets or sets the password salt used for hashing.
        /// </summary>
        public byte[] PasswordSalt { get; set; } = new byte[0];
        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the role of the user (e.g., "Customer", "Admin").
        /// </summary>
        public string Role { get; set; } = "Customer";
        /// <summary>
        /// Gets or sets the address of the user.
        /// </summary>
        public string Address { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the phone number of the user.
        /// </summary>
        public string Phone { get; set; } = string.Empty;
    }
}