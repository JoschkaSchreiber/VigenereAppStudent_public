using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VigenereAppStudent
{
    static class Vigenere
    {
        public static string SanitizeInput(string text)
        {
            if (text == null) return "";
            return text.Replace("ä", "ae").Replace("ö", "oe").Replace("ü", "ue")
                       .Replace("Ä", "Ae").Replace("Ö", "Oe").Replace("Ü", "Ue").Replace("ß", "ss");
        }
        public static String VigenereEncrypt(String inputText, String keyword)
        {
            String outputText = "";
            int keywordLength = keyword.Length;
            int i = 0;

            //null-check
            if (inputText == null) return "Input was null!";

            //Ensure keyword is Lowercase
            keyword = keyword.ToLower();
            //Sanitize
            inputText = SanitizeInput(inputText);

            //Loop over inputText
            foreach (char c in inputText)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    int shift = keyword[i % keywordLength] - 'a';
                    char encryptedChar = (char)(((c - offset + shift) % 26) + offset);
                    outputText += encryptedChar;
                    i++;
                }
                else
                {
                    outputText += c;
                }
            }
            return outputText;
        }
        public static string VigenereDecipher(string inputText, string keyword)
        {
            string outputText = "";
            int keywordLength = keyword.Length;
            int i = 0;

            //Ensure keyword is Lowercase and Sanitized
            keyword = keyword.ToLower();
            keyword = SanitizeInput(keyword);
            //Sanitize
            inputText = SanitizeInput(inputText);

            foreach (char c in inputText)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    int shift = keyword[i % keywordLength] - 'a';
                    char decryptedChar = (char)(((c - offset - shift + 26) % 26) + offset);
                    outputText += decryptedChar;
                    i++;
                }
                else
                {
                    outputText += c;
                }
            }
            return outputText;
        }
        public static int[] GetFrequencyOfCharacters(string inputText)
        {
            int[] frequencies = new int[26];
            for(int i = 0;i < frequencies.Length; i++) frequencies[i] = 0;

            //Sanitize
            inputText = SanitizeInput(inputText);

            foreach(char c in inputText)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    frequencies[(int)c - offset]++;
                }
            }
            return frequencies;
        }
        public static double CalculateIC(string text)
        {
            string filtered = "";
            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    filtered += char.ToUpper(c);
                }
            }

            int N = filtered.Length;
            if (N <= 1)
                return 0;

            // Count number of times a letter appears
            int[] frequencies = new int[26];
            foreach (char c in filtered)
            {
                frequencies[c - 'A']++;
            }

            double numerator = 0;
            foreach (int freq in frequencies)
            {
                numerator += freq * (freq - 1);
            }
            double denominator = N * (N - 1);
            return numerator / denominator;
        }
        public static double AverageICForKeyLength(string text, int k)
        {
            //Edge case
            if (k == 0) return 0;
            //Remove any non characters
            string filteredText = "";
            foreach (char c in text)
            {
                if (Char.IsLetter(c)) filteredText += c;
            }

            String[] textBlocks = new string[k];

            //Generate k textBlocks
            for (int i = 0; i < k; i++)
            {
                for (int j = i; j < filteredText.Length; j += k)
                {
                    textBlocks[i] += filteredText[j];
                }
            }
            //Calculate IC for all blocks, and average them
            double i_c = 0;
            for (int i = 0; i < k; i++)
            {
                i_c += CalculateIC(textBlocks[i]);
            }
            return i_c / k;
        }
    }
}
