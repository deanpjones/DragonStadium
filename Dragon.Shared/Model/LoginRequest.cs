namespace Dragon.API.Model
{
    /// <summary>
    /// A class for login requests.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Gets/sets the email.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets/sets the password.
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}
