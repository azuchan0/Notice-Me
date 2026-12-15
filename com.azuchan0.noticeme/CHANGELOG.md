# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [0.2.0] - 2026-12-14

### Added

- `Feedback` base class and `FeedbackMenu` attribute to write custom feedbacks.
- `FeedbackPlayer` component: parallel or sequential playback, scaled or unscaled time, intensity, cooldown, play on enable, UnityEvents.
- `FeedbackTrigger` component: plays feedbacks on pointer enter / exit / down / up / click, select / deselect and submit.
- Built-in feedbacks: Scale Punch, Position Shake, Rotation Shake, Camera Shake, Color Flash, Canvas Group Fade, Particles, Play Sound, Unity Event.
- Custom inspector with "Add Feedback" menu, reorder / duplicate / remove, timing summary and Play / Stop buttons in Play Mode.
- "Notice Me! > Add Button Feedbacks" in the Selectable context menu and GameObject menu.
- "Button Feedbacks Demo" sample.
- Edit Mode and Play Mode tests.

### Changed

- Minimum Unity version is now 6000.3 (Unity 6.3).
- Removed template example scripts.

## [0.1.0] - 2026-11-24

### Added

- Initial Notice Me! package scaffold with runtime, editor, and test assemblies.
