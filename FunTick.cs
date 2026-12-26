using UnityEngine; using Pickup = Il2CppBluey.PickupCollector;
namespace VanillaX { public partial class Mod {
    void Lights(float mult) { foreach (var l in Object.FindObjectsOfType<Light>()) { if (mult != 1f) l.intensity *= mult; else if (lit.ContainsKey(l)) l.color = lit[l]; } if (mult == 1f) lit.Clear(); }
    void Nearest()
    {
        if (player == null) return; Transform best = null; float d = float.MaxValue; Vector3 me = player.transform.position;
        foreach (var p in picks) { if (p == null) continue; float x = Vector3.Distance(me, p.transform.position); if (x < d && x > 1f) { d = x; best = p.transform; } }
        if (best != null) Teleport(best.position + Vector3.up);
    }
    void FunTick()
    {
        Vector3 me = player.transform.position;
        if (Time.unscaledTime >= nextPick) { nextPick = Time.unscaledTime + 1f; picks = Object.FindObjectsOfType<Pickup>(); }
        if (magnet) foreach (var p in picks) if (p != null && Vector3.Distance(me, p.transform.position) < 12f) p.transform.position = Vector3.MoveTowards(p.transform.position, me, 15f * Time.fixedDeltaTime);
        if (hole) foreach (var r in Object.FindObjectsOfType<Rigidbody>()) if (r.gameObject != player.gameObject && !r.isKinematic) r.AddForce((me - r.position).normalized * 30f, ForceMode.Acceleration);
        if (disco) foreach (var l in Object.FindObjectsOfType<Light>()) { if (!lit.ContainsKey(l)) lit[l] = l.color; l.color = Color.HSVToRGB((Time.unscaledTime * 0.7f) % 1f, 0.9f, 1f); }
        Vector3 step = me - prev; step.y = 0f; if (step.sqrMagnitude > 0.0004f) heading = step.normalized; prev = me;
        if (dash && Pressed(0x51)) Teleport(me + heading * 4f);
        if (rewind && Down(0x52)) { if (trail.Count > 0) { Teleport(trail[trail.Count - 1]); trail.RemoveAt(trail.Count - 1); } }
        else if (rewind) { if (trail.Count > 0 && Vector3.Distance(me, trail[trail.Count - 1]) > 5f) trail.Clear(); trail.Add(me); if (trail.Count > 600) trail.RemoveAt(0); }
        bool slow = bullet && Down(0x10); if (slow != slowed) { slowed = slow; Time.timeScale = slow ? 0.3f : gameSpeed; }
    }
    void Esp()
    {
        var cam = Camera.main; if (!esp || cam == null) return;
        foreach (var p in picks) { if (p == null) continue; var s = cam.WorldToScreenPoint(p.transform.position); if (s.z > 0f) { float y = Screen.height - s.y; Fill(new Rect(s.x - 6, y - 6, 12, 12), Color.yellow, 6f); Label(new Rect(s.x - 40, y + 6, 80, 18), (int)s.z + "m", 12); } }
    }
    void ResetFun() { esp = magnet = hole = dash = rewind = bullet = false; if (disco) { disco = false; Lights(1f); } if (night) { night = false; Lights(5f); } }
} }

