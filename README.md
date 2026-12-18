# GroupProject

A 2D Unity platform game with a casino-themed level loop. The player explores a level and enters five gambling challenges: RPS, dice, slots, cards, and roulette.

## Controls

- Move: A/D or left/right arrows
- Jump: Space
- Interact: E
- Open shop: B
- Pause: Escape
- Gamepad controls are also supported

## Progress and Saves

Completing challenges grants level rewards, increases future bet stakes, and stores progress with `PlayerPrefs`. The game also saves the current scene, player position, wallet balance, volume, fullscreen mode, and remaining allowance uses.

## Build

Open the project in Unity 6000.6.2f1 or a compatible 6000.6 editor and use:

- **Build > Build macOS** in the Unity Editor
- Or run batch mode:
  `/Applications/Unity/Hub/Editor/6000.6.2f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath . -executeMethod BuildScript.BuildMacOSBatch`

The macOS application is written to `Builds/macOS/GroupProject.app`.
