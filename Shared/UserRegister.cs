using System.ComponentModel.DataAnnotations;

namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents the data required for user registration.
    /// </summary>
    public class UserRegister
    {
        /// <summary>
        /// Gets or sets the email address of the user. This is a required field and must be a valid email format.
        /// </summary>
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the password for the user. This is a required field and must be between 6 and 100 characters long.
        /// </summary>
        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the confirmation password. This must match the Password field.
        /// </summary>
        [Compare("Password", ErrorMessage = "The passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the username of the user.
        /// </summary>
        public string Username { get; set; } = string.Empty;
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