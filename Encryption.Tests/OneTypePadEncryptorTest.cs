using System.Text;
using NUnit.Framework;

namespace Encryption.Tests;

[TestFixture]
public class OneTypePadEncryptorTest
{
    private readonly OneTypePadEncryptor _encryptor = new();

    [OneTimeSetUp]
    public void SetUp()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    [Test]
    public void ShtirlicTaskEncryptTest()
    {
        var text = "Штирлиц - Вы Герой!!";
        var byteKey =
            DataConverter.HexArrayToByteArray("05 0C 17 7F 0E 4E 37 D2 94 10 09 2E 22 57 FF C8 0B B2 70 54");
        var hexCipher = DataConverter.ByteArrayToHex(_encryptor.Encrypt(text, byteKey));
        Assert.That(hexCipher, Is.EqualTo("DD FE FF 8F E5 A6 C1 F2 B9 30 CB D5 02 94 1A 38 E5 5B 51 75"));
    }

    [Test]
    public void ShtirlicTaskDecryptTest()
    {
        var cipher =
            DataConverter.HexArrayToByteArray("DD FE FF 8F E5 A6 C1 F2 B9 30 CB D5 02 94 1A 38 E5 5B 51 75");
        var byteKey =
            DataConverter.HexArrayToByteArray("05 0C 17 7F 0E 4E 37 D2 94 10 09 2E 22 55 F4 D3 07 BB BC 54");
        Assert.That(_encryptor.Decrypt(cipher, byteKey), Is.EqualTo("Штирлиц - Вы Болван!"));
    }

    [Test]
    public void EncryptDecryptTest()
    {
        var text = "Привет, мир!";
        var byteKey = DataConverter.HexArrayToByteArray("05 0C 17 7F 0E 4E 37 D2 94 10 09 2E");
        var cipher = _encryptor.Encrypt(text, byteKey);
        var result = _encryptor.Decrypt(cipher, byteKey);
        Assert.That(result, Is.EqualTo(text));
    }
}
