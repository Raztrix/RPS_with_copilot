# 🎮 Rock Paper Scissors with Copilot

A modern Windows Forms desktop application for playing Rock Paper Scissors against the computer with an intuitive GUI, responsive design, and live scoreboard tracking.

## 📋 Features

- **Interactive GUI** – Clean, modern Windows Forms interface with color-coded feedback
- **Responsive Design** – Adapts seamlessly to any screen size (1024×768 to 4K and beyond)
- **Live Scoreboard** – Track Player, Computer, and Tie scores in real-time during your session
- **Keyboard Shortcuts** – Play using mouse clicks or keyboard:
  - **R** → Rock
  - **P** → Paper
  - **S** → Scissors
  - **Q** → Quit
- **Color-Coded Results**:
  - 🟢 Green (You win!)
  - 🔴 Red (Computer wins!)
  - 🟡 Yellow (It's a tie!)
- **Reset Functionality** – Clear scores and start fresh anytime
- **DPI-Aware** – Scales properly on high-DPI displays (4K monitors, etc.)

## 🎯 Gameplay

1. Click one of the three buttons (**R - Rock**, **P - Paper**, **S - Scissors**) or press the corresponding keyboard key
2. The computer makes a random choice
3. The result is displayed with color-coded feedback
4. Scoreboard updates automatically
5. Play as many rounds as you want or click **Reset** to clear scores

## 🛠️ Technology Stack

- **Language**: C# (.NET 8)
- **Framework**: Windows Forms
- **SDK**: Microsoft.NET.Sdk
- **Target**: `net8.0-windows`
- **IDE**: JetBrains Rider / Visual Studio

## 📦 Project Structure

```
RPS_with_copilot/
├── Program.cs              # WinForms application entry point
├── MainForm.cs             # Main UI form with game controls and scoreboard
├── GameLogic.cs            # Game rules and logic (enums, game engine)
├── RPS_with_copilot.csproj # Project configuration
├── RPS_with_copilot.sln    # Solution file
├── README.md               # This file
└── .gitignore             # Git ignore rules
```

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK or later
- Windows 7 SP1 or later (for Windows Forms support)
- Git (optional, for cloning/version control)

### Installation

1. **Clone the repository** (if applicable):
   ```bash
   git clone <your-repo-url>
   cd RPS_with_copilot
   ```

2. **Build the project**:
   ```bash
   dotnet build
   ```

3. **Run the application**:
   ```bash
   dotnet run --project RPS_with_copilot/RPS_with_copilot.csproj
   ```

   Or run the compiled executable directly:
   ```bash
   RPS_with_copilot\bin\Debug\net8.0-windows\RPS_with_copilot.exe
   ```

## 📖 How to Play

### Mouse Input
- Click **R - Rock**, **P - Paper**, or **S - Scissors** buttons to make your choice
- Click **Reset** to clear the scoreboard

### Keyboard Input
- Press **R** for Rock
- Press **P** for Paper
- Press **S** for Scissors
- Press **Q** to quit the application

### Scoreboard
The scoreboard displays three counters:
- **Player**: Your wins
- **Computer**: Computer's wins
- **Ties**: Tie rounds

### Result Display
After each round, the result area shows:
- Your choice (via game logic)
- Computer's choice
- Round outcome with emoji and color feedback

## 🎨 UI/UX Design

- **Color Scheme**:
  - Light gray-blue background (#F0F0F5)
  - Blue choice buttons (#4682B4)
  - Red reset button (#C86464)
  - Green scoreboard label for player wins
  - Red scoreboard label for computer wins
  - Yellow scoreboard label for ties

- **Layout**:
  - Responsive TableLayoutPanel-based design
  - Fluid percentage-based sizing (scales with window)
  - Minimum window size: 400×300 pixels
  - Resizable to any screen dimension

- **Typography**:
  - Bold Sans-Serif fonts
  - Button text: 12pt, 10pt
  - Labels: 11-14pt (DPI-scaled)

## 🧪 Game Logic

The game logic is separated into a clean, testable module (`GameLogic.cs`):

### Enums

```csharp
public enum Choice { Rock, Paper, Scissors }
public enum RoundResult { PlayerWins, ComputerWins, Tie }
```

### Core Functions

- **`GetComputerChoice(Random)`** – Returns a random choice for the computer
- **`ChoiceName(Choice)`** – Converts enum to user-friendly string
- **`DetermineWinner(Choice, Choice)`** – Determines round outcome

### Game Rules

- **Rock** defeats **Scissors**
- **Paper** defeats **Rock**
- **Scissors** defeats **Paper**
- Same choice = **Tie**

## 🔧 Development

### Building from Source

```bash
cd RPS_with_copilot
dotnet restore
dotnet build -c Release
```

### Project File Configuration

The project targets Windows only and uses WinForms:

```xml
<PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
</PropertyGroup>
```

## 📱 Responsive Design Details

The application adapts to all screen sizes:

- **Small screens (1024×768)**: Starts at optimal 600×400, fully functional
- **Medium screens (1920×1080)**: Starts at 600×400, can be resized larger
- **Large screens (2560×1440+)**: Starts at 600×400, scales to fill screen
- **High-DPI displays (4K)**: Fonts and controls auto-scale via `AutoScaleMode.Dpi`
- **Resizable**: Users can drag window edges to any size ≥ 400×300 pixels

All UI elements use percentage-based layout sizing, ensuring proper scaling on window resize.

## 🎯 Future Enhancements

Possible improvements for future versions:

- [ ] Persistent score history (JSON file storage)
- [ ] Win/loss statistics and streaks
- [ ] Sound effects for wins/losses
- [ ] Cross-platform support via Avalonia
- [ ] Difficulty levels (computer AI strategy)
- [ ] Themes (dark mode, light mode)
- [ ] Networking for multiplayer (local LAN)
- [ ] Unit tests for `GameLogic`

## 🤝 Contributing

Feel free to fork, modify, and improve this project! Some areas for contribution:

- UI/UX enhancements
- Cross-platform port
- Performance optimizations
- Localization support
- Additional game modes (best of 3, tournament brackets)

## 📄 License

This project is provided as-is. Feel free to use, modify, and distribute as needed.

## 👨‍💻 Author

Created with [GitHub Copilot](https://github.com/features/copilot) in JetBrains Rider.

---

**Enjoy the game! 🎉**

If you have any questions or suggestions, feel free to reach out.

