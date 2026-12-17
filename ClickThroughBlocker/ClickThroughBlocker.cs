using System;
using UnityEngine;

namespace ClickThroughFix;

[Obsolete("Input is blocked by IMGUI windows automatically. Use GUI.Window, GUILayout.Window or GUI.ModalWindow instead.")]
public static class ClickThruBlocker
{
    public class CTBWin
    {
        public CTBWin(int id, Rect screenRect, string winName, string lockName) { }

        public void SetLockString(string s) { }

        public static bool MouseIsOverWindow(Rect rect)
        {
            Vector2 mousePos = Input.mousePosition;
            mousePos.y = Screen.height - mousePos.y;

            return rect.Contains(mousePos);
        }
    }

    // Returns true when the cursor is over any IMGUI window drawn this frame.
    public static bool MouseOverAnyWindow() => IMGUIWindowTracker.MouseOverAnyWindow();

    #region Window Wrappers

    public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, string text, GUIStyle style, params GUILayoutOption[] options) =>
        GUILayout.Window(id, screenRect, func, text, style, options);

    public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, string text, params GUILayoutOption[] options) =>
        GUILayout.Window(id, screenRect, func, text, options);

    public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, GUIContent content, params GUILayoutOption[] options) =>
        GUILayout.Window(id, screenRect, func, content, options);

    public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, Texture image, params GUILayoutOption[] options) =>
        GUILayout.Window(id, screenRect, func, image, options);

    public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, Texture image, GUIStyle style, params GUILayoutOption[] options) =>
        GUILayout.Window(id, screenRect, func, image, style, options);

    public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, GUIContent content, GUIStyle style, params GUILayoutOption[] options) =>
        GUILayout.Window(id, screenRect, func, content, style, options);

    public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image, GUIStyle style) =>
        GUI.Window(id, clientRect, func, image, style);

    public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, string text, GUIStyle style) =>
        GUI.Window(id, clientRect, func, text, style);

    public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent content) =>
        GUI.Window(id, clientRect, func, content);

    public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image) =>
        GUI.Window(id, clientRect, func, image);

    public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, string text) =>
        GUI.Window(id, clientRect, func, text);

    public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent title, GUIStyle style) =>
        GUI.Window(id, clientRect, func, title, style);

    public static Rect GUIModalWindow(int id, Rect clientRect, GUI.WindowFunction func, string text) =>
        GUI.ModalWindow(id, clientRect, func, text);

    public static Rect GUIModalWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image) =>
        GUI.ModalWindow(id, clientRect, func, image);

    public static Rect GUIModalWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent content) =>
        GUI.ModalWindow(id, clientRect, func, content);

    public static Rect GUIModalWindow(int id, Rect clientRect, GUI.WindowFunction func, string text, GUIStyle style) =>
        GUI.ModalWindow(id, clientRect, func, text, style);

    public static Rect GUIModalWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image, GUIStyle style) =>
        GUI.ModalWindow(id, clientRect, func, image, style);

    public static Rect GUIModalWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent content, GUIStyle style) =>
        GUI.ModalWindow(id, clientRect, func, content, style);

    #endregion
}
