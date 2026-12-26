using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using MelonLoader;
using UnityEngine;
using Move = Il2CppBluey.PlayerController.PlayerMove;
using Jump = Il2CppBluey.PlayerController.Jump.PlayerJump;
using Controller = Il2CppBluey.PlayerController.PlayerController;

[assembly: MelonInfo(typeof(VanillaX.Mod), "VanillaX", "1.0.0", "you")]
[assembly: MelonGame]

namespace VanillaX
{
    class M
    {
        public string name;
        public Action click, tick;
        public Func<bool> on;
        public Func<float> get;
        public Action<float> set;
        public float min, max;
    }

    public partial class Mod : MelonMod
    {
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
        static bool Down(int k) => Application.isFocused && (GetAsyncKeyState(k) & 0x8000) != 0;
        readonly HashSet<int> held = new HashSet<int>();
        bool Pressed(int k)
        {
            if (!Down(k)) { held.Remove(k); return false; }
            return held.Add(k);
        }

        bool open = true, fly, rainbow, showFps, hideHud, frozen;
        float speed = 1f, jump = 1f, flySpeed = 8f, gameSpeed = 1f, size = 1f, scale = 1f, fov, baseFov;
        int cat, pageNo;
        Controller player;
        Vector3 flyPos, baseSize;
        readonly Vector3?[] slots = new Vector3?[3];
        readonly Dictionary<int, Vector2> moveBase = new Dictionary<int, Vector2>();
        readonly Dictionary<int, float> jumpBase = new Dictionary<int, float>();
        readonly List<Canvas> hidden = new List<Canvas>();
        string[] cats = { "Movement", "Player", "World", "Game", "Teleport/Checkpoints", "Config" };
        List<M>[] mods;
        float nextScan;
        GUIStyle style;

        static M Button(string n, Action a) => new M { name = n, click = a };
        static M Toggle(string n, Func<bool> on, Action a) => new M { name = n, on = on, click = a };
        static M Slider(string n, float min, float max, Func<float> get, Action<float> set) => new M { name = n, min = min, max = max, get = get, set = set };

        void BuildMods()
        {
            var tp = new List<M>();
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                tp.Add(Button("Save slot " + (n + 1), () => { if (player != null) slots[n] = player.transform.position; }));
                tp.Add(Button("Load slot " + (n + 1), () => { if (slots[n].HasValue) Teleport(slots[n].Value); }));
            }
            tp.Add(Button("Teleport forward", () => Nudge(Camera.main != null ? Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized * 5f : Vector3.forward * 5f)));
            tp.Add(Button("Teleport up", () => Nudge(Vector3.up * 4f)));
            tp.Add(Button("Teleport down", () => Nudge(Vector3.down * 4f)));

            mods = new[]
            {
                new List<M> {
                    Toggle("Fly / noclip [F]", () => fly, () => SetFly(!fly)),
                    Slider("Walk speed", 0.5f, 6f, () => speed, v => speed = v),
                    Slider("Jump height", 0.5f, 6f, () => jump, v => jump = v),
                    Slider("Fly speed", 2f, 40f, () => flySpeed, v => flySpeed = v) },
                new List<M> {
                    Slider("Player size", 0.25f, 4f, () => size, SetSize),
                    Toggle("Freeze player", () => frozen, () => { if (player != null) { frozen = !frozen; player.enabled = !frozen && !fly; } }) },
                new List<M> {
                    Slider("Game speed", 0.1f, 5f, () => gameSpeed, v => Time.timeScale = gameSpeed = v),
                    Toggle("Freeze time", () => gameSpeed == 0f, () => Time.timeScale = gameSpeed = gameSpeed == 0f ? 1f : 0f),
                    
                    },
                new List<M> {
                    Slider("Field of view", 20f, 110f, () => fov > 0 ? fov : 60f, v => { if (baseFov == 0 && Camera.main != null) baseFov = Camera.main.fieldOfView; fov = v; }),
                    Toggle("Hide HUD", () => hideHud, ToggleHud),
                    Toggle("FPS and position", () => showFps, () => showFps = !showFps),
                    Button("Unlock frame rate", () => { QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; }),
                    Button("Toggle fullscreen", () => Screen.fullScreen = !Screen.fullScreen) },
                tp,
                new List<M> {
                    Toggle("Rainbow border", () => rainbow, () => rainbow = !rainbow),
                    Slider("Menu size", 0.75f, 2f, () => scale, v => scale = v),
                    Button("Reset all", Reset),
                    Button("Hide menu [Insert]", () => open = false) }
            };
        }

        public override void OnSceneWasLoaded(int index, string name)
        {
            player = null; fly = frozen = hideHud = false; baseFov = fov = 0; size = 1f;
            hidden.Clear(); moveBase.Clear(); jumpBase.Clear();
            Array.Clear(slots, 0, slots.Length);
        }

        void SetFly(bool on)
        {
            if (player == null) { fly = false; return; }
            fly = on;
            flyPos = player.transform.position;
            player.enabled = !on && !frozen;
            var rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = on;
        }

        void Teleport(Vector3 p)
        {
            if (player == null) return;
            var rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.position = p;
            player.transform.position = flyPos = p;
        }
        void Nudge(Vector3 by) { if (player != null) Teleport(player.transform.position + by); }

        void SetSize(float v)
        {
            if (player == null) return;
            if (size == 1f) baseSize = player.transform.localScale;
            size = v;
            player.transform.localScale = baseSize * v;
        }

        void ToggleHud()
        {
            hideHud = !hideHud;
            if (hideHud)
                foreach (var c in UnityEngine.Object.FindObjectsOfType<Canvas>())
                { if (c.enabled) { c.enabled = false; hidden.Add(c); } }
            else
            {
                foreach (var c in hidden) if (c != null) c.enabled = true;
                hidden.Clear();
            }
        }

        void Reset()
        {
            SetFly(false); SetSize(1f);
            if (hideHud) ToggleHud();
            frozen = rainbow = showFps = false; ResetMore();
            if (player != null) player.enabled = true;
            speed = jump = scale = 1f;
            Time.timeScale = gameSpeed = 1f;
            fov = 0;
            if (baseFov > 0 && Camera.main != null) Camera.main.fieldOfView = baseFov;
        }

        public override void OnUpdate()
        {
            if (Pressed(0x2D)) open = !open;
            if (Pressed(0x46)) SetFly(!fly);
            if (open) { Cursor.visible = true; Cursor.lockState = CursorLockMode.None; }

            if (Time.unscaledTime < nextScan) return;
            nextScan = Time.unscaledTime + 0.5f;
            if (player == null) player = UnityEngine.Object.FindObjectOfType<Controller>();

            foreach (var m in Resources.FindObjectsOfTypeAll<Move>())
            {
                int id = m.GetInstanceID();
                if (!moveBase.ContainsKey(id)) moveBase[id] = new Vector2(m.m_maxSpeed, m.m_speed);
                m.m_maxSpeed = moveBase[id].x * speed;
                m.m_speed = moveBase[id].y * speed;
            }
            foreach (var j in Resources.FindObjectsOfTypeAll<Jump>())
            {
                int id = j.GetInstanceID();
                if (!jumpBase.ContainsKey(id)) jumpBase[id] = j.m_jumpHeight;
                j.m_jumpHeight = jumpBase[id] * jump;
            }
        }

        public override void OnLateUpdate()
        {
            var cam = Camera.main;
            if (fov > 0 && cam != null) cam.fieldOfView = fov;
            if (!fly || player == null) return;
            Vector3 fwd = cam != null ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : Vector3.forward;
            Vector3 right = cam != null ? cam.transform.right : Vector3.right;
            Vector3 dir = Vector3.zero;
            if (Down(0x57)) dir += fwd;
            if (Down(0x53)) dir -= fwd;
            if (Down(0x44)) dir += right;
            if (Down(0x41)) dir -= right;
            if (Down(0x20)) dir += Vector3.up;
            if (Down(0x11)) dir -= Vector3.up;
            Teleport(flyPos + dir * flySpeed * Time.unscaledDeltaTime);
        }

        static Color Hex(int v) => new Color((v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f);

        static void Fill(Rect r, Color c, float round) =>
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, round);

        void Label(Rect r, string s, int font = 14)
        {
            style.fontSize = font;
            GUI.Label(r, s, style);
        }

        // Coordinates below are the ones from your editor layout
        bool Btn(Rect r, string s, Color c)
        {
            Fill(r, r.Contains(Event.current.mousePosition) ? Color.Lerp(c, Color.white, 0.2f) : c, 8f);
            Label(r, s);
            return GUI.Button(r, "", GUIStyle.none);
        }

        public override void OnGUI()
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
                style.normal.textColor = Color.white;
            }
            if (showFps)
            {
                string pos = player != null ? player.transform.position.ToString() : "";
                Label(new Rect(10, Screen.height - 30, 360, 24), "FPS " + (int)(1f / Mathf.Max(Time.unscaledDeltaTime, 0.001f)) + "  " + pos);
            }
            TasTick(); Esp(); if (!open) return;

            var old = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(40, 40, 0), Quaternion.identity, new Vector3(scale, scale, 1f));
            Color rim = rainbow ? Color.HSVToRGB(Time.unscaledTime * 0.2f % 1f, 0.8f, 1f) : Hex(0xcfe19d);
            Color panel = Hex(0x2a2344), blue = Hex(0x2700b3);
            Fill(new Rect(-2, -2, 524, 384), rim, 18f);
            Fill(new Rect(0, 0, 520, 380), Hex(0x171327), 16f);
            Fill(new Rect(352, 4, 160, 364), panel, 8f);
            Fill(new Rect(128, 4, 212, 364), panel, 8f);
            Label(new Rect(-36, -4, 160, 36), "VanillaX");
            Label(new Rect(-8, -12, 160, 36), "v1", 8);
            Label(new Rect(352, -4, 160, 36), "Categories");
            Label(new Rect(156, -4, 160, 36), "Modules");

            int[] catY = { 24, 66, 108, 150, 192, 234, 276, 318 };
            for (int i = 0; i < cats.Length; i++)
                if (Btn(new Rect(352, catY[i], 160, 36), cats[i], i == cat ? Hex(0x5a35ff) : blue)) { cat = i; pageNo = 0; }

            var list = mods[cat];
            int pages = (list.Count + 6) / 7;
            if (Btn(new Rect(140, 32, 88, 18), "<< prev", blue)) pageNo = (pageNo + pages - 1) % pages;
            if (Btn(new Rect(240, 32, 88, 18), "next >>", blue)) pageNo = (pageNo + 1) % pages;

            int[] slotY = { 64, 104, 144, 184, 228, 272, 316 };
            for (int i = 0; i < 7 && pageNo * 7 + i < list.Count; i++)
                Draw(list[pageNo * 7 + i], new Rect(148, slotY[i], 176, 32), blue);
            GUI.matrix = old;
        }

        void Draw(M m, Rect r, Color blue)
        {
            if (m.set != null)
            {
                var e = Event.current;
                if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && r.Contains(e.mousePosition))
                    m.set(Mathf.Lerp(m.min, m.max, (e.mousePosition.x - r.x) / r.width));
                Fill(r, Hex(0x171327), 8f);
                Fill(new Rect(r.x, r.y, Mathf.Max(8f, r.width * Mathf.InverseLerp(m.min, m.max, m.get())), r.height), blue, 8f);
                Label(r, m.name + ": " + m.get().ToString("0.0"));
            }
            else if (m.on != null)
            {
                if (Btn(r, m.name + (m.on() ? "  [ON]" : "  [OFF]"), m.on() ? Hex(0x5a35ff) : Hex(0x1e00b3))) m.click();
            }
            else if (Btn(r, m.name, blue)) m.click();
        }
    }
}





