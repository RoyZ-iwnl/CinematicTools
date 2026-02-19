# GHPC Cinematic Tools

A MelonLoader mod for GHPC (Gunner, HEAT, PC!) that provides cinematic camera tools for creating smooth camera paths and recording gameplay footage in F3 freecam mode.

## Features

- **Camera Path Recording**: Save multiple camera keyframes and play them back with smooth interpolation
- **Depth of Field**: Professional DOF control with focus distance, aperture, and focal length
- **Separate Easing**: Independent easing curves for position, rotation, FOV, and DOF
- **Time Control**: Slow motion and pause functionality for precise timing
- **Smooth Interpolation**: Catmull-Rom spline interpolation for professional-looking camera movements
- **Configuration System**: Save and load camera paths for reuse
- **Remote API**: HTTP API server for external control and automation
- **Bilingual Support**: Full English and Chinese language support

## Installation

One key install Available on [GHPC Mod Manager](https://GHPC.DMR.gg/?lang=en)

1. Install [MelonLoader](https://melonwiki.xyz/) for GHPC
2. Download the latest release from the [Releases](../../releases) page
3. Extract `CinematicTools.dll` to `GHPC/Mods/` folder
4. Launch the game

## Usage

### Hotkeys

- **F9** - Open/Close menu
- **F5** - Save current camera position as keyframe
- **F6** - Start/Stop camera path playback

### Creating Camera Paths

1. Press **F9** to open the menu
2. Position your camera at the first desired location
3. Press **F5** to save the keyframe
4. Move to the next position and press **F5** again
5. Repeat for all desired positions
6. Press **F6** to play back the camera path

### Menu Options

- **Keyframe Management**: View, edit, rename, reorder, and delete keyframes
- **Keyframe Editor**: Edit position, FOV, duration, DOF parameters, and easing curves
- **Playback Control**: Adjust movement speed, rotation speed, and smoothing
- **Time Control**: Pause game or enable slow motion
- **Config Files**: Save and load camera path configurations
- **Debug Menu**: DOF controls, API server, dynamic code execution

## Configuration

Settings are stored in `MelonLoader/UserData/MelonPreferences.cfg`:

- Default language (0=English, 1=Chinese)
- Default camera movement speed
- Default camera rotation speed
- UI scale
- API server port

## API Server

The mod includes an HTTP API server for external control:

- **Port**: 8828 (configurable)
- **Base URL**: `http://127.0.0.1:8828/`
- Enable in Debug Menu or set `AutoStartAPIServer=true` in config

### Available Endpoints

- `GET /status` - Get mod status and info
- `POST /execute` - Execute C# code dynamically
- `POST /blur/toggle` - Toggle blur effects
- `GET /keyframes` - Get all keyframes with details
- `POST /keyframes/add` - Add current camera as keyframe
- `DELETE /keyframes/{id}` - Delete keyframe by index
- `POST /playback/toggle` - Toggle path playback
- `POST /dof/set` - Set DOF parameters (enabled, focusDistance, aperture, focalLength)

## Requirements

- GHPC game
- MelonLoader 0.6.1 or later
- .NET Framework 4.7.2

## Credits

- Developed for GHPC community
- Uses MelonLoader mod framework
- Newtonsoft.Json for configuration serialization
