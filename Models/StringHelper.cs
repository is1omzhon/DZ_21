using System.Linq;

namespace Models.StringHelper;

public static class StringHelper
{
    public static bool IsPalindrome(string text)
    {
        if (string.IsNullOrEmpty(text)) return true;

        int boshQismi = 0;
        int oxirgiQismi = text.Length - 1;

        while (boshQismi < oxirgiQismi)
        {
            char left = char.ToLower(text[boshQismi]);
            char right = char.ToLower(text[oxirgiQismi]);

            if (left != right) return false;

            boshQismi++;
            oxirgiQismi--;
        }
        return true;
    }
    public static string Reverse(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        char[] reversed = new char[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            reversed[i] = text[text.Length - 1 - i];
        }
        return new string(reversed);
    }

    public static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(new[] { ' ', '\t', '\n', '\r' },
                          StringSplitOptions.RemoveEmptyEntries)
                   .Length;
    }
}