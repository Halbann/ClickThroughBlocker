using UnityEngine;

namespace ClickThroughFix
{
    // This monitor deletes closed windows from the internal list
    // Needed for FocusFollowsWindow only

    [KSPAddon(KSPAddon.Startup.AllGameScenes, false)]
    class CBTGlobalMonitor : MonoBehaviour
    {
        void Start()
        {
            FocusLock.focusLockDict.Clear();
        }

        static internal long globalTimeTics = 0;
        void FixedUpdate()
        {
            globalTimeTics++;

            if (Settings.focusFollowsclick)
            {
                foreach (var w in FocusLock.focusLockDict)
                {
                    if (w.Value.win.lastUpdated < globalTimeTics - 4)
                    {
                        FocusLock.FreeLock(w.Key);
                        w.Value.win.OnDestroy();
                        break;
                    }
                }
            }
        }
    }
}
