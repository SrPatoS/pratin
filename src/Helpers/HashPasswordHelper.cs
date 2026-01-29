using System.Text;
using Isopoh.Cryptography.Argon2;

namespace pratin_backend.Helpers;

public static class HashPasswordHelper
{
    public static string HashPassword(string password)
    {
        return Argon2.Hash(password);
    }
}