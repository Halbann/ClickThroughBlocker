using System.Collections;
using UnityEngine;

namespace ClickThroughFix;

internal static class WindowLock
{
    const string lockName = "ClickThroughBlocker";

    const ControlTypes mouseControls = ControlTypes.ACTIONS_ALL | ControlTypes.EDITOR_PAD_PICK_PLACE | ControlTypes.EDITOR_PAD_PICK_COPY |
        ControlTypes.EDITOR_GIZMO_TOOLS | ControlTypes.EDITOR_ROOT_REFLOW | ControlTypes.KSC_FACILITIES | ControlTypes.GUI | ControlTypes.MAP_UI |
        ControlTypes.CAMERACONTROLS;

    static bool mouseBlocked;

    internal static bool MouseOverWindow { get; private set; }

    internal static void EndFrame()
    {
        ControlTypes wanted = WantedLock();

        if (InputLockManager.GetControlLock(lockName) == wanted)
            return;

        if (wanted == ControlTypes.None)
            InputLockManager.RemoveControlLock(lockName);
        else
            InputLockManager.SetControlLock(wanted, lockName);
    }

    static ControlTypes WantedLock()
    {
        MouseOverWindow = IMGUIWindowTracker.MouseOverDrawnWindow();

        // Is a camera drag that started outside the window still going?
        bool dragging = !mouseBlocked && (Input.GetMouseButton(1) || Input.GetMouseButton(2));
        mouseBlocked = MouseOverWindow && !dragging;

        ControlTypes wanted = ControlTypes.None;

        if (mouseBlocked && (HighLogic.LoadedSceneIsEditor || HighLogic.LoadedSceneHasPlanetarium))
            wanted |= mouseControls;

        if (TextFieldTracker.Typing)
            wanted |= ControlTypes.KEYBOARDINPUT;

        return wanted;
    }
}

[KSPAddon(KSPAddon.Startup.Instantly, true)]
class WindowLockDriver : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(this);
        StartCoroutine(EndFrames());
    }

    IEnumerator EndFrames()
    {
        WaitForEndOfFrame endOfFrame = new();

        while (true)
        {
            yield return endOfFrame;

            // After OnGUI has drawn every window.
            WindowLock.EndFrame();
            WindowFocus.EndFrame();
            IMGUIWindowTracker.EndFrame();
            TextFieldTracker.EndFrame();
        }
    }
}
