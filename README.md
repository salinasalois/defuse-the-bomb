# Defuse the Bomb

A Windows desktop puzzle game where you cut wires to defuse a bomb before it explodes. Built with C# and WPF.

## How to play
1. Click **Start Game**. Each round has five wires: two are safe and three are bomb wires.
2. Cut both safe wires to defuse the bomb and win the round (+10 points, next level).
3. Cut a bomb wire and you lose the round (−20 points, −1 testing chance). The game then reveals which wires were safe.
4. **Skip** a hard round for −30 points and −1 testing chance.
5. The game ends when your score or your testing chances reach zero.

## Features
- Randomly generated wire layout every round
- Score, level, testing chances and defuse-kit tracking
- Confirmation dialogs for restart, skip and quit
- Win and lose screens with sound effects and background music

## Built with
- C# / .NET 10
- WPF (Windows Presentation Foundation)

## Run it
**Requirements:** Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download), and Visual Studio with the *.NET desktop development* workload (optional).

- **Visual Studio:** open `DiffuseTheBomb.slnx` and press **F5**.
- **Command line:**
  ```bash
  dotnet run --project DiffuseTheBomb
  ```

## Project structure
```
DiffuseTheBomb/
├─ MainWindow.xaml       Game screen layout
├─ MainWindow.xaml.cs    Round generation, scoring and game flow
├─ App.xaml              App entry point
└─ Assets/               Images and sound effects
```

## Author
Alois Salinas – BS Computer Engineering, Cebu Technological University
