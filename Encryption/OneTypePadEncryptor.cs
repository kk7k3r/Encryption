using System.Text;

namespace Encryption;

public class OneTypePadEncryptor(string key) : IEncryptor
{
    private readonly string _key = key;

    public string Encrypt(string text)
    {
        var cipher = new StringBuilder();
        if (text.Length != _key.Length)
        {
            throw new ArgumentException($"Text length must be equal to key length: {_key.Length}");
        }

        for (var i = 0; i < text.Length; i++)
        {
            cipher.Append(text[i] ^ _key[i]);
        }

        return cipher.ToString();
    }

    public string Decrypt(string cipherText)
    {
        throw new NotImplementedException();
    }
}