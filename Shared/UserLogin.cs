using System.ComponentModel.DataAnnotations;

namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents the data required for user login.
    /// </summary>
    public class UserLogin
    {
        /// <summary>
        /// Gets or sets the email address of the user. This is a required field and must be a valid email format.
        /// </summary>
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Gets or sets the password for the user. This is a required field.
        /// </summary>
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}