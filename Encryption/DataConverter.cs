using System.Text;
    
namespace Encryption;

public static class DataConverter   
{
    private static readonly Encoding Encoding = Encoding.GetEncoding(1251);

    public static byte[] StringToByteArray(string input)
    {
        return Encoding.GetBytes(input);
    }

    public static string ByteArrayToString(byte[] bytes)
    {
        return Encoding.GetString(bytes);
    }
}