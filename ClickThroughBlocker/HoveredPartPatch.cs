using HarmonyLib;

namespace ClickThroughFix;

// Part highlighting, double click targeting and the action group part selector ignore input locks.
// Clear the hovered part right after the mouse update, if the mouse is over a window.
[HarmonyPatch(typeof(Mouse), "Update")]
internal class CTB_Mouse_Update
{
    [HarmonyPostfix]
    internal static void Postfix()
    {
        if (WindowLock.MouseOverWindow)
            Mouse.HoveredPart = null;
    }
}
