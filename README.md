# infosec-math-2021

[![build](https://github.com/apkuznetsov/infosec-math-2021/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/apkuznetsov/infosec-math-2021/actions/workflows/build.yml?query=branch%3Amain)

Classical cryptography lab suite (2021), ported to the browser:
**Vernam cipher** (one-time pad over a mixed Latin/Cyrillic alphabet) and
**RSA** (canonical key derivation, textbook per-character encoding).

The original submission was two Windows Forms applications on .NET Core 3.1.
They are preserved in the git history (tags `vernam`, `RSA`); the current
mainline is a shared class library plus a Blazor WebAssembly demo.

[README in Russian](README-ru.md)

## Demos

| Cipher | Route | Notes |
|---|---|---|
| Vernam | `/vernam` | random keystream as long as the text, CSPRNG-generated |
| RSA | `/rsa` | primes up to 9973 in the demo UI, e = 65537, d via the extended Euclidean algorithm |

Run the web demo locally (requires the .NET 8 SDK, see `global.json`):

```bash
dotnet build InfoSecMath.sln -c Release
dotnet test tests/InfoSecMath.Core.Tests -c Release
dotnet run --no-launch-profile --project demo/InfoSecMath.Demo
# open http://localhost:5000/vernam and http://localhost:5000/rsa
```

Results can be downloaded as a `.txt` file from either page.

A hosted version runs at <https://apkuznetsov.github.io/infosec-math-2021/> (same build, no install).

## Repository layout

```
src/InfoSecMath.Core/       cipher implementations (VernamCipher.cs, Rsa.cs, Exceptions.cs)
demo/InfoSecMath.Demo/      Blazor WebAssembly UI (browser demo)
tests/InfoSecMath.Core.Tests/   xUnit tests for both ciphers
about/                      original 2021 UI recordings (gifs) and the lab report in markdown
```

## Documentation

- [Vernam cipher lab report (English)](about/vernam.md) — complete translation of the 2021 report,
  including worked examples, cryptanalysis of keystream reuse, and the original source-code appendix.
- [Отчёт по шифру Вернама (рус.)](about/vernam-ru.md) — the original Russian report; base markdown conversion of the 2021 PDF.
- `about/vernam.gif`, `about/rsa.gif` — screen recordings of the original desktop apps.

## Notes

- Both ciphers are educational implementations; do not use them to protect real data.
  In particular, the RSA demo performs naive trial-division primality checks on small inputs.
- The original file-based RSA variant read `in.txt` from the working directory;
  the web port replaced disk I/O with in-page text areas and Blob downloads.

## License

[MIT](LICENSE) © 2021 Andrey Kuznetsov
