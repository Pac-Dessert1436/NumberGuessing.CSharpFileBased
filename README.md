# Number Guessing Game (C# File-Based App)

A classic console number guessing game written in C#. The entire application lives in a **single source file** and runs as a **file-based app** on the .NET 10 SDK — no `.csproj`, solution file, or NuGet restore step required.

## Game Rules

- The game secretly picks a random integer between **1 and 100**.
- You get up to **8 attempts** to guess it.
- After each guess, the game tells you whether your guess was **too high**, **too low**, or **out of range**.
- Non-numeric input is rejected with a friendly error and does not consume an attempt.
- Guess correctly and you win; use up all 8 attempts and the game reveals the answer.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (or newer)

## How to Run

From the project folder, pass the source file directly to `dotnet run`:

```bash
dotnet run NumberGuessingGame.cs
```

The SDK compiles the file in memory and launches the game immediately. You can also pin the target framework explicitly:

```bash
dotnet run NumberGuessingGame.cs -f net10.0
```

## Project Structure

```
NumberGuessing.CSharpFileBased/
├── NumberGuessingGame.cs   # The whole application: entry point + game logic
├── LICENSE                 # MIT License
└── README.md               # This file
```

## How It Works

| Area | Detail |
| --- | --- |
| Entry point | `Program.Main` — NumberGuessingGame.cs:8 |
| Difficulty | `MaxChances = 8` attempts — NumberGuessingGame.cs:5 |
| Secret range | A `Range` constant from 1 to 100 — NumberGuessingGame.cs:6 |
| Secret number | `Random.Shared.Next(1, 101)`, inclusive of both ends — NumberGuessingGame.cs:16 |
| Input handling | `Console.ReadLine()` parsed via `Convert.ToInt32`, guarded by `try/catch` — NumberGuessingGame.cs:20 |
| Feedback | "too high" / "too low" hints, plus a separate out-of-range check — NumberGuessingGame.cs:24 |

## Example Session

```text
Welcome to the Number Guessing Game!
You have 8 attempts to guess the correct number.
I'm thinking of a number between 1 and 100.
Enter your guess: 50
50 is too high.
Enter your guess: 25
25 is too low.
Enter your guess: 37
37 is too high.
Enter your guess: 31
31 is too low.
... (four more guesses)
The correct number was 32. Press any key to exit.
```

## License

Released under the [MIT License](LICENSE).