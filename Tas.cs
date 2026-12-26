using System.Collections.Generic; using UnityEngine; using UnityEngine.UI;
namespace VanillaX { public partial class Mod {
    bool tas; float nextClick, nextJump, nextScanTas; bool loading; readonly HashSet<int> visited = new HashSet<int>();
    void AddTas() => mods[mods.Length - 1].Insert(0, Toggle("TAS auto-run [F8]", () => tas, SetTas));
    void SetTas()
    {
        tas = !tas; nextJump = Time.unscaledTime + 5f; visited.Clear();
        foreach (var label in groups.Keys) { if (tas) infinite.Add(label); else infinite.Remove(label); }
        Time.timeScale = tas ? 3f : gameSpeed;
    }
    void TasTick()
    {
        if (Pressed(0x77)) SetTas();
        if (!tas || Time.unscaledTime < nextClick) return; nextClick = Time.unscaledTime + 0.25f;
        bool scan = Time.unscaledTime >= nextScanTas; Transform exit = null;
        if (scan)
        {
            nextScanTas = Time.unscaledTime + 1f; loading = false;
            foreach (var c in Object.FindObjectsOfType<MonoBehaviour>())
            {
                string type = c.GetIl2CppType().Name;
                if (type == "LevelLoadingScene") loading = true;
                else if (exit == null && (type == "LevelTriggerAction" || type == "LevelUnloadTrigger") && !visited.Contains(c.GetInstanceID())) exit = c.transform;
            }
        }
        Time.timeScale = loading ? 1f : 3f;
        if (loading || player == null) { nextJump = Time.unscaledTime + 5f; return; }
        foreach (var b in Object.FindObjectsOfType<Button>())
        {
            string n = b.name.ToLower();
            if (b.interactable && (n.Contains("continue") || n.Contains("skip"))) b.onClick.Invoke();
        }
        if (exit == null || Time.unscaledTime < nextJump) return; nextJump = Time.unscaledTime + 10f;
        foreach (var c in exit.GetComponents<MonoBehaviour>()) visited.Add(c.GetInstanceID());
        MelonLoader.MelonLogger.Msg("TAS: going to " + exit.name); Teleport(exit.position);
    }
} } 
