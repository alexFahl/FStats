Cross-platform .NET MAUI app to track your football matches and visualise your personal statistics (goals, assists, win rate, involvement rate). Data stored locally with SQLite.

==> Personal project to practise C# / .NET MAUI, SQLite persistence and a clean repository architecture.

Features

- Add a match: date, both teams scores, goals and assists.
- History: list of all matches, colour-coded by result (win / draw / loss).
- Stats dashboard: total matches, wins/draws/losses, goals and assists, per-match averages, and involvement rate 
- Offline: no connection or account required.
- Cross-platform: Windows, Android, iOS, macOS from a single codebase.

Stack

C# · .NET MAUI · XAML · SQLite · Repository pattern · MVVM · Dependency Injection

Run the project

bash :
git clone https://github.com/alexFahl/FStats.git
cd FStats
dotnet restore
dotnet build -t:Run -f net9.0-windows10.0.19041.0


Or open FStats.sln in Visual Studio
Or install apk on android
