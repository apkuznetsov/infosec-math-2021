using System;
using Xunit;

namespace InfoSecMath.Core.Tests
{
    public class VernamCipherTests
    {
        [Theory]
        [InlineData("Hello World")]
        [InlineData("Привет Мир")]
        [InlineData("АБВГД abcde")]
        [InlineData("Ёлка ЁЖик")]
        public void Roundtrip_ReturnsOriginalText(string text)
        {
            string key = VernamCipher.GenerateKeyseq(text.Length);
            string cipher = VernamCipher.Encrypt(text, key);
            Assert.Equal(text, VernamCipher.Decrypt(cipher, key));
        }

        [Fact]
        public void Encrypt_KnownVector_Latin()
        {
            // Alphabet order: A=0, B=1 => (0+1) mod 119 -> "B"
            Assert.Equal("B", VernamCipher.Encrypt("A", "B"));
        }

        [Fact]
        public void Encrypt_KnownVector_CyrillicWrap()
        {
            // "Я"=58, "Б"=27 => 85 -> lowercase Cyrillic "а"
            Assert.Equal("а", VernamCipher.Encrypt("Я", "Б"));
        }

        [Theory]
        [InlineData("1")]
        [InlineData("hello!")]
        [InlineData("a b\nc")]
        public void Encrypt_RejectsSymbolsOutsideAlphabet(string text)
        {
            Assert.Throws<ArgumentException>(() =>
                VernamCipher.Encrypt(text, VernamCipher.GenerateKeyseq(text.Length)));
        }

        [Fact]
        public void Encrypt_RejectsShortKey()
        {
            Assert.Throws<ArgumentException>(() => VernamCipher.Encrypt("abc", "ab"));
        }

        [Fact]
        public void Decrypt_RejectsShortKey()
        {
            Assert.Throws<ArgumentException>(() => VernamCipher.Decrypt("abc", "ab"));
        }

        [Fact]
        public void GenerateKeyseq_HasRequestedLengthAndAlphabetSymbols()
        {
            string key = VernamCipher.GenerateKeyseq(200);
            Assert.Equal(200, key.Length);
            foreach (char symbol in key)
                Assert.True(symbol < 128 || char.IsLetter(symbol));
        }
    }
}
