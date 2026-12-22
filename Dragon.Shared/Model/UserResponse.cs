using Dragon.Database.Model;

namespace Dragon.API.Model
{
    /// <summary>
    /// A class for the user API response.
    /// </summary>
    public class UserResponse
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public UserResponse() { }               

        /// <summary>
        /// Constructor.
        /// </summary>
        public UserResponse(User user)
        {
            Id = user.Id;
            Email = user.Email;
            Role = user.Role;
        }

        /// <summary>
        /// Gets/sets the user's Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets/sets the user's email.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets/sets the user's role.
        /// </summary>
        public string Role { get; set; } = string.Empty;
    }


}
