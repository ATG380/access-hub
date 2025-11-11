namespace AccssesHab.Services.EncryptedService;

public interface IEncryptedService
{
    public string Encrypt(string plainText);
    public string Decrypt(string cipherText);
}