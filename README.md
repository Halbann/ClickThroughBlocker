# Click-through Blocker Simplified

Prevents input on Unity IMGUI windows (e.g. MechJeb, TUFX) from passing through.

This is a fork of the original [Click Through Blocker](https://github.com/linuxgurugamer/ClickThroughBlocker) by Linuxgurugamer. It replaces, and is incompatible with, the original. Mods that depend on the original will still work with this version.

Differences from the original:

- Blocking applies to all IMGUI windows, including those from mods that don't depend on Click-through Blocker.
- There is just one setting, Focus Follows Mouse, which is in the pause menu rather than per-save.
- There are no toolbar buttons or popups. Toolbar Controller is no longer a dependency.
- Scrolling a list does not move the camera in or out.
- Keyboard input is only blocked when editing a text field.
- Parts behind a window aren't highlighted.

Requires [Harmony](https://github.com/KSPModdingLibs/HarmonyKSP).

## License

GNU Lesser General Public License v3.0. See [LICENSE](LICENSE.md) for details.

## Credits

- Linuxgurugamer, for creating ClickThrough Blocker.
- Matt Chambers, for adding universal blocking to the original mod.

## Modder Usage

The ClickThruBlocker API is the same as the original as of 2.1.10.23 (2026-12-17) but it is marked `Obsolete` and plays no part in blocking input. Methods are just redirects to the underlying `GUI`/`GUILayout` methods.

Only use the API if you want your windows to behave as expected regardless of whether the user has Click-through Blocker Simplified or the original ClickThrough Blocker.