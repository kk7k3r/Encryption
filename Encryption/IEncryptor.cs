namespace Encryption;

public interface IEncryptor
{
    public string Encrypt(string text);

    public string Decrypt(string cipherText);
}