namespace Dragon.Core.Helpers
{
    /// <summary>
    /// A static class to for encrypting passwords.
    /// </summary>
    public static class Encryption
    {
        /// <summary>
        /// Create a password hash.
        /// </summary>
        /// <param name="password">The raw password.</param>
        /// <returns>A hash of the password.</returns>
        public static string CreatePasswordHash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Validates the password against the hash.
        /// </summary>
        /// <param name="password">The raw password.</param>
        /// <param name="hash">The hash to check.</param>
        /// <returns>True if the hash matches the password.</returns>
        public static bool IsPasswordValid(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

    }
}
