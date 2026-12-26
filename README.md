# EmailValidator

A lightweight .NET 11 library (`Vineforce.DisposableEmailValidator`) to validate email addresses and detect whether an email belongs to a disposable or temporary domain.

## Features

- **12,731 disposable email domains** bundled as an embedded text resource (`disposable_domains.txt`), sourced from [`disposable-email-domains/disposable_email_blocklist.conf`](https://github.com/disposable-email-domains/disposable-email-domains/blob/main/disposable_email_blocklist.conf).
- **Fast $O(1)$ lookups** backed by a case-insensitive `FrozenSet<string>`.
- **Subdomain detection** (e.g., `user@sub.10minutemail.com` matches `10minutemail.com`).
- **Zero-allocation** domain/subdomain checks using `ReadOnlySpan<char>` and `[GeneratedRegex]`.

## Installation

```bash
dotnet add package Vineforce.DisposableEmailValidator
```

## Usage

```csharp
using Vineforce;

var validator = new EmailValidator();

try
{
    bool isDisposable = validator.IsDisposableEmail("user@10minutemail.com");
    Console.WriteLine(isDisposable ? "Disposable email" : "Valid non-disposable email");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid email address: {ex.Message}");
}
```

You can also inspect the read-only domain set directly:

```csharp
bool known = DisposableEmailDomains.DisposableDomains.Contains("10minutemail.com");
```

## Project Structure

- `EmailValidator/` — Class library & NuGet package (`net11.0`)
  - `EmailValidator.cs` — Email format and disposable domain validation
  - `DisposableEmailDomains.cs` — Loads `disposable_domains.txt` into `FrozenSet<string>`
  - `disposable_domains.txt` — Embedded newline-delimited list of disposable domains
- `ConsoleApplication/` — Sample CLI app (`net11.0`)
- `EmailValidator.Tests/` — xUnit test suite (`net11.0`)

## Updating the Domain List

The domain list in `EmailValidator/disposable_domains.txt` is synced from [`disposable-email-domains/disposable_email_blocklist.conf`](https://github.com/disposable-email-domains/disposable-email-domains/blob/main/disposable_email_blocklist.conf). To add, remove, or sync domains, update `EmailValidator/disposable_domains.txt` (one domain per line; blank lines and `#` comments are ignored) and rebuild.

## Build & Test

```bash
dotnet build --configuration Release
dotnet test --configuration Release
```
