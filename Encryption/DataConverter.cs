using System.Text;

namespace Encryption;

public static class DataConverter
{
    private static readonly Encoding Encoding = Encoding.GetEncoding(1251);

    public static byte[] StringToByteArray(string input) => Encoding.GetBytes(input);

    public static string ByteArrayToString(byte[] bytes) => Encoding.GetString(bytes);

    public static string[] ByteArrayToHex(byte[] bytes) =>
        bytes.Select(b => b.ToString("X2"))
            .ToArray();

    public static byte[] HexArrayToByteArray(string[] hex) =>
        hex.Select(x => Convert.ToByte(x, 16))
            .ToArray();
}