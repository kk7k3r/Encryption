using System.Security.Cryptography;

namespace Encryption;

public static class KeyManager
{
    private const int MultiplierI = 3;
    private const int MultiplierJ = 5;

    public static byte[] GenerateKey(int length)
    {
        var key = new byte[length];
        RandomNumberGenerator.Fill(key);
        return key;
    }

    public static byte[][] GetGroupKeys(byte[] key, int keyCount = 10)
    {
        var group = new List<byte[]>();
        for (var i = 1; i <= keyCount; i++)
        {
            var groupKey = key.Select((b, j) =>
            {
                var posShift = (byte)(i * MultiplierI + j * MultiplierJ);
                return (byte)(b ^ posShift);
            }).ToArray();
            group.Add(groupKey);
        }

        return group.ToArray();
    }

    public static void SaveGroupKeyInNewFile(byte[][] keys)
    {
        var fileName = $"keys/{DateTime.UtcNow:yyyyMMddHHmmss}.txt";
        var lines = keys
            .Select(b=> string.Join(" ", DataConverter.ByteArrayToHex(b)))
            .ToList();
        File.WriteAllLines(fileName, lines);
    }
}