using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// CTB's existing InputLockManager-based locks block IMGUI-on-IMGUI and
// IMGUI-on-KSP-input click-through, but they don't reliably block clicks from reaching
// Unity's uGUI EventSystem or the stock Part Action Window. These Harmony patches
// fill that gap by tracking every IMGUI window drawn this frame and short-circuiting
// the click-dispatch paths when the cursor is over any of them. Windows that haven't
// adopted CTB (MechJeb etc., which use plain GUILayout.Window) are protected too.

namespace ClickThroughFix;

[KSPAddon(KSPAddon.Startup.Instantly, true)]
internal class CTBHarmonyLoader : MonoBehaviour
{
    private const string HarmonyId = "ClickThroughFix.CTB";
    private static bool _patched;

    internal void Awake()
    {
        DontDestroyOnLoad(this);
        if (_patched) return;
        _patched = true;
        Settings.Load();
        try
        {
            new Harmony(HarmonyId).PatchAll(typeof(CTBHarmonyLoader).Assembly);
        }
        catch (System.Exception e)
        {
            Debug.LogError("[ClickThroughBlocker]: Harmony patching failed: " + e);
        }
    }
}

// Records the screen-space rect of every IMGUI window drawn this frame.
// Accumulates within a Unity frame across all OnGUI iterations (Layout, Repaint,
// MouseDown, …) — Unity dispatches MouseDown only to the focused window's body,
// so per-iter clearing would lose the rest of the visible windows. Swap to
// lastWindows at each new Unity frame so EventSystem.RaycastAll (running in
// Update before this frame's OnGUI) sees the previous frame's full set.
internal static class IMGUIWindowTracker
{
    private static List<(int id, Rect rect)> drawnWindows = [];
    private static List<(int id, Rect rect)> lastWindows = [];

    public static void Record(int id, Rect rect) => drawnWindows.Add((id, ToScreen(rect)));

    // Transform the returned window rect through the current GUI.matrix so we store
    // actual screen-pixel bounds. KSP applies a UI_SCALE matrix that some mods (KAC)
    // live inside; others (MechJeb) override GUI.matrix and draw in screen coords
    // directly. By transforming through the matrix in effect at return time, the
    // stored rect is always in screen-space and Contains(Input.mousePosition) works
    // for both kinds of mods.
    private static Rect ToScreen(Rect r)
    {
        var m = GUI.matrix;
        Vector3 tl = m.MultiplyPoint3x4(new Vector3(r.xMin, r.yMin, 0f));
        Vector3 br = m.MultiplyPoint3x4(new Vector3(r.xMax, r.yMax, 0f));
        return Rect.MinMaxRect(
            Mathf.Min(tl.x, br.x),
            Mathf.Min(tl.y, br.y),
            Mathf.Max(tl.x, br.x),
            Mathf.Max(tl.y, br.y));
    }

    private static bool MouseOver(Rect screenRect)
    {
        Vector2 mp = Input.mousePosition;
        mp.y = Screen.height - mp.y;
        return screenRect.Contains(mp);
    }

    public static bool MouseOverAnyWindow() => MouseOverAny(lastWindows);

    internal static bool MouseOverDrawnWindow() => MouseOverAny(drawnWindows);

    private static bool MouseOverAny(List<(int id, Rect rect)> windows)
    {
        for (int i = 0; i < windows.Count; i++)
            if (MouseOver(windows[i].rect)) return true;

        return false;
    }

    internal static bool MouseOverDrawnWindow(int id)
    {
        foreach ((int drawnId, Rect rect) in drawnWindows)
            if (drawnId == id && MouseOver(rect)) return true;

        return false;
    }

    internal static void EndFrame()
    {
        (lastWindows, drawnWindows) = (drawnWindows, lastWindows);
        drawnWindows.Clear();
    }
}

// Hook every GUI.Window / GUI.ModalWindow / GUILayout.Window overload so we catch every IMGUI
// window regardless of which entry point the mod used. Double-records for
// GUILayout-routed windows (which internally call GUI.Window) are harmless —
// MouseOverAnyWindow only checks Contains.
[HarmonyPatch]
internal class CTB_TrackIMGUIWindows
{
    [HarmonyTargetMethods]
    internal static IEnumerable<MethodBase> Targets()
    {
        foreach (var t in new[] { typeof(GUI), typeof(GUILayout) })
            foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Static))
                if (m.Name is "Window" or "ModalWindow") yield return m;
    }

    [HarmonyPostfix]
    internal static void Postfix(int id, Rect __result)
    {
        IMGUIWindowTracker.Record(id, __result);
        WindowFocus.RaiseIfEntered(id);
    }
}

// Suppress a uGUI raycaster's hits when the cursor is over a tracked IMGUI mod
// window. Stock KSP uGUI canvases overlap each other constantly (MainCanvas,
// AppCanvas, Editor are all near-full-screen), so any further "is another canvas
// covering us" heuristic just blocks legitimate stock UI clicks.
[HarmonyPatch(typeof(GraphicRaycaster))]
internal class CTB_GraphicRaycaster_Raycast
{
    [HarmonyPrefix]
    [HarmonyPatch("Raycast")]
    [HarmonyPatch(new[] { typeof(PointerEventData), typeof(List<RaycastResult>) })]
    internal static bool Prefix()
    {
        return !IMGUIWindowTracker.MouseOverAnyWindow();
    }
}

// Right-click on a part runs UIPartActionController.MouseClickCoroutine which opens
// or closes the PAW. Bail when the cursor is over an IMGUI window so a
// right-click meant for the mod window doesn't also pop up the PAW behind it.
[HarmonyPatch(typeof(UIPartActionController))]
internal class CTB_UIPartActionController_MouseClickCoroutine
{
    [HarmonyPrefix]
    [HarmonyPatch("MouseClickCoroutine")]
    internal static bool Prefix(ref IEnumerator __result)
    {
        if (IMGUIWindowTracker.MouseOverAnyWindow())
        {
            __result = NoOp();
            return false;
        }
        return true;
    }

    private static IEnumerator NoOp() { yield break; }
}
