using System.Text;
using Encryption;

class Program
{
    public static void Main()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var text = "Штирлиц – Вы Герой!!";
        var hexKey = "05 0C 17 7F 0E 4E 37 D2 94 10 09 2E 22 57 FF C8 0B B2 70 54";
        var byteKey = hexKey.Split(" ").Select(x => Convert.ToByte(x, 16)).ToArray();
        var encryptor1 = new OneTypePadEncryptor(byteKey);
        var cipher = encryptor1.Encrypt(text);
        var hexCipher = string.Join(" ", cipher.Select(b => b.ToString("X2")));
        Console.WriteLine(hexCipher);

        var byteKey2 = "05 0C 17 7F 0E 4E 37 D2 94 10 09 2E 22 55 F4 D3 07 BB BC 54".Split(" ")
            .Select(x => Convert.ToByte(x, 16)).ToArray();
        var encryptor2 = new OneTypePadEncryptor(byteKey2);
        Console.WriteLine(encryptor2.Decrypt(cipher));
        var key = KeyManager.GenerateKey(text.Length);
        Console.WriteLine(string.Join(" ", key.Select(b => b.ToString("X2")).ToArray()));
    }
}