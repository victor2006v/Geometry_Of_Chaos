<p align="center">
  <img src="Logo.png" alt="Geometry of Chaos logo" width="320">
</p>

<h1 align="center">Geometry of Chaos</h1>

<p align="center">
  A Tetris-style puzzle game where falling items change the rules mid-game,<br>
  with an online leaderboard for each difficulty.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-2022.3.45f1-000000?logo=unity" alt="Unity 2022.3.45f1">
  <img src="https://img.shields.io/badge/C%23-game-512BD4" alt="C#">
  <img src="https://img.shields.io/badge/Node.js-24-5FA04E?logo=nodedotjs&logoColor=white" alt="Node.js 24">
  <img src="https://img.shields.io/badge/MongoDB-Atlas-47A248?logo=mongodb&logoColor=white" alt="MongoDB Atlas">
  <img src="https://img.shields.io/badge/API-Vercel-000000?logo=vercel" alt="Vercel">
</p>

<p align="center">
  <a href="https://victorcarrillo.itch.io/geometry-of-chaos"><img src="https://img.shields.io/badge/Play_in_your_browser-itch.io-FA5C5C?style=for-the-badge&logo=itchdotio&logoColor=white" alt="Play in your browser on itch.io"></a>
  <a href="https://www.youtube.com/watch?v=IowJXdYhl2E"><img src="https://img.shields.io/badge/Watch_the_trailer-YouTube-FF0000?style=for-the-badge&logo=youtube&logoColor=white" alt="Watch the trailer on YouTube"></a>
</p>

<p align="center">
  <img src="docs/images/gameplay.gif" alt="A bomb item falling onto the board during a game" width="630">
</p>

Play it in the browser, or download it for **Windows**, **Linux** or **Android**, on
[itch.io](https://victorcarrillo.itch.io/geometry-of-chaos). It is free.

## Contents

- [Features](#features)
- [Screenshots](#screenshots)
- [How to play](#how-to-play)
- [Architecture](#architecture)
- [Getting started](#getting-started)
- [Authors](#authors)

## Features

- **Items that change the game:** five of them, some helpful and some not
- **Three difficulties**, with speed and music that ramp up as you level
- **Online top ten** for each difficulty
- **The mechanics you expect:** hold slot, next-piece preview, optional ghost piece, wall kicks and lock delay
- **Keyboard, gamepad and touch**, with rebindable controls
- **Responsive layout** for computers, phones and tablets, in portrait or landscape

## Screenshots

| Fast clock | Freeze clock |
|:---:|:---:|
| ![Fast clock item on the board](docs/images/fast-clock.jpg) | ![Freeze clock item on the board](docs/images/freeze-clock.jpg) |
| **Point multiplier** | **Classic mode** |
| ![Point multiplier item on the board](docs/images/double-points.jpg) | ![Classic mode with a four-line clear ready](docs/images/classic-mode.jpg) |

## How to play

Fill rows to clear them. Clearing four at once is worth far more than clearing them one by one. In Hard
and Extreme, items also fall onto the board and take effect whether you want them or not.

### Difficulties

| Mode | Starting speed | Items |
|---|---|---|
| Classic | 0.7 s per row | No |
| Hard | 0.5 s per row | Yes |
| Extreme | 0.1 s per row | Yes |

### Items

The first item drops after 10 to 15 seconds, and then one drops every 25 to 45 seconds.

| Item | Effect |
|---|---|
| Bomb | Clears the whole board |
| Block bomb | Leaves a 3x3 block of tiles in the middle of the board |
| Fast clock | Pieces fall faster for 10 seconds |
| Freeze clock | Pieces fall at half speed for 10 seconds |
| Point multiplier | Double points for 15 seconds |

### Default controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | `A` / `D` or `←` / `→` | Left stick |
| Soft drop | `S` or `↓` | Left stick down |
| Hard drop | `Space` | Right shoulder |
| Rotate left / right | `Q` / `E` | West / east button |
| Hold piece | `R` | Left shoulder |
| Pause | `Esc` | Start / Select |

On a touch screen, on-screen buttons move, rotate, drop and hold. They hide while a keyboard or
gamepad is being used, and come back when the screen is touched.

## Architecture

```mermaid
flowchart LR
    Game["Unity game"] -->|"POST finished game"| API["Leaderboard API<br>(Vercel)"]
    Game -->|"GET top ten"| API
    API --> DB[("MongoDB Atlas")]
```

- **No credentials in the game.** It never connects to the database. It only knows the API's public URL.
- **Scores are checked on the server.** The API rejects any score that the game's rules do not allow for
  the number of lines cleared.
- **Submissions are limited** to five per minute per address. Addresses are hashed before they are stored.
- **It works offline.** If the API cannot be reached, the leaderboard shows as offline and the game stays
  playable.

### Where to look

| Path | Contents |
|---|---|
| [`Board.cs`](Assets/TetrisGame/Scripts/Board.cs) | Grid, spawning, hold, line clears, scoring |
| [`Piece.cs`](Assets/TetrisGame/Scripts/Piece.cs) | Input, movement, rotation, wall kicks, lock delay |
| [`Data.cs`](Assets/TetrisGame/Scripts/Data.cs) | Tetromino shapes and wall-kick tables |
| [`ItemManager.cs`](Assets/TetrisGame/Scripts/Items/ItemManager.cs) | Item spawning and effects |
| [`ScoreUploader.cs`](Assets/TetrisGame/Scripts/ScoreUploader.cs), [`LeaderboardLoader.cs`](Assets/TetrisGame/Scripts/LeaderboardLoader.cs) | Leaderboard requests |
| [`Assets/Menu/Scripts`](Assets/Menu/Scripts) | Menus, name entry, settings |
| [`Assets/Responsive`](Assets/Responsive) | Layouts for each screen shape, on-screen buttons |
| [`leaderboard-api`](leaderboard-api) | Serverless API, with its tests and deployment guide |

## Getting started

You need **Unity 2022.3.45f1**.

1. Clone the repository:
   ```
   git clone https://github.com/victor2006v/Geometry_Of_Chaos.git
   ```
2. Add the folder to Unity Hub and open it.
3. Open `Assets/Scenes/MenuScene.unity` and press Play. Always start from this scene: it creates the
   managers that the others depend on.

The leaderboard works without any setup. Scores from the Editor go to the live table.

To build for Android, install the *Android Build Support* module from Unity Hub, switch the platform in
`File > Build Settings` and press Build.

### API tests

With Node.js 24:

```
cd leaderboard-api
npm install
npm test
```

## Authors

Made by **Joel** and **Victor Carrillo** ([portfolio](https://victorcn2006.github.io/mi-portfolio/)).
It began as their final course project in 2025, and Victor prepared the public release.

The original design is in the
[Game Design Document](https://www.notion.so/Geometria-Del-Caos-GDD-Game-Design-Document-1e4e2e723ea7803480d5e4bfe2be5ac5?pvs=4).
