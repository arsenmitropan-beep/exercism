using System;
using System.Text;

public static class RotationalCipher
{
    private const int AlphabetSize = 26;

    public static string Rotate(string text, int shiftKey)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        int normalizedKey = ((shiftKey % AlphabetSize) + AlphabetSize) % AlphabetSize;
        var result = new StringBuilder(text.Length);

        foreach (char ch in text)
        {
            if (ch >= 'a' && ch <= 'z')
            {
                result.Append((char)('a' + (ch - 'a' + normalizedKey) % AlphabetSize));
            }
            else if (ch >= 'A' && ch <= 'Z')
            {
                result.Append((char)('A' + (ch - 'A' + normalizedKey) % AlphabetSize));
            }
            else
            {
                result.Append(ch);
            }
        }

        return result.ToString();
    }
}