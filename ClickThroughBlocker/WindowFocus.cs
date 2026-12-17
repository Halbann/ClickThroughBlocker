using HarmonyLib;
using UnityEngine;

namespace ClickThroughFix;

internal static class WindowFocus
{
    static int? hovered;
    static int? lastHovered;
    static int? raising;

    internal static void RecordDrawn(int id)
    {
        if (Event.current.type == EventType.Repaint && IMGUIWindowTracker.MouseOverDrawnWindow(id))
            hovered = id;
    }

    internal static void RaiseIfEntered(int id)
    {
        if (id != raising)
            return;

        raising = null;
        GUI.BringWindowToFront(id);
        GUI.FocusWindow(id);
    }

    internal static void EndFrame()
    {
        bool mouseHeld = Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2);
        raising = null;

        if (Settings.focusFollowsMouse && !TextFieldTracker.Typing && !mouseHeld && hovered != lastHovered)
        {
            raising = hovered;
            lastHovered = hovered;
        }

        hovered = null;
    }
}

[HarmonyPatch(typeof(GUI), "CallWindowDelegate")]
internal class CTB_GUI_CallWindowDelegate
{
    [HarmonyPrefix]
    internal static void Prefix(int id) => WindowFocus.RecordDrawn(id);
}
