using Dragon.Core.Helpers;
using Dragon.Database.Model;
using Dragon.Database.Repository;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Dragon.Core.Services
{
    /// <summary>
    /// A class for the authentication service.
    /// </summary>
    public class AuthService
    {
        private readonly UserRepository _dbUser;
        private readonly SymmetricSecurityKey _signingKey;

        /// <summary>
        /// Constructor.
        /// </summary>
        public AuthService(UserRepository repoUser, SymmetricSecurityKey signingKey)
        {
            _dbUser = repoUser;
            _signingKey = signingKey;
        }

        /// <summary>
        /// Checks if the user exists in the database.
        /// </summary>
        /// <param name="email">The user's email to check.</param>
        /// <returns>An authentication message with True if user is valid.</returns>
        public async Task<AuthResult> IsValidUserAsync(string email, string password)
        {
            User? user = await _dbUser.GetUserByEmailAsync(email);

            bool isUserValid = user != null;
            bool isPasswordValid = false;
            string message = isUserValid ? "VALID" : "Invalid user.";

            if (user != null)
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                message = isPasswordValid ? "VALID" : "Invalid password.";
            }

            return new AuthResult(isUserValid && isPasswordValid, message, user);
        }

        /// <summary>
        /// Creates a JWT token.
        /// </summary>
        public string CreateJwtToken(User user)
        {
            SigningCredentials header = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);
            Claim[] payload = [
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
            ];
            JwtSecurityToken signature = new JwtSecurityToken(signingCredentials: header, claims: payload, expires: DateTime.UtcNow.AddHours(2));

            return new JwtSecurityTokenHandler().WriteToken(signature); ;
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="email">The new user's email.</param>
        /// <param name="password">The new user's password.</param>
        /// <param name="role">Optional role to assign.</param>
        /// <returns>The new user if applicable, otherwise null.</returns>
        public async Task<AuthResult> RegisterUserAsync(string email, string password, string role = "User")
        {
            User? existingUser = await _dbUser.GetUserByEmailAsync(email);
            if (existingUser != null)
            {
                return new AuthResult(false, "This email is already registered.", null);
            }

            string hash = Encryption.CreatePasswordHash(password);
            User newUser = new User(email, password, hash);
            newUser.Id = await _dbUser.CreateUserAsync(newUser);

            return new AuthResult(true, "VALID", newUser);
        }

        /// <summary>
        /// Deletes the user (by id).
        /// </summary>
        /// <param name="id">The user's id to delete.</param>
        /// <returns>The auth result indicating if it worked.</returns>
        public async Task<AuthResult> DeleteUserAsync(int id)
        {
            int deleteUsers = await _dbUser.DeleteUserAsync(id);

            if (deleteUsers == 0)
            {
                return new AuthResult(false, $"User ({id}) not found.", null);
            }

            return new AuthResult(true, $"User ({id}) deleted.", null);
        }
    }
}
