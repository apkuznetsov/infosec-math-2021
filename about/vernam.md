# The Vernam Cipher — Lab Report (2021)

> Russian original: [vernam-ru.md](vernam-ru.md).
> Translated in full on 2027-01-02 (translation v1) from the 2021 lab report originally
> distributed as `about/vernam.pdf` (8 pages, converted with `pdftotext -layout`); the
> binary has been removed from the repository. Where the source itself contained typos
> or inconsistencies, the translation preserves the intent and the doubtful spots are
> listed at the end.

## Contents

1. [Problem statement](#1-problem-statement)
2. [The Vernam cipher](#2-the-vernam-cipher)
   - 2.1 [Encryption and decryption](#21-encryption-and-decryption)
   - 2.2 [Perfectly and computationally secure ciphers](#22-perfectly-and-computationally-secure-ciphers)
   - 2.3 [Cryptanalysis](#23-cryptanalysis)
   - 2.4 [Strengths and weaknesses](#24-strengths-and-weaknesses)
3. [Implementation](#3-implementation)
- [Appendix A. Algorithm source code](#appendix-a-algorithm-source-code)
- [References](#references)

## 1. Problem statement

Topic: methods of software implementation of symmetric cryptographic data protection.

Goals: introduce the notion of cryptographic information protection; review the classification of methods of cryptographic transformation; study symmetric encryption methods.

Assignment: build a program that encrypts and decrypts the entered text data according to the chosen variant. Variant no. 39 was chosen for this report: the Vernam cipher.

## 2. The Vernam cipher

The Vernam cipher, also known as the one-time pad, was invented in 1917 by Gilbert Vernam at AT&T. It is an example of a system that provides perfect cryptographic secrecy while remaining one of the simplest cryptosystems [1].

A one-time pad is a long, non-repeating sequence of key symbols that are randomly distributed.

For every message, Vernam took a key sequence (a keystream) of the same length — a sequence of zeros and ones — added each of its bits to the corresponding bit of the message, and sent the result to the recipient [2].

### 2.1. Encryption and decryption

Both encryption and decryption use a key sequence, which must be a uniformly distributed random sequence. A uniformly distributed sequence is one in which every symbol occurs with equal probability.

Let us number the letters of the Russian alphabet; Table 1 shows this numbering.

**Table 1 — Numbering of the Russian alphabet**

| А | Б | В | Г | Д | Е | Ё | Ж | З | И | Й | К | Л | М | Н | О |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 00 | 01 | 02 | 03 | 04 | 05 | 06 | 07 | 08 | 09 | 10 | 11 | 12 | 13 | 14 | 15 |

| П | Р | С | Т | У | Ф | Х | Ц | Ч | Ш | Щ | Ъ | Ы | Ь | Э | Ю | Я |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 16 | 17 | 18 | 19 | 20 | 21 | 22 | 23 | 24 | 25 | 26 | 27 | 28 | 29 | 30 | 31 | 32 |

Table 2 shows an encryption example. The first row is the plaintext, the second — the key sequence, the third — the ciphertext.

Let us compute the code of the first ciphertext letter. Let the code be K: (K(Р) + K(М)) mod 33 = (17 + 13) mod 33 = -3, where “33” is the size of the chosen alphabet.

**Table 2 — Encryption example**

| Р | У | С | С | К | И | Й | А | Л | Ф | А | В | И | Т |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| М | Ы | Г | Д | Ш | Н | Ё | М | М | Э | Й | М | А | Э |
| Э | О | Ф | Х | Г | Ц | П | М | Ш | С | Й | О | И | П |

To decrypt, subtract the key letter code from the ciphertext letter code: (K(М) - K(Э)) mod 33 = (13 - 30) mod 33 = 17. Table 3 shows the decryption of the ciphertext obtained in Table 2.

**Table 3 — Decryption example**

| М | Ы | Г | Д | Ш | Н | Ё | М | М | Э | Й | М | А | Э |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Э | О | Ф | Х | Г | Ц | П | М | Ш | С | Й | О | И | П |
| Р | У | С | С | К | И | Й | А | Л | Ф | А | В | И | Т |

### 2.2. Perfectly and computationally secure ciphers

A perfectly secure cipher is one that cannot be broken either theoretically or practically. An attacker may try a brute-force search, but even after enumerating every possible key sequence they still cannot tell whether the recovered message is the right one.

The Vernam cipher is perfectly secure because the only thing we know about it is the length of the ciphertext. Many phrases share the same length; off the top of one's head, one can name Russian words of the same length: диск, яхта, торт, порт (“disc”, “yacht”, “cake”, “port”) and many more.

### 2.3. Cryptanalysis

Consider the case in which the Vernam cipher can be broken. Reuse the same keystream twice. Call the keystream Г and encrypt two different messages — А and Б — with it, obtaining two ciphertexts Ш1 and Ш2.

If the resulting ciphertexts are added modulo the alphabet, the keystream cancels out: Г is added to itself, and every bit becomes 0: 0 ⊕ 0 = 0, 1 ⊕ 1 = 0. Table 4 shows this Vernam-cipher break example.

**Table 4 — Break example**

| А | 0 | 1 | 1 | 1 |
|---|---|---|---|---|
| Г | 0 | 1 | 1 | 0 |
| Б | 1 | 1 | 0 | 1 |
| Г | 0 | 1 | 1 | 0 |
| А⊕К⊕Б⊕К = А⊕Б | 1 | 0 | 1 | 0 |

Once the expression А ⊕ Б is obtained, a brute-force attack applies: we guess А. If the guess is correct, the real А and the guessed А annihilate each other, and the plaintext message Б appears. If a meaningful Б emerges — the cipher is broken.

### 2.4. Strengths and weaknesses

Strengths:

- the encryption process is simple;
- if the keystream length equals the text length, the cipher is unbreakable.

Weaknesses:

- the cipher is pointless when a protected transmission channel is already available (there is nothing to encrypt);
- loss of even a single bit may yield a different message.

## 3. Implementation

Figure 1 is a screenshot of the developed program that encrypts a message with the Vernam algorithm.

![Figure 1 — Program screenshot](vernam.gif)

Type the plaintext into the input window. Pressing the “Encrypt” button makes the program generate a random character sequence — the key sequence — and encrypt the plaintext with it. Pressing the “Decrypt” button decrypts the ciphertext.

The program source is available in the public repository at https://github.com/apkuznetsov/infosec-math-2021. Appendix A lists the C# code of the encryption algorithm (class VernamCipher).

## Appendix A. Algorithm source code

```csharp
using System;
using System.Text;

namespace Vernam
{
    public static class VernamCipher
    {
        private static readonly string ALPHABET = " ,!" +
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
            "абвгдеёжзийклмнопрстуфхцчшщъыьэюя ";

        private static int Code(char symbol)
        {
            return ALPHABET.IndexOf(symbol);
        }

        public static string GenerateKeyseq(int textLen)
        {
            StringBuilder sb = new StringBuilder(textLen);

            Random random = new Random();
            int len = ALPHABET.Length;
            int idx;
            for (int i = 0; i < textLen; i++)
            {
                idx = random.Next(len);
                sb.Append(ALPHABET[idx]);
            }

            return sb.ToString();
        }

        public static string Encrypt(string text, string keyseq)
        {
            StringBuilder sb = new StringBuilder(text.Length);

            int mod = ALPHABET.Length;
            int idx;
            for (int i = 0; i < text.Length; i++)
            {
                idx = (Code(text[i]) + Code(keyseq[i])) % mod;
                sb.Append(ALPHABET[idx]);
            }

            return sb.ToString();
        }

        public static string Decrypt(string text, string keyseq)
        {
            StringBuilder sb = new StringBuilder(text.Length);

            int mod = ALPHABET.Length;
            int idx;
            for (int i = 0; i < text.Length; i++)
            {
                idx = (Code(text[i]) - Code(keyseq[i])) % mod;
                idx = idx < 0 ? mod + idx : idx % mod;
                sb.Append(ALPHABET[idx]);
            }

            return sb.ToString();
        }
    }
}
```

## References

1. Fomichev V. M., *Discrete Mathematics and Cryptology: A Course of Lectures*, ed. N. D. Podufalov. Moscow: Dialog-MIFI, 2013, pp. 239–246, 397 pp., ISBN 978-5-86404-185-7.
2. Lecture 5. The Vernam Cipher. URL: https://stepik.org/lesson/288961/step/1 (accessed 2021-04-05).

---

## Doubtful spots in the source (kept as-is)

1. §2.1: “(17 + 13) mod 33 = **-3**” is an arithmetic typo in the source; the correct remainder is 30 (letter “Э”, which is exactly what Table 2 shows). The source text is preserved rather than silently fixed.
2. §2.1/§2.3 wording glitches in the Russian original (“шифротекст” for the genitive, “расшифруется” for “расшифровывается”); the translation renders the intended meaning.
3. §2.3/Table 4: the keystream is called “Г” in prose but “К” in the row label “А⊕К⊕Б⊕К” — the notation is inconsistent in the source.
4. Table 1 was flattened by PDF extraction (the index row and the letter “Я” drifted); the 00–32 pairing was restored from the canonical Russian letter order, consistent with the examples in §2.1 (М = 13, Э = 30).
5. Appendix A: the alphabet in the report listing (punctuation + Cyrillic only) differs from the final repository code (Latin + Cyrillic, no punctuation; see the history of `src/InfoSecMath.Core/VernamCipher.cs`) — the report reflects the 2021 state; the difference is kept deliberately.
6. Figure 1 is a raster screenshot in the PDF; the repository gif (`about/vernam.gif`) has been substituted in this markdown.
7. PDF page headers/numbers (2…9) were not carried into the conversion.
8. §2.1: the decryption example lists the difference in the wrong order — “(K(М) - K(Э)) mod 33 = (13 - 30) mod 33 = 17”: that order yields 16, while 17 comes from “K(Э) - K(М)”, which is exactly the rule stated in the same paragraph and the letters shown in Table 3. The source notation is preserved.
9. §2.1: the source prose starts with “Для шифрования…” (“for encryption…”) while the example is the decryption step (Table 3); this translation reads “To decrypt” accordingly.
