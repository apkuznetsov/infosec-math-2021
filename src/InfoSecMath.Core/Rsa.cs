using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace InfoSecMath.Core
{
    /// <summary>
    /// Textbook RSA over a char-code alphabet (UTF-16 code units).
    /// Canonical key derivation: e = 65537 (or the next larger odd coprime),
    /// d = modular inverse of e modulo (p-1)(q-1) via extended Euclid.
    /// </summary>
    public static class RsaCipher
    {
        public const long DefaultPublicExponent = 65537;

        public readonly struct RsaKeyPair
        {
            public RsaKeyPair(BigInteger e, BigInteger d, BigInteger n)
            {
                E = e;
                D = d;
                N = n;
            }

            public BigInteger E { get; }
            public BigInteger D { get; }
            public BigInteger N { get; }
        }

        /// <summary>Validates p and q, derives e, d, n. Throws on non-positive or non-prime inputs.</summary>
        public static RsaKeyPair CreateKeys(BigInteger p, BigInteger q)
        {
            if (p <= 0 || q <= 0)
                throw new NotPositiveException();
            if (!IsPrime(p) || !IsPrime(q))
                throw new NotPrimeException();

            BigInteger n = p * q;
            BigInteger phi = (p - 1) * (q - 1);
            BigInteger e = ChoosePublicExponent(phi);
            BigInteger d = ModInverse(e, phi);
            return new RsaKeyPair(e, d, n);
        }

        /// <summary>Encrypts char by char; one code per line. Requires n greater than every char code.</summary>
        public static string Encrypt(string text, BigInteger e, BigInteger n)
        {
            if (e <= 0 || n <= 0)
                throw new NotPositiveException();
            RequireModulusAboveText(text, n);

            StringBuilder cipher = new StringBuilder();
            foreach (char symbol in text)
            {
                BigInteger code = BigInteger.ModPow(symbol, e, n);
                cipher.Append(code.ToString()).Append(Environment.NewLine);
            }

            return cipher.ToString();
        }

        /// <summary>Decrypts a newline-separated list of codes back to text.</summary>
        public static string Decrypt(IEnumerable<string> cipherLines, BigInteger d, BigInteger n)
        {
            if (d <= 0 || n <= 0)
                throw new NotPositiveException();

            StringBuilder plain = new StringBuilder();
            foreach (string line in cipherLines)
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0)
                    continue;
                // BigInteger.Parse: no double round-trip precision loss.
                BigInteger code = BigInteger.Parse(trimmed, System.Globalization.CultureInfo.InvariantCulture);
                BigInteger utfCodeChar = BigInteger.ModPow(code, d, n);
                plain.Append(Convert.ToChar((int)utfCodeChar));
            }

            return plain.ToString();
        }

        /// <summary>Convenience: validate keys, derive them and encrypt in one call.</summary>
        public static string Encrypt(string text, BigInteger p, BigInteger q, out RsaKeyPair keys)
        {
            keys = CreateKeys(p, q);
            return Encrypt(text, keys.E, keys.N);
        }

        /// <summary>Trial division primality test; inputs are bounded by the demo key-size limit.</summary>
        public static bool IsPrime(BigInteger num)
        {
            if (num < 2)
                return false;
            if (num % 2 == 0)
                return num == 2;
            for (BigInteger i = 3; i * i <= num; i += 2)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        private static BigInteger ChoosePublicExponent(BigInteger phi)
        {
            BigInteger e = DefaultPublicExponent;
            // 65537 is prime, so it only fails when phi is a multiple of it.
            while (Gcd(e, phi) != 1)
                e += 2;
            return e;
        }

        private static BigInteger Gcd(BigInteger a, BigInteger b)
        {
            while (b != 0)
            {
                BigInteger t = a % b;
                a = b;
                b = t;
            }

            return BigInteger.Abs(a);
        }

        /// <summary>Extended Euclid inverse of e modulo phi (phi must be positive, gcd = 1).</summary>
        private static BigInteger ModInverse(BigInteger e, BigInteger phi)
        {
            BigInteger oldR = e, r = phi;
            BigInteger oldS = 1, s = 0;
            while (r != 0)
            {
                BigInteger quotient = oldR / r;
                (oldR, r) = (r, oldR - quotient * r);
                (oldS, s) = (s, oldS - quotient * s);
            }

            if (oldR != 1)
                throw new ArgumentException("Public exponent is not coprime with phi(n)", nameof(e));

            BigInteger inverse = oldS % phi;
            return inverse < 0 ? inverse + phi : inverse;
        }

        private static void RequireModulusAboveText(string text, BigInteger n)
        {
            if (text.Length == 0)
                return;
            int maxCode = 0;
            foreach (char symbol in text)
            {
                if (symbol > maxCode)
                    maxCode = symbol;
            }

            if (n <= maxCode)
                throw new RsaKeyTooSmallException(
                    $"Modulus n = {n} cannot encode char codes up to {maxCode}: choose larger primes");
        }
    }
}
