namespace Encryption;

public interface IEncryptor
{
    public byte[] Encrypt(string text);

    public string Decrypt(byte[] cipherText);
}