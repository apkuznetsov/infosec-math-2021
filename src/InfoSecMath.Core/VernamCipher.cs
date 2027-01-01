using System;
using System.Security.Cryptography;
using System.Text;

namespace InfoSecMath.Core
{
    /// <summary>
    /// Vernam (one-time-pad over a mixed Latin/Cyrillic alphabet).
    /// Input symbols must belong to the alphabet; the key sequence must be
    /// at least as long as the processed text.
    /// </summary>
    public static class VernamCipher
    {
        private static readonly string ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
            "abcdefghijklmnopqrstuvwxyz" +
            "абвгдеёжзийклмнопрстуфхцчшщъыьэюя ";

        private static int Code(char symbol)
        {
            return ALPHABET.IndexOf(symbol);
        }

        private static int RequireCode(char symbol, string argumentName)
        {
            int code = Code(symbol);
            if (code < 0)
                throw new ArgumentException(
                    $"Symbol U+{(int)symbol:X4} is not in the cipher alphabet", argumentName);
            return code;
        }

        public static string GenerateKeyseq(int textLen)
        {
            if (textLen < 0)
                throw new ArgumentOutOfRangeException(nameof(textLen));

            StringBuilder sb = new StringBuilder(textLen);

            // CSPRNG instead of System.Random: the key sequence must be unpredictable.
            int len = ALPHABET.Length;
            for (int i = 0; i < textLen; i++)
            {
                sb.Append(ALPHABET[RandomNumberGenerator.GetInt32(len)]);
            }

            return sb.ToString();
        }

        public static string Encrypt(string text, string keyseq)
        {
            RequireKeyLength(text, keyseq);

            StringBuilder sb = new StringBuilder(text.Length);

            int mod = ALPHABET.Length;
            for (int i = 0; i < text.Length; i++)
            {
                int idx = (RequireCode(text[i], nameof(text)) + RequireCode(keyseq[i], nameof(keyseq))) % mod;
                sb.Append(ALPHABET[idx]);
            }

            return sb.ToString();
        }

        public static string Decrypt(string text, string keyseq)
        {
            RequireKeyLength(text, keyseq);

            StringBuilder sb = new StringBuilder(text.Length);

            int mod = ALPHABET.Length;
            for (int i = 0; i < text.Length; i++)
            {
                int idx = (RequireCode(text[i], nameof(text)) - RequireCode(keyseq[i], nameof(keyseq))) % mod;
                idx = idx < 0 ? mod + idx : idx % mod;
                sb.Append(ALPHABET[idx]);
            }

            return sb.ToString();
        }

        private static void RequireKeyLength(string text, string keyseq)
        {
            if (keyseq == null)
                throw new ArgumentNullException(nameof(keyseq));
            if (keyseq.Length < text.Length)
                throw new ArgumentException("Key sequence is shorter than the text", nameof(keyseq));
        }
    }
}
