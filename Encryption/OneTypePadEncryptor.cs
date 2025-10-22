using System.Text;

namespace Encryption;

public class OneTypePadEncryptor(byte[] key) : IEncryptor
{
    private readonly byte[] _key = key;

    public byte[] Encrypt(string text)
    {
        var textBytes = DataConverter.StringToByteArray(text);
        var cipher = new List<byte>();
        if (textBytes.Length != _key.Length)
        {
            throw new ArgumentException($"Text length must be equal to key length: {_key.Length}");
        }

        for (var i = 0; i < textBytes.Length; i++)
        {
            cipher.Add((byte)(textBytes[i] ^ _key[i]));
        }

        return cipher.ToArray();
    }

    public string Decrypt(byte[] cipherText)
    {
        throw new NotImplementedException();
    }
}