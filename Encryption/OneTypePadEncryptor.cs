namespace Encryption;

public class OneTypePadEncryptor : IEncryptor
{
    public byte[] Encrypt(string text, byte[] key) => PerformByteXor(DataConverter.StringToByteArray(text), key);

    public string Decrypt(byte[] cipherText, byte[] key) => DataConverter.ByteArrayToString(PerformByteXor(cipherText, key));

    private byte[] PerformByteXor(byte[] bytes, byte[] key)
    {
        return bytes.Length != key.Length
            ? throw new ArgumentException(
                $"Bytes length must be equal to key length: keyLength: {bytes.Length}, textLength: {key.Length}")
            : bytes.Select((b, i) => (byte)(b ^ key[i])).ToArray();
    }
}