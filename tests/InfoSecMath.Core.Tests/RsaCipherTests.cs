using System;
using System.Numerics;
using Xunit;

namespace InfoSecMath.Core.Tests
{
    public class RsaCipherTests
    {
        [Theory]
        [InlineData(1, false)]
        [InlineData(2, true)]
        [InlineData(3, true)]
        [InlineData(4, false)]
        [InlineData(9, false)]
        [InlineData(9967, true)]
        [InlineData(9973, true)]
        public void IsPrime_ChecksBoundaries(long num, bool expected)
        {
            Assert.Equal(expected, RsaCipher.IsPrime(num));
        }

        [Fact]
        public void CreateKeys_UsesCanonicalExponent_AndInverseProperty()
        {
            var keys = RsaCipher.CreateKeys(101, 103);
            Assert.Equal<BigInteger>(RsaCipher.DefaultPublicExponent, keys.E);
            BigInteger phi = 100 * 102;
            Assert.Equal<BigInteger>(1, (keys.E * keys.D) % phi);
        }

        [Fact]
        public void Roundtrip_Cyrillic_SmallPrimes()
        {
            string text = "Привет, Ёлка! RSA 2021.";
            string cipher = RsaCipher.Encrypt(text, 101, 103, out var keys);
            string plain = RsaCipher.Decrypt(cipher.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries), keys.D, keys.N);
            Assert.Equal(text, plain);
        }

        [Fact]
        public void Roundtrip_LargeCodes_WithoutDoublePrecisionLoss()
        {
            // n ~ 9.2e18 > 2^53: naive double parsing would corrupt codes.
            string text = "Шифр RSA/Рса";
            string cipher = RsaCipher.Encrypt(text, 2147483647, 4294967291, out var keys);
            string plain = RsaCipher.Decrypt(cipher.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries), keys.D, keys.N);
            Assert.Equal(text, plain);
        }

        [Fact]
        public void Encrypt_RejectsModulusBelowCharCodes()
        {
            // p=3, q=5 -> n=15: any printable symbol exceeds it.
            Assert.Throws<RsaKeyTooSmallException>(() => RsaCipher.Encrypt("Z", 3, 5, out _));
        }

        [Theory]
        [InlineData(1, 7)]
        [InlineData(4, 7)]
        [InlineData(9, 9)]
        public void CreateKeys_RejectsNonPrime(long p, long q)
        {
            Assert.Throws<NotPrimeException>(() => RsaCipher.CreateKeys(p, q));
        }

        [Theory]
        [InlineData(0, 7)]
        [InlineData(-5, 7)]
        [InlineData(7, 0)]
        public void CreateKeys_RejectsNonPositive(long p, long q)
        {
            Assert.Throws<NotPositiveException>(() => RsaCipher.CreateKeys(p, q));
        }
    }
}
