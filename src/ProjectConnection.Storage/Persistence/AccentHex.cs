using System.Globalization;

namespace ProjectConnection.Storage.Persistence;

public class AccentHex
{
    public static (byte R, byte G, byte B)? Parse(string? text)
    {
        if (text is null)
            return null;
        
        if (text.Length == 7 && text.StartsWith("#") && uint.TryParse(text.AsSpan(1), NumberStyles.AllowHexSpecifier,
                CultureInfo.InvariantCulture, out var value))
        {
            return ((byte)(value >> 16), (byte)(value >> 8), (byte)value);
        }

        return null;
    }
}
