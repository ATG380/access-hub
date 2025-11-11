using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AccssesHab.Services.EncryptedService;

public class AESEncryptedService: IEncryptedService
{
    private readonly string m_Key;


    public AESEncryptedService()
    {
        m_Key = Environment.GetEnvironmentVariable("AES_ENCRYPTION_KEY") 
                ?? throw new Exception("AES_ENCRYPTION_KEY не найден в .env файле");
    }
    
    
    
    public string Encrypt(string plainText)
    {
        using (var aes = Aes.Create())
        {
            aes.Key = GetAesKey(m_Key);
            aes.GenerateIV();
            using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
            {
                using var ms = new MemoryStream();
                // Сначала записываем IV в поток
                ms.Write(aes.IV, 0, aes.IV.Length);
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                using (var sw = new StreamWriter(cs))
                {
                    sw.Write(plainText);
                }
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    public string Decrypt(string cipherText)
    {
        byte[] fullCipher = Convert.FromBase64String(cipherText);
        using (var aes = Aes.Create())
        {
            aes.Key = GetAesKey(m_Key);  // Размер IV равен 16 байтам (при AES)
            byte[] iv = new byte[aes.BlockSize / 8];
            byte[] cipher = new byte[fullCipher.Length - iv.Length];
            Array.Copy(fullCipher, iv, iv.Length);
            Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);
            aes.IV = iv;
            using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
            {
                using var ms = new MemoryStream(cipher);
                using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using var sr = new StreamReader(cs);
                return sr.ReadToEnd();
            }
        }
    }

    // Преобразуем ключ в 32-байтовый хэш для AES-256
    private byte[] GetAesKey(string key)
    {
        using (var sha256 = SHA256.Create())
        {
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
        }
    }
}