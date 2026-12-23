Spiral Drop
Name: Sıla Nur Yalçın 
Student No: 240404012  
GitHub: gamedesila
Unity version: 6000.3.10f1 (Unity 6.3 LTS)
Platform: PC (Windows) – mobile-style hyper-casual game
Figma board: https://www.figma.com/design/snguKQnTw9LhzmpbhmVlTa/Spiral-Drop-UI-Board?node-id=0-1&p=f&t=Cqb5bOgWOmQT5Gbf-0
Gameplay video: Sila-Nur-Yalcin-Gameplay.mp4 , gameplay ekrandeğişimideneme and pause scene

1. Concept
Spiral Drop is a short arcade game inspired by helix tower games. A ball keeps bouncing on the rings of a tall tower. The player rotates the tower so the ball falls through the gaps, ring by ring. The goal is to reach the green floor at the bottom before time runs out, without touching the red parts too often.

2. Core Mechanic
The player: rotates the tower so the bouncing ball drops through the gaps (every ring passed = +1 score)
Win when: the ball lands on the green floor at the bottom
Lose when: lives reach 0 (3 lives, each red hit costs 1 life) or the 60-second timer runs out
3. Controls
A / D or ← / →: Rotate the tower
Mouse (hold and drag left/right): Rotate the tower
ESC: Pause
4. UI Vision
The UI should feel playful and bouncy: buttons punch when clicked, panels pop in, numbers jump when they change.
Inspirations: Helix Jump – the core tower idea and clean, colourful 3D look; Stack Ball – big, bright buttons and simple one-screen HUD.
At a glance the player can see score, level, remaining time and lives (heart icons). The timer turns red in the last 10 seconds and a heart shakes and falls when a life is lost, so the player feels danger without reading. Every level has its own colour theme (Coral, Ocean, Mint, Sunset, Berry).
5. Style Guide
Font(s): Bungee Spice (title, gradient), Bungee (UI text, with dark outline #2A2340)
Colours: #1E2A44 (menu background), #2B3A5C (panels), #FFC845 (buttons), #FF5A5F (warning / danger), #FFFFFF (text)
Button style: glossy yellow, rounded; round icon buttons in Pause and Win/Lose (Pixabay sheet)
Reference resolution: 1920 × 1080, Match 0.5
6. Project Structure
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/
  Audio/
Video/       Sila-Nur-Yalcin-Gameplay.mp4
Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
7. Screen List
Splash – What's on it: Logo, loading bar · Goes to: Main Menu (auto) · Status: Done
Main Menu – What's on it: Title, Play, Settings, Quit · Goes to: Game Play, Settings · Status: Done
Settings – What's on it: Volume slider, music toggle, quality dropdown, Back · Goes to: Main Menu / Pause · Status: Done
Game Play – What's on it: Score, level, time, heart lives, Pause button · Goes to: Pause, Game Over / Win · Status: Done
Pause – What's on it: Resume, Settings, Main Menu · Goes to: Game Play, Settings, Main Menu · Status: Done
Game Over / Win – What's on it: Result, score, best score, Restart, Main Menu, Next Level (win only) · Goes to: Game Play, Main Menu · Status: Done

Status: Planned / Wireframed / In Unity / Done

8. Juice List
All buttons – Effect: Grow + wiggle on hover, squish + darken on press, strong punch on click · Trigger: Hover / press / click · DOTween: DOScale, DOPunchRotation, DOColor, DOPunchScale · Status: Done
Title – Effect: Breathing · Trigger: Always (loop) · DOTween: DOScale + Yoyo · Status: Done
Splash logo – Effect: Scale up + fade in · Trigger: Scene start · DOTween: DOScale, DOFade · Status: Done
Splash bar – Effect: Fill, then punch · Trigger: Scene start · DOTween: DOFillAmount, DOPunchScale · Status: Done
Settings / Pause panels – Effect: Pop + fade in, faster close · Trigger: Open / close · DOTween: DOScale (OutBack), DOFade · Status: Done
Score text – Effect: Pop · Trigger: Score changes · DOTween: DOPunchScale · Status: Done
Heart icons – Effect: Shake, then fall + spin + fade · Trigger: Life lost · DOTween: DOShakeAnchorPos, DOAnchorPosY, DORotate, DOFade · Status: Done
Timer text – Effect: Red punch every second · Trigger: Last 10 seconds · DOTween: DOPunchScale · Status: Done
Game Over panel – Effect: Scale in + fade · Trigger: Game ends · DOTween: DOScale, DOFade · Status: Done
Ball – Effect: Squash on bounce · Trigger: Ball hits a ring · DOTween: DOPunchScale · Status: Done
Rings – Effect: Flatten and disappear · Trigger: Ball passes a ring · DOTween: DOScale (InBack) · Status: Done
9. Playtest

Tested in class on 17 December 2026.

Testers: Ahmet Batuhan Dündar, Enes Yoraz, Zeynep Şen, Selam Erdoğdu, Kerem Acar, Miraç Kahraman, Taha Berk Yıldız
What confused them: In the earlier version the Time text was far from the Pause button, the Quit and Play buttons in the Main Menu had different sizes, and they said the heart/lives image looked bad.
What they liked: Using my own photo as the developer logo on the loading screen, and the font of the game title; overall they liked the rest of the game a lot too.
What I changed after the test:
Moved the Time text next to the Pause button (top right).
Replaced the heart image with a glossy heart that matches the button style and removed the white box behind it.
Gave the buttons stronger feedback (grow and wiggle on hover, squish and darken on press, strong punch on click).
Made the Settings (⚙) button in the Pause menu work; the Settings panel now also opens during the game.
Fixed the floor colours flickering while the tower rotates.
After winning a level, Restart now replays the same level (before, it skipped to the next one).
Fixed the "LEVEL COMPLETE" title overflowing the win panel.
Anchored the hearts and HUD to the screen corners so they stay in place on different screen sizes.
10. AI Use
I designed the game, built all scenes, UI, layouts and connections in Unity myself and ran the playtest. I used Claude (Anthropic) as an assistant: it guided me step by step, wrote the C# scripts, helped fix bugs, helped with small art tasks and helped with translating the texts.
11. Credits & Licences
DOTween (Demigiant) – https://dotween.demigiant.com – free version
UI buttons / icons sheet by cyasinsengul – Pixabay – Pixabay Content License
Music: "Retro Game Arcade" by moodmode – https://pixabay.com/music/video-games-retro-game-arcade-236133/ – Pixabay Content License
Bungee / Bungee Spice font by David Jonathan Ross – Google Fonts – SIL Open Font License
Moodboard images: used only as reference in Figma
Developer logo: pixel avatar made from my own photo
