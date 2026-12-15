# 10 million mods
This will be a modloader for the game [10 million pixels](https://store.steampowered.com/app/4738100/10_Million_Pixels/). Currently it can only load custom maps and has various debug features

oh and it also makes pixels dog-shaped when you break them

## Getting started
Both steps download the latest release, so you never need to edit a version number.
### Windows
Run in PowerShell:
```pwsh
$game = "C:\Program Files (x86)\Steam\steamapps\common\10 Million Pixels"
# Install bepinex
Invoke-WebRequest "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip" -OutFile "$env:TEMP\bepinex.zip"
Expand-Archive "$env:TEMP\bepinex.zip" -DestinationPath $game -Force
# 2. Install the mod
New-Item -ItemType Directory -Force "$game\BepInEx\plugins" | Out-Null
Invoke-WebRequest "https://github.com/incomplete-tree/10MillionMods/releases/latest/download/_10MillionMods.dll" -OutFile "$game\BepInEx\plugins\_10MillionMods.dll"
```
### Linux/Macos
1. Follow this guide: https://docs.bepinex.dev/articles/advanced/proton_wine.html
2. Extract Bepinex to your game folder
3. Install the mod. Replace the GAME= line with where your install is.
```shell
GAME="$HOME/.local/share/Steam/steamapps/common/10 Million Pixels"
mkdir -p "$GAME/BepInEx/plugins"
curl -L "https://github.com/incomplete-tree/10MillionMods/releases/latest/download/_10MillionMods.dll" -o "$GAME/BepInEx/plugins/_10MillionMods.dll"
```

## Updating
### Windows
```pwsh
Invoke-WebRequest "https://github.com/incomplete-tree/10MillionMods/releases/latest/download/_10MillionMods.dll" -OutFile "C:\Program Files (x86)\Steam\steamapps\common\10 Million Pixels\BepInEx\plugins\_10MillionMods.dll"
```
### Linux
```shell
curl -L "https://github.com/incomplete-tree/10MillionMods/releases/latest/download/_10MillionMods.dll" -o "$HOME/.local/share/Steam/steamapps/common/10 Million Pixels/BepInEx/plugins/_10MillionMods.dll"
```

## Usage
1. Start the game
2. Toggle infinite pixels, skills, silver pixels, and what map to load from the mods menu.
4. Enter the game on a new save file, it will have the custom map.
5. Use Z to speed up all balls by 200x in order to help with debugging.

## Making your own map
Use any pixel art program to create a png file 5024x5024 pixels large. Make all the pixels you want indestructible white, and the others black. If you don't have a pixel art drawing program, I recommend [LibreSprite](https://libresprite.github.io/#!/).
