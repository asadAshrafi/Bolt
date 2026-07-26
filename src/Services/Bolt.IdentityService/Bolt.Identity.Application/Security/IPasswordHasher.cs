namespace Bolt.Identity.Application.Security
{
    public interface IPasswordHasher
    {
        string Hash(string password);

        /// Returns true if valid. Out param signals if the stored hash
        /// should be upgraded (e.g. after a hashing algorithm/iteration change).
        bool Verify(string hashedPassword, string providedPassword, out bool needsRehash);
    }
}
