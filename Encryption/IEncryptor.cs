namespace Encryption;

public interface IEncryptor
{
    public byte[] Encrypt(string text, byte[] key);

    public string Decrypt(byte[] cipherText, byte[] key);
}