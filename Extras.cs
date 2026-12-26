using System.Collections.Generic; using UnityEngine;
using Manager = Il2CppBluey.CollectibleManager; using Config = Il2CppBluey.CollectibleConfig;
namespace VanillaX { public partial class Mod {
    readonly List<M> items = new List<M>(); int known = -1; float nextItems; bool ghost;
    public override void OnInitializeMelon()
    {
        BuildMods(); AddMore();
        mods[1].Add(Toggle("Hide player", () => ghost, () => { if (player == null) return; ghost = !ghost; foreach (var r in player.GetComponentsInChildren<Renderer>()) r.enabled = !ghost; }));
        mods[3].Add(Toggle("Fog", () => RenderSettings.fog, () => RenderSettings.fog = !RenderSettings.fog));
        mods[3].Add(Toggle("Shadows", () => QualitySettings.shadows != ShadowQuality.Disable, () => QualitySettings.shadows = QualitySettings.shadows == ShadowQuality.Disable ? ShadowQuality.All : ShadowQuality.Disable));
        items.Add(Button("Load a level first", () => { }));
        cats = new[] { "Movement", "Player", "World", "Game", "Teleport/Checkpoints", "Config", "Items" };
        var all = new List<List<M>>(mods); all.Add(items); mods = all.ToArray(); AddFun(); AddTas();
    }
    public override void OnFixedUpdate()
    {
        Tick(); if (Time.unscaledTime < nextItems) return; nextItems = Time.unscaledTime + 1f;
        var found = Resources.FindObjectsOfTypeAll<Config>();
        if (found.Length == 0 || found.Length == known) return;
        known = found.Length; items.Clear();
        foreach (var c in found) AddCurrency(c); if (items.Count == 0) items.Add(Button(string.Concat((char)78,(char)111,(char)110,(char)101), () => { })); } } }



