using System.Collections.Generic;

namespace ClickThroughFix
{
    internal class FocusLock
    {
        internal static Dictionary<string, FocusLock> focusLockDict = new Dictionary<string, FocusLock>();

        internal ClickThruBlocker.CTBWin win;

        internal FocusLock(ClickThruBlocker.CTBWin win)
        {
            this.win = win;
        }

        internal static void SetLock(string lockName, ClickThruBlocker.CTBWin win)
        {
            if (HighLogic.LoadedSceneIsEditor)
                EditorLogic.fetch.Lock(true, true, true, lockName);
            else
                InputLockManager.SetControlLock(ControlTypes.ALLBUTCAMERAS, lockName);

            if (!focusLockDict.ContainsKey(lockName))
                focusLockDict.Add(lockName, new FocusLock(win));
        }
        internal static void FreeLock(string lockName)
        {
            focusLockDict.Remove(lockName);
            // flight
            if (!HighLogic.LoadedSceneIsEditor)
                InputLockManager.RemoveControlLock(lockName);
            else
                EditorLogic.fetch.Unlock(lockName);
        }
    }

}
