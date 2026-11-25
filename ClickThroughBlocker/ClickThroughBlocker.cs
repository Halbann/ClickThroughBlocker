using System.Collections.Generic;
using UnityEngine;
using KSP.UI.Screens;

namespace ClickThroughFix
{

    public static class ClickThruBlocker
    {
        internal static Dictionary<int, CTBWin> winList = new Dictionary<int, CTBWin>();


        // Most of this is from JanitorsCloset, ImportExportSelect.cs

        public class CTBWin
        {
            internal int id;

            internal bool weLockedEditorInputs = false;
            internal bool weLockedFlightInputs = false;
            internal string lockName;
            internal long lastLockCycle;
            internal double lastUpdated = 0;


            public CTBWin(int id, Rect screenRect, string winName, string lockName)
            {
                this.id = id;
                this.lockName = lockName;
                lastUpdated = CBTGlobalMonitor.globalTimeTics;
            }

            public void SetLockString(string s)
            {
                this.lockName = s;
            }

            static Vector2 mousePos = new Vector2();
            public static bool MouseIsOverWindow(Rect rect)
            {
                mousePos.x = Input.mousePosition.x;
                mousePos.y = Screen.height - Input.mousePosition.y;
                return rect.Contains(mousePos);
            }


            internal static int activeBlockerCnt = 0;
            internal static List<Part> selectedParts = null;

            //Lifted this more or less directly from the Kerbal Engineer source. Thanks cybutek!
            internal void PreventEditorClickthrough(Rect r)
            {
                if (lockName == null || EditorLogic.fetch == null)
                    return;
                bool mouseOverWindow = MouseIsOverWindow(r);
                if (Settings.focusFollowsclick)
                {
                    bool mouseClicked = Input.GetMouseButton(0) || Input.GetMouseButton(1);
                    if (mouseClicked)
                    {
                        if (mouseOverWindow)
                        {
                            if (!weLockedEditorInputs)
                            {
                                FocusLock.SetLock(lockName, win);
                                weLockedEditorInputs = true;
                                activeBlockerCnt++;
                                selectedParts = EditorActionGroups.Instance.GetSelectedParts();
                            }
                            return;
                        }
                        else
                        {
                            if (weLockedEditorInputs)
                            {
                                FocusLock.FreeLock(lockName);
                                weLockedEditorInputs = false;
                                activeBlockerCnt--;
                            }
                        }

                    }
                }
                else
                {
                    if (mouseOverWindow)
                    {
                        if (!weLockedEditorInputs)
                        {
                            FocusLock.SetLock(lockName, win);
                            weLockedEditorInputs = true;
                            activeBlockerCnt++;
                            selectedParts = EditorActionGroups.Instance.GetSelectedParts();
                        }
                        lastLockCycle = OnGUILoopCount.GetOnGUICnt();
                        return;
                    }

                    if (!weLockedEditorInputs) return;
                    FocusLock.FreeLock(lockName);

                    weLockedEditorInputs = false;
                    activeBlockerCnt--;
                }
            }

            // Following lifted from MechJeb
            internal void PreventInFlightClickthrough(Rect r)
            {
                bool mouseOverWindow = MouseIsOverWindow(r);
                //
                // This section for the Click to Focus option
                //
                if (Settings.focusFollowsclick)
                {
                    bool mouseClicked = Input.GetMouseButton(0) || Input.GetMouseButton(1);
                    if (mouseClicked)
                    {
                        if (mouseOverWindow)
                        {
                            if (!weLockedFlightInputs && !Input.GetMouseButton(1) && lockName != null)
                            {
                                FocusLock.SetLock(lockName, win);
                                weLockedFlightInputs = true;
                            }
                        }
                        else
                        {
                            if (weLockedFlightInputs && lockName != null)
                            {
                                FocusLock.FreeLock(lockName);
                                weLockedFlightInputs = false;
                            }
                        }
                    }
                }
                else
                {
                    //
                    // This section for the Focus Follows Mouse option
                    //
                    if (mouseOverWindow)
                    {
                        if (!weLockedFlightInputs && !Input.GetMouseButton(1) && lockName != null)
                        {
                            FocusLock.SetLock(lockName, win);
                            weLockedFlightInputs = true;

                        }
                        if (weLockedFlightInputs)
                            lastLockCycle = OnGUILoopCount.GetOnGUICnt();
                    }
                    if (weLockedFlightInputs && !mouseOverWindow && lockName != null)
                    {
                        FocusLock.FreeLock(lockName);
                        weLockedFlightInputs = false;
                    }
                }
            }

            internal void OnDestroy()
            {
                winList.Remove(id);
                if (lockName != null)
                {
                    if (HighLogic.LoadedSceneIsEditor)
                        EditorLogic.fetch.Unlock(lockName);
                    else
                        InputLockManager.RemoveControlLock(lockName);
                }
                if (EditorLogic.fetch != null && weLockedEditorInputs)
                {
                    weLockedEditorInputs = false;
                    activeBlockerCnt--;
                }
                if (weLockedFlightInputs)
                {
                    weLockedFlightInputs = false;
                }
            }
        }
        // This is outside the UpdateList method for runtime optimization
        static CTBWin win = null;
        private static Rect UpdateList(int id, Rect rect, string text)
        {
            win = null;
            if (!winList.TryGetValue(id, out win))
            {
                win = new CTBWin(id, rect, text, text);
                winList.Add(id, win);
            }

            if (HighLogic.LoadedSceneIsEditor)
            {
                win.PreventEditorClickthrough(rect);
                win.lastUpdated = CBTGlobalMonitor.globalTimeTics;
            }
            else
                win.lastUpdated = CBTGlobalMonitor.globalTimeTics;
            if (HighLogic.LoadedSceneIsFlight || HighLogic.LoadedSceneHasPlanetarium)
                win.PreventInFlightClickthrough(rect);

            return rect;
        }

        // Returns true when the cursor is over any IMGUI window drawn this frame.
        // The set of rects is populated from Harmony postfixes on every
        // GUILayout.Window / GUI.Window overload (see HarmonyPatches.cs), so this
        // covers both CTB-wrapped windows and plain mod windows that haven't adopted
        // CTB (MechJeb, etc.). Used by the click-blocking Harmony patches.
        public static bool MouseOverAnyWindow()
        {
            return IMGUIWindowTracker.MouseOverAnyWindow();
        }

        // This is outside all the GuiLayoutWindow methods for runtime optimization
        static Rect r;
        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, string text, GUIStyle style, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, text, style, options);

            return UpdateList(id, r, text);
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, string text, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, text, options);

            return UpdateList(id, r, text);
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, GUIContent content, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, content, options);

            return UpdateList(id, r, id.ToString());
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, GUI.WindowFunction func, Texture image, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, image, options);

            return UpdateList(id, r, id.ToString());
        }

        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image, GUIStyle style)
        {
            r = GUI.Window(id, clientRect, func, image, style);

            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, string text, GUIStyle style)
        {
            r = GUI.Window(id, clientRect, func, text, style);

            return UpdateList(id, r, text);
        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent content)
        {
            r = GUI.Window(id, clientRect, func, content);

            return UpdateList(id, r, id.ToString());

        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, Texture image)
        {
            r = GUI.Window(id, clientRect, func, image);

            return UpdateList(id, r, id.ToString());

        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, string text)
        {
            r = GUI.Window(id, clientRect, func, text);

            return UpdateList(id, r, text);
        }
        public static Rect GUIWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent title, GUIStyle style)
        {
            r = GUI.Window(id, clientRect, func, title, style);

            return UpdateList(id, r, title.ToString());
        }

        public static Rect GUILayoutWindow(int id, Rect screenRect, UnityEngine.GUI.WindowFunction func, Texture image, GUIStyle style, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, image, style, options);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUILayoutWindow(int id, Rect screenRect, UnityEngine.GUI.WindowFunction func, GUIContent content, GUIStyle style, params GUILayoutOption[] options)
        {
            r = GUILayout.Window(id, screenRect, func, content, style, options);
            return UpdateList(id, r, id.ToString());
        }

        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, string text)
        {
            r = GUI.ModalWindow(id, clientRect, func, text);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, Texture image)
        {
            r = GUI.ModalWindow(id, clientRect, func, image);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, GUIContent content)
        {
            r = GUI.ModalWindow(id, clientRect, func, content);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, string text, GUIStyle style)
        {
            r = GUI.ModalWindow(id, clientRect, func, text, style);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, Texture image, GUIStyle style)
        {
            r = GUI.ModalWindow(id, clientRect, func, image, style);
            return UpdateList(id, r, id.ToString());
        }
        public static Rect GUIModalWindow(int id, Rect clientRect, UnityEngine.GUI.WindowFunction func, GUIContent content, GUIStyle style)
        {
            r = GUI.ModalWindow(id, clientRect, func, content, style);
            return UpdateList(id, r, id.ToString());
        }
    }
}
