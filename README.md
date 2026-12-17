# Chestard

A retro arcade dice game for Windows by **Jesse Cochran**.

Roll a die, drop a checker, and see how many rows you can clear before one column fills up. Every roll picks the column for you. The longer you last, the more each drop can earn.

![Chestard's blue and yellow opening screen with a six-column board and leaderboard](board.png)

## Play on Windows

Extract `Chestard-Windows.zip` and open `Chestard.exe`. Press **Space** to roll. You can also run the standalone executable directly.

## How to play

- The board has **6 columns and 12 rows**. Roll a 5 and your checker drops into column 5.
- Fill all six spaces in the bottom row to clear it. The checkers disappear from left to right, then the stacks above snap down one row.
- The game ends as soon as any column reaches 12 checkers.

### Scoring

Each drop earns one point or the number of rows already cleared, whichever is higher. A row you clear on this roll counts toward the **next** roll.

| Rows cleared before the roll | Points for this drop |
| --- | --- |
| 0 or 1 | 1 |
| 2 | 2 |
| 3 | 3 |
| 4 or more | 1 per cleared row |

## Controls

| Key | Action |
| --- | --- |
| **Space** | Roll once, or start a new game after game over |
| **M** | Toggle sound effects |
| **F11** | Toggle fullscreen |
| **A-Z**, **0-9** | Enter up to five characters for a high score |
| **Backspace** | Delete the last character |
| **Enter** | Save the score |

## Leaderboard

Chestard keeps your four highest scores on this PC. If you qualify, enter a name and press **Enter** before starting another game. Leaving the name blank saves the score as `JESSE`.

Scores are stored in `%LOCALAPPDATA%\Chestard\scores.txt`. Paste that path into File Explorer to find them.

## Build from source

Use 64-bit Windows with the .NET Framework 4.x C# compiler. The build script expects it at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`.

1. Clone the repository or extract `Chestard-source.zip`.
2. Open PowerShell in the folder containing `Chestard.cs`, `board.png`, `Chestard.ico`, and `build.cmd`.
3. Run the following commands.

```powershell
.\build.cmd
.\Chestard.exe
```

The build embeds the board artwork and icon in the executable. You can move the finished game to another folder without copying the source files.
