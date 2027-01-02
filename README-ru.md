# infosec-math-2021

[![build](https://github.com/apkuznetsov/infosec-math-2021/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/apkuznetsov/infosec-math-2021/actions/workflows/build.yml?query=branch%3Amain)

Учебный комплекс лабораторных работ по классической криптографии (2021), портированный в браузер:
**шифр Вернама** (одноразовый блокнот на смешанном алфавите — латиница и кириллица) и
**RSA** (канонический вывод ключей, побуквенная учебная реализация).

Первоначальная сдача — два приложения Windows Forms на .NET Core 3.1 — сохранена в истории git
(теги `vernam`, `RSA`); актуальная основная линия — общая библиотека классов и Blazor WebAssembly-демо.

[README in English](README.md)

## Демо

| Шифр | Маршрут | Примечание |
|---|---|---|
| Вернам | `/vernam` | случайная гамма длиной с текст, CSPRNG |
| RSA | `/rsa` | простые до 9973 в демо-интерфейсе, e = 65537, d — через расширенный алгоритм Евклида |

Локальный запуск веб-демо (нужен .NET 8 SDK, см. `global.json`):

```bash
dotnet build InfoSecMath.sln -c Release
dotnet test tests/InfoSecMath.Core.Tests -c Release
dotnet run --no-launch-profile --project demo/InfoSecMath.Demo
# открыть http://localhost:5000/vernam и http://localhost:5000/rsa
```

Результат можно скачать файлом `.txt` на обеих страницах.

Хостинг-версия работает по адресу <https://apkuznetsov.github.io/infosec-math-2021/> (та же сборка, без установки).

## Структура репозитория

```
src/InfoSecMath.Core/       реализации шифров (VernamCipher.cs, Rsa.cs, Exceptions.cs)
demo/InfoSecMath.Demo/      интерфейс Blazor WebAssembly (браузерное демо)
tests/InfoSecMath.Core.Tests/   xUnit-тесты для обоих шифров
about/                      записи экрана исходного интерфейса (gif, 2021) и отчёт в markdown
```

## Документация

- [Отчёт по шифру Вернама (рус.)](about/vernam-ru.md) — язык оригинала; базовая версия (конверсия из PDF, 2021).
- [Vernam cipher lab report (English)](about/vernam.md) — полный перевод отчёта 2021 года:
  разбор примеров, криптоанализ при повторном использовании гаммы, приложение с кодом.
- `about/vernam.gif`, `about/rsa.gif` — записи экрана оригинальных настольных приложений.

## Примечания

- Обе реализации — учебные; не используйте их для защиты реальных данных.
  В частности, демо-RSA проверяет простоту чисел перебором делителей на малых входах.
- Оригинальная файловая версия RSA читала `in.txt` из рабочей папки; в веб-порте
  дисковый ввод-вывод заменён текстовыми полями и скачиванием результата.

## Лицензия

[MIT](LICENSE) © 2021 Андрей Кузнецов
