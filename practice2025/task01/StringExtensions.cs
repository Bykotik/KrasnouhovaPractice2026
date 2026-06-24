using System;
using System.Linq;

namespace task01
{
    public static class StringExtensions
    {
        public static bool IsPalindrome(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            var filteredChars = input
                .Where(c => !char.IsWhiteSpace(c) && !char.IsPunctuation(c))
                .ToArray();

            if (filteredChars.Length == 0)
            {
                return false;
            }

            var cleanString = new string(filteredChars).ToLower();
            var reversedString = new string(cleanString.Reverse().ToArray());

            return cleanString == reversedString;
        }
    }
}