namespace Dragon.Database.Model
{
    /// <summary>
    /// A class for users.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public User() { }       

        /// <summary>
        /// Constructor.
        /// </summary>
        public User(string email, string password, string passwordHash, string role = "User")
        {
            Email = email;
            Password = password;
            PasswordHash = passwordHash;
            Role = role;
        }

        /// <summary>
        /// Gets/set the Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets/set the email.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets/set the password.
        /// NOTE, do not save this in production, saving the password for testing purposes only.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets/set the password hash.
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Gets/set the role.
        /// </summary>
        public string Role { get; set; } = "User";

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override string ToString() => $"User: ({Id}, {Email}, {Role})";
    }
}
