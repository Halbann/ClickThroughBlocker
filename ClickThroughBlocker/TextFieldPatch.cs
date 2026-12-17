using HarmonyLib;
using UnityEngine;

namespace ClickThroughFix;

internal static class TextFieldTracker
{
    internal static bool Typing { get; private set; }

    internal static void Record(int id, Rect rect)
    {
        if (GUIUtility.keyboardControl != id)
            return;

        bool clickedOutside = Input.GetMouseButtonDown(0) && !IMGUIWindowTracker.MouseOverAnyWindow()
            && !rect.Contains(Event.current.mousePosition);

        if (clickedOutside)
            GUIUtility.keyboardControl = 0;
        else
            Typing = true;
    }

    internal static void EndFrame() => Typing = false;
}

[HarmonyPatch(typeof(GUI), "HandleTextFieldEventForDesktop")]
internal class CTB_GUI_HandleTextFieldEventForDesktop
{
    [HarmonyPostfix]
    internal static void Postfix(Rect position, int id) => TextFieldTracker.Record(id, position);
}
