using System.Security.Cryptography;

namespace AccssesHab.Services;

public class PasswordHasherService: IPasswordHasher
{
    private const int SaltSize = 16; // 128 бит
    private const int HashSize = 20; // 160 бит
    private const int Iterations = 10000;
    private readonly HashAlgorithmName AlgorithmName = HashAlgorithmName.SHA256;
    
    public string HashPassword(string password)
    {
        byte[] salt = new byte[SaltSize];
        RandomNumberGenerator.Fill(salt);
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, AlgorithmName);
        byte[] hash = pbkdf2.GetBytes(HashSize);
        return $"{Iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string password, string storedHash)
    {
        var splitted = storedHash.Split(':');
        if (splitted.Length != 3)
            throw new FormatException("Неверный формат сохранённого хеша");

        int iterations = int.Parse(splitted[0]);
        byte[] salt = Convert.FromBase64String(splitted[1]);
        byte[] storedHashBytes = Convert.FromBase64String(splitted[2]);

        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, AlgorithmName);
        byte[] computedHash = pbkdf2.GetBytes(storedHashBytes.Length);

        for (int i = 0; i < storedHashBytes.Length; i++)
        {
            if (computedHash[i] != storedHashBytes[i])
                return false;
        }
        return true;
    }
}