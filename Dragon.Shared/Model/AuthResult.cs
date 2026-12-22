using Dragon.Database.Model;

namespace Dragon.Core.Services
{
    /// <summary>
    /// A class for the authentication result message.
    /// </summary>
    public class AuthResult
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public AuthResult(bool isValid, string message, User? user)
        {
            IsValid = isValid;
            Message = message;
            CurrentUser = user;
        }

        /// <summary>
        /// Gets/sets the current user.
        /// </summary>
        public User? CurrentUser { get; set; }

        /// <summary>
        /// Gets/sets if the user is valid.
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Gets/sets the authentication message where the user fails authentication.
        /// </summary>
        public string Message { get; set; }
    }
}
