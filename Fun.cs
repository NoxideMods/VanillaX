using System; using System.Collections.Generic; using UnityEngine; using Pickup = Il2CppBluey.PickupCollector;
namespace VanillaX { public partial class Mod {
    bool esp, magnet, hole, disco, night, dash, rewind, bullet, slowed; float nextPick; Vector3 prev, heading = Vector3.forward;
    Pickup[] picks = new Pickup[0]; readonly List<Vector3> trail = new List<Vector3>(); readonly Dictionary<Light, Color> lit = new Dictionary<Light, Color>();
    void AddFun()
    {
        var f = new List<M> {
            Toggle("Collectible ESP", () => esp, () => esp = !esp), Toggle("Magnet", () => magnet, () => magnet = !magnet),
            Button("Vacuum all pickups", () => { if (player != null) foreach (var p in picks) if (p != null) p.transform.position = player.transform.position; }),
            Button("Go to nearest pickup", Nearest),
            Button("Giant pickups", () => { foreach (var p in picks) if (p != null) p.transform.localScale *= 2f; }),
            Toggle("Black hole", () => hole, () => hole = !hole),
            Button("Explode objects", () => { if (player != null) foreach (var r in UnityEngine.Object.FindObjectsOfType<Rigidbody>()) if (r.gameObject != player.gameObject) r.AddExplosionForce(15f, player.transform.position, 15f, 2f, ForceMode.VelocityChange); }),
            Toggle("Dash [Q]", () => dash, () => dash = !dash), Toggle("Rewind [hold R]", () => rewind, () => { rewind = !rewind; trail.Clear(); }),
            Toggle("Bullet time [hold Shift]", () => bullet, () => bullet = !bullet),
            Toggle("Disco lights", () => disco, () => { disco = !disco; if (!disco) Lights(1f); }),
            Toggle("Night mode", () => night, () => { night = !night; Lights(night ? 0.2f : 5f); }) };
        Array.Resize(ref cats, cats.Length + 1); cats[cats.Length - 1] = "Fun"; Array.Resize(ref mods, mods.Length + 1); mods[mods.Length - 1] = f;
    }
} }
