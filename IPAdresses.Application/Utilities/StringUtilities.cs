using System;

namespace IPAdresses.Application.Utilities
{
    public class StringUtilities
    {
        public static string GetReducedString(string text,int boundary)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            return text.Substring(0, Math.Min
                (text.Length, boundary));
        }
    }
}
