# Lumière

> **Status:** Early development (pre-alpha). Core features are currently being built.

A simple, keyboard-first application launcher and file picker for Linux built with **C# / .NET 11** and **GTK4**, inspired by Apple Spotlight.

## Features Roadmap

- [ ] App Launcher
- [ ] Calculator
- [ ] File search
- [ ] Clipboard history

## Build, Run and Test

**Prerequisites:**

- [.NET 11 SDK](https://dotnet.microsoft.com/)
- Linux with GTK4 (required once UI bindings are integrated)

```bash
git clone https://github.com/Milepowe/Lumiere.git
cd Lumiere
dotnet build
dotnet run --project src/Lumière.App
dotnet test
```

## Project Structure

- `src/Lumière.App`           — Desktop application entry point and UI
- `src/Lumière.Core`          — Core launcher, indexing, calculator and shared logic
- `tests/Lumière.Core.Tests`  — xUnit test suite
