# Circassian Calendar

A C# / .NET 9 class library for the Circassian (Adyghe) solar calendar, with Eastern and Western dialect support.

## Features

- Gregorian ↔ Circassian date conversion (the new year starts on 21 March)
- Hijri dates using the Um Al-Qura calendar
- Day and month names in the Eastern and Western dialects
- National occasions, including a movable harvest feast
- Events with validation, daily / weekly / monthly / yearly repetition, and a reminder time
- Search events by title, Gregorian date or Circassian date

## Project structure

- **CircassianCalendar**: the core library
- **Console project**: a test runner for trying the library, with automatic checks

## Getting started

Requirements: [.NET 9 SDK](https://dotnet.microsoft.com/download)

Open the solution in Visual Studio, set the console project as the startup project and run it. Choose option `13` to run all automatic tests.

## Example

```csharp
var calculator = new CircassianDateCalculator(new DateTime(2026, 12, 25));
var date = calculator.GetDate();          // 6235/10/05

var culture = new CircassianCultureDate();
string month = culture.GetMonthName(date.Month, CircassianDialect.Eastern);  // Дыгъэгъазэ
```

## Notes

- The core library was written by me. The console test runner was generated with AI assistance, and AI was also used to review the library and suggest fixes.
- Hijri dates are limited to the range supported by `UmAlQuraCalendar` (1900 to 2077).
- Events are kept in memory and are not saved yet.

## Planned

- Graphical interface (desktop / mobile)
- Saving events
- Reminder notifications
