# Changelog

## 3.0.0.0

- Input is now blocked by every IMGUI window, including those belonging to mods that don't use Click Through Blocker. This was previously a setting called universal click-through block, but is now always on.
- Deprecated the `ClickThruBlocker` API. Mods that use it will continue to work.
- Harmony is now a required dependency, and ToolbarController is no longer needed.

- Scrolling a window no longer zooms the camera.
- Parts behind a window are no longer highlighted in flight.
- Keyboard controls are now only blocked while typing in a text field.

- Replaced Focus Follows Click with Focus Follows Mouse, which foregrounds windows under the mouse. It is off by default.
- Moved Focus Follows Mouse from the stock difficulty screen to the pause menu (Gameplay settings).
- Removed the toolbar buttons, the one-time popup, the install location check and the cleanup delay setting.

- Input locks from other mods are no longer cleared on scene change.
- Fixed windows with the same title sharing an input lock.
- Fixed input locks persisting after a load, or after a window is closed while paused.
- Fixed scaled windows blocking clicks incorrectly.
