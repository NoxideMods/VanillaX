using System.Collections.Generic; using UnityEngine; using Config = Il2CppBluey.CollectibleConfig; using Manager = Il2CppBluey.CollectibleManager;
namespace VanillaX { public partial class Mod {
    readonly Dictionary<string, HashSet<string>> groups = new Dictionary<string, HashSet<string>>();
    void AddCurrency(Config c)
    {
        string id = c.m_collectibleId, icon = c.m_collectibleIcon != null ? c.m_collectibleIcon.name.ToLower() : "";
        string label = icon.Contains("bead") ? "Beads" : icon.Contains("candy") ? "Lollies" : id.StartsWith("ProgressionCollectible") ? "Goose Food" : null;
        if (label == null) return;
        if (!groups.ContainsKey(label)) groups[label] = new HashSet<string>();
        groups[label].Add(id);
        if (items.Exists(m => m.name == "+10 " + label)) return;
        AddInfinite(label); foreach (int n in new[] { 10, 100 }) { int amount = n; items.Add(Button("+" + amount + " " + label, () => { var mgr = Object.FindObjectOfType<Manager>(); if (mgr == null) return; foreach (var key in groups[label]) mgr.AddCollectible(key, amount); })); }
    }
} } 

