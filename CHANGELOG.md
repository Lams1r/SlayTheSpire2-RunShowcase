# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Initial development version

## [1.0.0] - 2026-05-03

### Added
- **Core Features**
  - Automatic run data collection
  - Run history saving and loading
  - Run statistics tracking

- **Multi-Run Showcase**
  - Support for displaying multiple runs simultaneously
  - Grid, vertical, horizontal, and comparison layouts
  - Automatic calculation of comparison statistics (avg floor, score, damage, win rate)
  - Custom titles and backgrounds for multi-run showcases

- **Entry Points**
  - Codex History tab integration with "Generate Showcase" button
  - F5 shortcut key for quick access
  - Seamless integration with game's existing UI

- **Run Showcase Generation**
  - Beautiful run showcase image generation
  - Route map visualization
  - Card usage display
  - Statistics panel

- **Customization**
  - Custom title naming
  - Background image selection
  - Card-based background options
  - Character background options

- **UI System**
  - Main menu (F5 to open)
  - Run history browser
  - Run detail view
  - Customization panels
  - Multi-run selection interface

- **Route System**
  - Seed-based route generation
  - Route node types (Monster, Elite, Rest, Shop, Event, Treasure, Boss)
  - Visited route marking
  - Visual route map

- **Theme System**
  - Dark theme (default)
  - Light theme
  - Neon theme
  - Classic theme

- **Data Models**
  - RunData model
  - MultiRunShowcase model
  - CardInfo model
  - RelicInfo model
  - PotionInfo model
  - RunStatistics model

- **Utilities**
  - Image processing utilities
  - Route generation algorithm
  - Run history management

- **Configuration**
  - Mod enable/disable
  - Auto-save option
  - Save directory configuration
  - Image quality settings
  - Display options

- **Documentation**
  - README with installation guide
  - Development documentation
  - Contributing guidelines
  - Changelog

- **Build System**
  - Cross-platform build scripts
  - Windows batch file
  - Linux/Mac shell script
  - .NET project file
  - GitHub Actions CI/CD

### Technical
- BepInEx 5.x integration
- HarmonyX patching system
- Unity UI system
- JSON serialization
- PNG image encoding
- Multi-run data aggregation

## [0.1.0] - 2026-05-03

### Added
- Project initialization
- Basic project structure
- Development environment setup

---

## Version History

- **1.0.0** - First stable release with all core features
- **0.1.0** - Initial project setup

## Future Plans

### Planned Features
- Multiple language support
- More theme options
- Advanced statistics
- Social sharing integration
- Achievement tracking
- Export to different formats (PDF, SVG)
- Cloud sync support
- Custom theme creator

### Known Issues
- Some game classes may need adjustment for different game versions
- Performance optimization needed for large run histories
- UI scaling may need adjustment for different screen resolutions

---

For detailed information about changes, see the [commit history](https://github.com/yourusername/STS2-RunShowcase/commits/main).
