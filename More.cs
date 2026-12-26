using System.Collections.Generic; using UnityEngine; using Manager = Il2CppBluey.CollectibleManager;
namespace VanillaX { public partial class Mod {
    readonly HashSet<string> infinite = new HashSet<string>(); bool moon, noStun, stillAnims; float nextFill; Vector3? start;
    void AddMore()
    {
        mods[0].Add(Toggle("Moon jump [Space]", () => moon, () => moon = !moon));
        mods[1].Add(Toggle("No stun", () => noStun, () => noStun = !noStun));
        mods[2].Add(Toggle("Freeze animations", () => stillAnims, () => { stillAnims = !stillAnims; foreach (var a in Object.FindObjectsOfType<Animator>()) a.speed = stillAnims ? 0f : 1f; }));
        mods[4].Add(Button("Return to start", () => { if (start.HasValue) Teleport(start.Value); }));
    }
    void Tick()
    {
        if (player == null) { start = null; return; }
        if (!start.HasValue) start = player.transform.position;
        FunTick(); if (noStun) player.m_playerStunned = false;
        if (moon && !fly && Down(0x20)) Nudge(Vector3.up * 8f * Time.fixedDeltaTime);
        if (Time.unscaledTime < nextFill) return; nextFill = Time.unscaledTime + 0.5f;
        var mgr = Object.FindObjectOfType<Manager>(); if (mgr == null) return;
        foreach (var label in infinite) foreach (var id in groups[label]) mgr.SetCollectible(id, 9999);
    }
    void ResetMore() { ResetFun(); tas = false; infinite.Clear(); moon = noStun = false; if (stillAnims) { stillAnims = false; foreach (var a in Object.FindObjectsOfType<Animator>()) a.speed = 1f; } }
} }


