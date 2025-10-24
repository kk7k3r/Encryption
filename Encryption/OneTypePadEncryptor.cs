namespace Encryption;

public class OneTypePadEncryptor(byte[] key) : IEncryptor
{
    public byte[] Encrypt(string text) => PerformByteXor(DataConverter.StringToByteArray(text));

    public string Decrypt(byte[] cipherText) => DataConverter.ByteArrayToString(PerformByteXor(cipherText));

    private byte[] PerformByteXor(byte[] bytes)
    {
        return bytes.Length != key.Length
            ? throw new ArgumentException($"Bytes length must be equal to key length: keyLength: {bytes.Length}, textLength: {key.Length}")
            : bytes.Select((b, i) => (byte)(b ^ key[i])).ToArray();
    }
}