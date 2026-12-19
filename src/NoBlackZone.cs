// NoBlackZone: perfiles de brillo/contraste/gamma por monitor, con teclas globales.
// Solo usa la curva de gamma de Windows (SetDeviceGammaRamp). No toca ningun juego.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("NoBlackZone")]
[assembly: AssemblyVersion("1.1.0.0")]

namespace NoBlackZone
{
    public class Profile
    {
        public string Name { get; set; }
        public int Brightness { get; set; }   // -100..100
        public int Contrast { get; set; }     // -100..99
        public double Gamma { get; set; }     // 0.50..4.00
        public int Mods { get; set; }         // 1=Alt 2=Ctrl 4=Shift
        public int Key { get; set; }
        public Profile() { Name = "Perfil"; Gamma = 1.0; }
        public Profile Clone() { return (Profile)MemberwiseClone(); }
        public override string ToString() { return Name; }
    }

    public class Config
    {
        public List<Profile> Profiles { get; set; }
        public string Monitor { get; set; }        // "*" = todos; si no, ruta del monitor
        public string MonitorName { get; set; }
        public bool Auto { get; set; }
        public string AutoProcess { get; set; }
        public string AutoProfile { get; set; }
        public bool KeepApplied { get; set; }
        public bool LivePreview { get; set; }
        public bool ShowNotice { get; set; }
        public int NoticePlace { get; set; }           // indice de Notice.Places
        public bool HdrOffInGame { get; set; }
        public bool HdrRestoreAfter { get; set; }
        public List<string> HdrPending { get; set; }   // monitores cuyo HDR apago la app y hay que devolver

        public Config()
        {
            Profiles = new List<Profile>();
            Monitor = ""; MonitorName = "";
            AutoProcess = "EscapeFromTarkov"; AutoProfile = "";
            KeepApplied = true; LivePreview = true; HdrOffInGame = true; HdrRestoreAfter = true; ShowNotice = true; HdrPending = new List<string>();
        }

        public static string FilePath
        {
            get { return Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "NoBlackZone.json"); }
        }

        public static Config Defaults()
        {
            // Valores importados de RivaTuner (gamma 50/60/65 => 1.0/2.0/2.5)
            var c = new Config();
            c.Profiles.Add(new Profile { Name = "NORMAL", Mods = 3, Key = (int)Keys.D0 });
            c.Profiles.Add(new Profile { Name = "LOW", Contrast = 5, Gamma = 2.0, Mods = 3, Key = (int)Keys.D9 });
            c.Profiles.Add(new Profile { Name = "FULL", Contrast = 5, Gamma = 2.5, Mods = 3, Key = (int)Keys.D8 });
            c.AutoProfile = "LOW";
            return c;
        }

        public static Config Load()
        {
            if (!File.Exists(FilePath)) return Defaults();
            try
            {
                var c = new JavaScriptSerializer().Deserialize<Config>(File.ReadAllText(FilePath, Encoding.UTF8));
                if (c == null || c.Profiles == null || c.Profiles.Count == 0) throw new InvalidDataException();
                if (c.HdrPending == null) c.HdrPending = new List<string>();
                foreach (var p in c.Profiles)
                {
                    p.Brightness = Math.Max(-100, Math.Min(100, p.Brightness));
                    p.Contrast = Math.Max(-100, Math.Min(99, p.Contrast));
                    p.Gamma = Math.Max(0.5, Math.Min(4.0, p.Gamma));
                }
                return c;
            }
            catch (Exception)
            {
                // No se pierde el archivo danado: se aparta y se empieza con los valores iniciales
                try { File.Copy(FilePath, FilePath + ".danado", true); } catch (Exception) { }
                return Defaults();
            }
        }

        public void Save()
        {
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, new JavaScriptSerializer().Serialize(this), Encoding.UTF8);
            if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null); else File.Move(tmp, FilePath);
        }
    }

    public class MonitorInfo
    {
        public string Gdi;    // \\.\DISPLAY2 (puede cambiar)
        public string Id;     // ruta estable: \\?\DISPLAY#PHLC266#...
        public string Name;
        public bool Primary;
        public string Model { get { return ModelOf(Id); } }
        public static string ModelOf(string id)
        {
            var parts = (id ?? "").Split('#');
            return parts.Length > 1 ? parts[1] : "";
        }
        public override string ToString() { return Name + (Primary ? "  (principal)" : ""); }
    }

    public static class Display
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct DISPLAY_DEVICE
        {
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
            public int StateFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceID;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
        }
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern bool EnumDisplayDevices(string dev, uint i, ref DISPLAY_DEVICE d, uint flags);
        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr CreateDC(string drv, string dev, string o, IntPtr init);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr h);
        [DllImport("gdi32.dll")] static extern bool SetDeviceGammaRamp(IntPtr h, ushort[] r);
        [DllImport("gdi32.dll")] static extern bool GetDeviceGammaRamp(IntPtr h, [Out] ushort[] r);

        static readonly Dictionary<string, string> names = new Dictionary<string, string>();

        public static List<MonitorInfo> List()
        {
            var list = new List<MonitorInfo>();
            for (uint i = 0; ; i++)
            {
                var d = new DISPLAY_DEVICE(); d.cb = Marshal.SizeOf(d);
                if (!EnumDisplayDevices(null, i, ref d, 0)) break;
                if ((d.StateFlags & 1) == 0) continue;
                var m = new DISPLAY_DEVICE(); m.cb = Marshal.SizeOf(m);
                if (!EnumDisplayDevices(d.DeviceName, 0, ref m, 1)) continue;
                list.Add(new MonitorInfo { Gdi = d.DeviceName, Id = m.DeviceID, Primary = (d.StateFlags & 4) != 0 });
            }
            foreach (var m in list) if (!names.ContainsKey(m.Id)) { LoadNames(); break; }
            foreach (var m in list)
            {
                string n;
                if (!names.TryGetValue(m.Id, out n)) { n = m.Model.Length > 0 ? m.Model : m.Gdi; names[m.Id] = n; }
                m.Name = n;
            }
            return list;
        }

        static void LoadNames()
        {
            try
            {
                using (var s = new ManagementObjectSearcher(@"root\wmi", "SELECT InstanceName, UserFriendlyName FROM WmiMonitorID"))
                    foreach (ManagementObject o in s.Get())
                    {
                        var raw = o["UserFriendlyName"] as ushort[];
                        if (raw == null) continue;
                        var sb = new StringBuilder();
                        foreach (ushort c in raw) if (c != 0) sb.Append((char)c);
                        string inst = (string)o["InstanceName"];           // DISPLAY\PHLC266\5&..&UID4355_0
                        int u = inst.LastIndexOf('_');
                        if (u > 0) inst = inst.Substring(0, u);
                        string key = inst.Replace('\\', '#');
                        pending[key.ToUpperInvariant()] = sb.ToString().Trim();
                    }
            }
            catch (Exception) { }
            foreach (var m in RawIds())
                foreach (var kv in pending)
                    if (kv.Value.Length > 0 && m.ToUpperInvariant().Contains(kv.Key)) names[m] = kv.Value;
        }
        static readonly Dictionary<string, string> pending = new Dictionary<string, string>();

        static List<string> RawIds()
        {
            var r = new List<string>();
            for (uint i = 0; ; i++)
            {
                var d = new DISPLAY_DEVICE(); d.cb = Marshal.SizeOf(d);
                if (!EnumDisplayDevices(null, i, ref d, 0)) break;
                if ((d.StateFlags & 1) == 0) continue;
                var m = new DISPLAY_DEVICE(); m.cb = Marshal.SizeOf(m);
                if (EnumDisplayDevices(d.DeviceName, 0, ref m, 1)) r.Add(m.DeviceID);
            }
            return r;
        }

        // Busca primero la ruta exacta; si el cable o el driver la cambian, el mismo modelo.
        public static List<MonitorInfo> Resolve(string id, List<MonitorInfo> all)
        {
            if (id == "*") return all;
            var r = all.FindAll(m => string.Equals(m.Id, id, StringComparison.OrdinalIgnoreCase));
            if (r.Count > 0) return r;
            string model = MonitorInfo.ModelOf(id);
            r = all.FindAll(m => model.Length > 0 && string.Equals(m.Model, model, StringComparison.OrdinalIgnoreCase));
            return r.Count == 1 ? r : new List<MonitorInfo>();
        }

        // Misma formula que RivaTuner 2.24: contraste, despues gamma, despues brillo.
        public static ushort[] Ramp(Profile p)
        {
            var r = new ushort[768];
            for (int i = 0; i < 256; i++)
            {
                double v = i;
                if (p.Contrast < 0) v = (i - 128) * (p.Contrast + 128) / 128.0 + 128;
                else if (p.Contrast > 0) v = (i - 127) * 127.0 / (127 - Math.Min(99, p.Contrast)) + 127;
                v = Math.Pow(Math.Max(0, v) / 255.0, 1.0 / p.Gamma) * 255.0 + p.Brightness;
                v = Math.Max(0, Math.Min(255, v));
                r[i] = r[i + 256] = r[i + 512] = (ushort)Math.Round(v * 257);
            }
            return r;
        }

        public static bool Set(string gdi, ushort[] ramp)
        {
            IntPtr h = CreateDC(null, gdi, null, IntPtr.Zero);
            if (h == IntPtr.Zero) return false;
            try { return SetDeviceGammaRamp(h, ramp); } finally { DeleteDC(h); }
        }

        public static ushort[] Get(string gdi)
        {
            IntPtr h = CreateDC(null, gdi, null, IntPtr.Zero);
            if (h == IntPtr.Zero) return null;
            try { var r = new ushort[768]; return GetDeviceGammaRamp(h, r) ? r : null; } finally { DeleteDC(h); }
        }

        public static bool Same(ushort[] a, ushort[] b)
        {
            if (a == null || b == null) return false;
            for (int i = 0; i < 768; i++) if (Math.Abs(a[i] - b[i]) > 512) return false;
            return true;
        }
    }

    // HDR de Windows por monitor (DisplayConfig). Usa la API de Windows 11 24H2 y, si no existe, la anterior.
    public static class Hdr
    {
        [DllImport("user32.dll")] static extern int GetDisplayConfigBufferSizes(uint f, out uint p, out uint m);
        [DllImport("user32.dll")] static extern int QueryDisplayConfig(uint f, ref uint p, byte[] pa, ref uint m, byte[] ma, IntPtr z);
        [DllImport("user32.dll")] static extern int DisplayConfigGetDeviceInfo(byte[] b);
        [DllImport("user32.dll")] static extern int DisplayConfigSetDeviceInfo(byte[] b);

        static byte[] Packet(int type, int size, byte[] target)
        {
            var b = new byte[size];
            BitConverter.GetBytes(type).CopyTo(b, 0); BitConverter.GetBytes(size).CopyTo(b, 4); target.CopyTo(b, 8);
            return b;
        }

        // adaptador + id de la salida a la que esta conectado el monitor
        static byte[] Target(string monitorId)
        {
            uint p, m;
            if (GetDisplayConfigBufferSizes(2, out p, out m) != 0) return null;
            var pa = new byte[p * 72]; var ma = new byte[m * 64];
            if (QueryDisplayConfig(2, ref p, pa, ref m, ma, IntPtr.Zero) != 0) return null;
            for (int i = 0; i < p; i++)
            {
                var t = new byte[12]; Array.Copy(pa, i * 72 + 20, t, 0, 12);
                var n = Packet(2, 420, t);
                if (DisplayConfigGetDeviceInfo(n) == 0 &&
                    string.Equals(Encoding.Unicode.GetString(n, 164, 256).TrimEnd('\0'), monitorId, StringComparison.OrdinalIgnoreCase)) return t;
            }
            return null;
        }

        // true = activado, false = desactivado, null = no compatible
        public static bool? Get(string monitorId)
        {
            var t = Target(monitorId); if (t == null) return null;
            var b = Packet(15, 36, t);
            if (DisplayConfigGetDeviceInfo(b) == 0)
            {
                uint v = BitConverter.ToUInt32(b, 20);
                if ((v & 0x10) == 0) return null;
                return (v & 0x20) != 0;
            }
            b = Packet(9, 32, t);
            if (DisplayConfigGetDeviceInfo(b) != 0 || (b[20] & 1) == 0) return null;
            return (b[20] & 2) != 0;
        }

        public static bool Set(string monitorId, bool on)
        {
            var t = Target(monitorId); if (t == null) return false;
            var b = Packet(16, 24, t); b[20] = (byte)(on ? 1 : 0);
            if (DisplayConfigSetDeviceInfo(b) != 0)
            {
                b = Packet(10, 24, t); b[20] = (byte)(on ? 1 : 0);
                if (DisplayConfigSetDeviceInfo(b) != 0) return false;
            }
            return Get(monitorId) == on;
        }
    }

    public class HotkeyWindow : NativeWindow, IDisposable
    {
        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint vk);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
        int count;
        public Action<int> Pressed;
        public HotkeyWindow() { CreateHandle(new CreateParams()); }
        public List<string> Register(List<Profile> ps)
        {
            Clear();
            var failed = new List<string>();
            for (int i = 0; i < ps.Count; i++)
                if (ps[i].Key != 0 && !RegisterHotKey(Handle, i + 1, (uint)ps[i].Mods | 0x4000, (uint)ps[i].Key))
                    failed.Add(ps[i].Name);
            count = ps.Count;
            return failed;
        }
        public void Clear() { for (int i = 1; i <= count; i++) UnregisterHotKey(Handle, i); count = 0; }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && Pressed != null) Pressed(m.WParam.ToInt32() - 1);
            base.WndProc(ref m);
        }
        public void Dispose() { Clear(); DestroyHandle(); }
    }

    public class HotkeyBox : TextBox
    {
        public int Mods, KeyCode2;
        public event EventHandler HotkeyChanged;
        public HotkeyBox() { ReadOnly = true; ShortcutsEnabled = false; Cursor = Cursors.Hand; }
        public void SetHotkey(int mods, int key) { Mods = mods; KeyCode2 = key; Text = Describe(mods, key); }
        public static string Describe(int mods, int key)
        {
            if (key == 0) return "Sin tecla";
            string s = "";
            if ((mods & 2) != 0) s += "Ctrl + ";
            if ((mods & 1) != 0) s += "Alt + ";
            if ((mods & 4) != 0) s += "Mayús + ";
            if (key >= (int)Keys.D0 && key <= (int)Keys.D9) return s + (char)key;
            if (key >= (int)Keys.NumPad0 && key <= (int)Keys.NumPad9) return s + "Num " + (key - (int)Keys.NumPad0);
            return s + (Keys)key;
        }
        protected override void OnEnter(EventArgs e) { base.OnEnter(e); Text = "Pulsa la combinación…"; }
        protected override void OnLeave(EventArgs e) { base.OnLeave(e); Text = Describe(Mods, KeyCode2); }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Keys k = keyData & Keys.KeyCode;
            if (k == Keys.ControlKey || k == Keys.Menu || k == Keys.ShiftKey || k == Keys.LWin || k == Keys.RWin) return true;
            int mods = ((keyData & Keys.Alt) != 0 ? 1 : 0) | ((keyData & Keys.Control) != 0 ? 2 : 0) | ((keyData & Keys.Shift) != 0 ? 4 : 0);
            if (mods == 0 && k == Keys.Tab) return base.ProcessCmdKey(ref msg, keyData);
            if (mods == 0 && (k == Keys.Back || k == Keys.Delete)) SetHotkey(0, 0);
            else
            {
                bool alone = (k >= Keys.F1 && k <= Keys.F24) || (k >= Keys.NumPad0 && k <= Keys.Divide)
                          || k == Keys.Pause || k == Keys.Scroll || k == Keys.Insert || k == Keys.Home || k == Keys.End
                          || k == Keys.PageUp || k == Keys.PageDown;
                if ((mods & 3) == 0 && !alone) { Text = "Añade Ctrl o Alt"; return true; }
                SetHotkey(mods, (int)k);
            }
            if (HotkeyChanged != null) HotkeyChanged(this, EventArgs.Empty);
            return true;
        }
    }

    public class CurveView : Control
    {
        public Profile P;
        public CurveView() { DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = Width - 1, h = Height - 1;
            using (var grid = new Pen(Theme.Line))
            {
                for (int i = 1; i < 4; i++) { g.DrawLine(grid, w * i / 4, 0, w * i / 4, h); g.DrawLine(grid, 0, h * i / 4, w, h * i / 4); }
                g.DrawRectangle(grid, 0, 0, w, h);
                grid.DashStyle = DashStyle.Dash; grid.Color = Theme.Dim; g.DrawLine(grid, 0, h, w, 0);
            }
            if (P == null) return;
            var r = Display.Ramp(P); var pts = new PointF[256];
            for (int i = 0; i < 256; i++) pts[i] = new PointF(w * i / 255f, h - h * r[i] / 65535f);
            using (var halo = new Pen(Color.FromArgb(50, Theme.Accent), 7f)) g.DrawLines(halo, pts);
            using (var pen = new Pen(Theme.Accent, 2f)) g.DrawLines(pen, pts);
        }
    }

    public static class Theme
    {
        // Negros y grises neutros; el verde se reserva para lo activo o seleccionado
        public static readonly Color Back = Color.FromArgb(13, 13, 13), Panel = Color.FromArgb(25, 25, 25),
            Field = Color.FromArgb(39, 39, 39), Line = Color.FromArgb(62, 62, 62), Text = Color.FromArgb(234, 234, 234),
            Dim = Color.FromArgb(163, 163, 163), Accent = Color.FromArgb(134, 242, 96), Warn = Color.FromArgb(255, 184, 92);

        // Letra de pestanas, botones y titulos; a juego con el rotulo
        public static readonly Font Head = new Font("Bahnschrift", 10.5f);

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int v, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string ids);

        // Barra de titulo oscura; en versiones de Windows sin soporte no hace nada
        public static void DarkTitle(Form f)
        {
            int on = 1, c = ColorTranslator.ToWin32(Back);
            try { DwmSetWindowAttribute(f.Handle, 20, ref on, 4); DwmSetWindowAttribute(f.Handle, 35, ref c, 4); } catch (DllNotFoundException) { }
        }
        public static void DarkScroll(Control c) { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); }
        public static void Focus(Graphics g, Control c)
        {
            if (!c.Focused) return;
            using (var p = new Pen(Accent)) { p.DashStyle = DashStyle.Dot; g.DrawRectangle(p, 0, 0, c.Width - 1, c.Height - 1); }
        }
    }

    // Logo incrustado en el .exe: cabeza y version simple para tamanos pequenos
    public static class Logo
    {
        static Image Load(string name)
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)) return new Bitmap(s);
        }

        public static void Draw(Graphics g, string name, RectangleF r)
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using (var i = Load(name)) g.DrawImage(i, r);
        }

        public static Bitmap Render(int size)
        {
            var b = new Bitmap(size, size);
            using (var g = Graphics.FromImage(b)) Draw(g, size < 32 ? "mini.png" : "logo.png", new RectangleF(0, 0, size, size));
            return b;
        }
        public static Icon ToIcon(int size) { using (var b = Render(size)) return Icon.FromHandle(b.GetHicon()); }
    }

    // Cabecera: logo y rotulo. Se dibujan una vez y se guardan al tamano justo.
    public class Header : Panel
    {
        Bitmap art;
        public Header() { DoubleBuffered = true; BackColor = Theme.Back; AccessibleName = "NoBlackZone"; }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (art == null || art.Height != Height)
            {
                float k = Height / 112f; if (art != null) art.Dispose();
                art = new Bitmap((int)(480 * k), Height);
                using (var g = Graphics.FromImage(art))
                {
                    Logo.Draw(g, "logo.png", new RectangleF(14 * k, 6 * k, 100 * k, 100 * k));
                    Logo.Draw(g, "nombre.png", new RectangleF(128 * k, 40 * k, 322 * k, 33 * k));
                }
            }
            e.Graphics.DrawImageUnscaled(art, 0, 0);
        }
    }

    public class TabButton : Button
    {
        bool on;
        public bool On { get { return on; } set { on = value; ForeColor = on ? Theme.Accent : Theme.Dim; Invalidate(); } }
        public TabButton()
        {
            FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; BackColor = Theme.Back; Font = Theme.Head;
            FlatAppearance.MouseOverBackColor = Theme.Panel; FlatAppearance.MouseDownBackColor = Theme.Field;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (on) using (var b = new SolidBrush(Theme.Accent)) e.Graphics.FillRectangle(b, 12, Height - 3, Width - 24, 3);
        }
    }

    // Deslizador: la parte encendida va desde el valor neutro hasta el actual
    public class Slider : Control
    {
        public int Minimum, Maximum = 100, Neutral, LargeChange = 5;
        int val;
        public event EventHandler ValueChanged;
        public Slider()
        {
            SetStyle(ControlStyles.Selectable | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            TabStop = true; Cursor = Cursors.Hand; AccessibleRole = AccessibleRole.Slider;
        }
        public int Value
        {
            get { return val; }
            set
            {
                int v = Math.Max(Minimum, Math.Min(Maximum, value)); if (v == val) return;
                val = v; Invalidate(); if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
        }
        int Pad { get { return Height / 3; } }
        float Pos(int v) { return Pad + (Width - 2f * Pad) * (v - Minimum) / (Maximum - Minimum); }
        void FromMouse(int x) { Value = (int)Math.Round(Minimum + (x - Pad) * (double)(Maximum - Minimum) / (Width - 2 * Pad)); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Focus(); if (e.Button == MouseButtons.Left) FromMouse(e.X); }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (e.Button == MouseButtons.Left) FromMouse(e.X); }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Value += Math.Sign(e.Delta); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override bool IsInputKey(Keys k) { return (k & Keys.Alt) == 0 && k >= Keys.PageUp && k <= Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Left: case Keys.Down: Value--; break;
                case Keys.Right: case Keys.Up: Value++; break;
                case Keys.PageDown: Value -= LargeChange; break;
                case Keys.PageUp: Value += LargeChange; break;
                case Keys.Home: Value = Minimum; break;
                case Keys.End: Value = Maximum; break;
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            float y = Height / 2f, x = Pos(val), n = Pos(Neutral), r = Height / 4.6f;
            using (var p = new Pen(Theme.Line, 4) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(p, Pad, y, Width - Pad, y);
            using (var p = new Pen(Theme.Dim, 1)) g.DrawLine(p, n, y - r, n, y + r);
            if (Math.Abs(x - n) > 1) using (var p = new Pen(Theme.Accent, 4)) g.DrawLine(p, n, y, x, y);
            using (var b = new SolidBrush(Theme.Back)) g.FillEllipse(b, x - r, y - r, 2 * r, 2 * r);
            using (var p = new Pen(Theme.Accent, Focused ? 3.5f : 2.2f)) g.DrawEllipse(p, x - r, y - r, 2 * r, 2 * r);
            using (var b = new SolidBrush(Theme.Accent)) g.FillEllipse(b, x - r / 3, y - r / 3, 2 * r / 3, 2 * r / 3);
        }
    }

    // Casilla numerica sin las flechas blancas de Windows (siguen valiendo las teclas arriba y abajo)
    public class Num : NumericUpDown
    {
        public Num() { BorderStyle = BorderStyle.FixedSingle; Controls[0].Visible = false; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var b = new SolidBrush(BackColor)) e.Graphics.FillRectangle(b, ClientRectangle);   // hueco de las flechas
        }
    }

    public class Check : CheckBox
    {
        protected override void OnPaint(PaintEventArgs e) { Glyph.Paint(e.Graphics, this, Checked, false); }
    }
    public class Radio : RadioButton
    {
        protected override void OnPaint(PaintEventArgs e) { Glyph.Paint(e.Graphics, this, Checked, true); }
    }
    static class Glyph
    {
        public static void Paint(Graphics g, Control c, bool on, bool round)
        {
            g.Clear(c.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = c.Font.Height - 1, y = (c.Height - s) / 2; var r = new RectangleF(1, y, s, s);
            Color main = c.Enabled ? Theme.Accent : Theme.Line;
            using (var pen = new Pen(on ? main : c.Enabled ? Theme.Dim : Theme.Line, 1.6f)) using (var fill = new SolidBrush(on && !round ? main : Theme.Field))
            {
                if (round) { g.FillEllipse(fill, r); g.DrawEllipse(pen, r); } else { g.FillRectangle(fill, r); g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height); }
            }
            if (on && round) using (var b = new SolidBrush(main)) g.FillEllipse(b, r.X + s * .27f, r.Y + s * .27f, s * .46f, s * .46f);
            if (on && !round) using (var p = new Pen(Theme.Back, 2.2f))
                g.DrawLines(p, new[] { new PointF(r.X + s * .22f, y + s * .52f), new PointF(r.X + s * .43f, y + s * .73f), new PointF(r.X + s * .8f, y + s * .28f) });
            int x = (int)s + 9;
            TextRenderer.DrawText(g, c.Text, c.Font, new Rectangle(x, 0, c.Width - x, c.Height), c.Enabled ? Theme.Text : Theme.Dim,
                TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            g.SmoothingMode = SmoothingMode.None; Theme.Focus(g, c);
        }
    }

    public class Combo : ComboBox
    {
        public Combo()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            DropDownStyle = ComboBoxStyle.DropDownList; DrawMode = DrawMode.OwnerDrawFixed; FlatStyle = FlatStyle.Flat;
            BackColor = Theme.Field; ForeColor = Theme.Text; ItemHeight = 22;
        }
        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.Clear(Enabled ? Theme.Field : Theme.Panel);
            using (var p = new Pen(Focused ? Theme.Accent : Theme.Line)) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(g, SelectedItem == null ? "" : SelectedItem.ToString(), Font, new Rectangle(7, 0, Width - 32, Height),
                Enabled ? Theme.Text : Theme.Dim, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            g.SmoothingMode = SmoothingMode.AntiAlias; float x = Width - 17, y = Height / 2f;
            using (var p = new Pen(Enabled ? Theme.Accent : Theme.Line, 1.8f)) g.DrawLines(p, new[] { new PointF(x - 4, y - 2), new PointF(x, y + 2), new PointF(x + 4, y - 2) });
        }
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return; bool sel = (e.State & DrawItemState.Selected) != 0;
            using (var b = new SolidBrush(sel ? Theme.Line : Theme.Field)) e.Graphics.FillRectangle(b, e.Bounds);
            TextRenderer.DrawText(e.Graphics, Items[e.Index].ToString(), Font, new Rectangle(e.Bounds.X + 5, e.Bounds.Y, e.Bounds.Width - 5, e.Bounds.Height),
                sel ? Theme.Accent : Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }
    }

    // Aviso breve. A proposito es pequeno, opaco y sin transparencias: no cubre el juego ni le quita el foco.
    public class Notice : Form
    {
        public static readonly string[] Places = { "Arriba, centro", "Arriba, izquierda", "Arriba, derecha", "Abajo, centro" };
        const int ShowMs = 1600, HdrWaitMs = 2500;   // al cambiar el HDR la pantalla se queda negra un momento
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hgt, uint flags);
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        readonly Font big = new Font("Bahnschrift", 15f), small = new Font("Segoe UI", 9f);
        readonly Bitmap logo; readonly float k;
        string title = "", sub = ""; bool waiting; Func<Rectangle> area; int place;

        public Notice()
        {
            FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual;
            AutoScaleMode = AutoScaleMode.None; BackColor = Theme.Back; DoubleBuffered = true; Text = "NoBlackZone";
            using (var g = Graphics.FromHwnd(IntPtr.Zero)) k = g.DpiX / 96f;
            logo = Logo.Render((int)(44 * k));
            timer.Tick += delegate { timer.Stop(); if (waiting) Reveal(); else Hide(); };
        }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams
        { get { var c = base.CreateParams; c.ExStyle |= 0x08000000 | 0x80 | 0x8; return c; } }   // NOACTIVATE, TOOLWINDOW, TOPMOST
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x21) { m.Result = (IntPtr)3; return; }   // un clic encima no activa la ventana
            base.WndProc(ref m);
        }

        public void Say(string newTitle, string newSub, Func<Rectangle> screen, int where, bool afterHdr)
        {
            title = newTitle; sub = newSub; area = screen; place = where; timer.Stop();
            if (afterHdr) { Hide(); waiting = true; timer.Interval = HdrWaitMs; timer.Start(); } else Reveal();
        }

        void Reveal()
        {
            waiting = false;
            var r = area(); int gap = (int)(28 * k), h = (int)(64 * k);
            int text = Math.Max(TextRenderer.MeasureText(title, big).Width, TextRenderer.MeasureText(sub, small).Width);
            int w = Math.Min((int)(80 * k) + text, r.Width - 2 * gap);
            int x = place == 1 ? r.Left + gap : place == 2 ? r.Right - w - gap : r.Left + (r.Width - w) / 2;
            int y = place == 3 ? r.Bottom - h - 3 * gap : r.Top + gap;
            Bounds = new Rectangle(x, y, w, h);
            if (!Visible) Show();
            SetWindowPos(Handle, (IntPtr)(-1), x, y, w, h, 0x10 | 0x40);   // encima, sin activar
            Invalidate(); timer.Interval = ShowMs; timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; int x = (int)(64 * k);
            using (var p = new Pen(Theme.Line)) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            using (var b = new SolidBrush(Theme.Accent)) g.FillRectangle(b, 0, 0, (int)(4 * k), Height);
            g.DrawImageUnscaled(logo, (int)(13 * k), (Height - logo.Height) / 2);
            var f = TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, title, big, new Rectangle(x, (int)(9 * k), Width - x - (int)(8 * k), (int)(28 * k)), Theme.Accent, f);
            TextRenderer.DrawText(g, sub, small, new Rectangle(x, (int)(36 * k), Width - x - (int)(8 * k), (int)(20 * k)), Theme.Dim, f);
        }
        protected override void Dispose(bool d) { if (d) { timer.Dispose(); big.Dispose(); small.Dispose(); logo.Dispose(); } base.Dispose(d); }
    }

    class MenuColors : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return Theme.Panel; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Panel; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Panel; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Panel; } }
        public override Color MenuItemSelected { get { return Theme.Line; } }
        public override Color MenuItemBorder { get { return Theme.Line; } }
        public override Color MenuBorder { get { return Theme.Line; } }
        public override Color CheckBackground { get { return Theme.Accent; } }
        public override Color CheckSelectedBackground { get { return Theme.Accent; } }
        public override Color SeparatorDark { get { return Theme.Line; } }
        public override Color SeparatorLight { get { return Theme.Panel; } }
    }

    // Decide que curva va en que monitor. No depende de la ventana.
    public class Engine
    {
        public Config Cfg;
        public Profile Active;
        public string Status = "Ningún perfil aplicado";
        public Action Changed;
        readonly Dictionary<string, string> touched = new Dictionary<string, string>(); // id -> nombre
        bool gameRunning, hdrGameRunning;
        int forceTicks;   // al cambiar el HDR Windows borra la curva: se vuelve a poner
        public Action SaveNeeded;
        public Action<string, string, bool> Announce;   // titulo, detalle, hay cambio de HDR
        string hdrMessage;

        // Estado conjunto de los monitores elegidos: null = ninguno es compatible
        public bool? HdrState()
        {
            bool? r = null;
            foreach (var m in Display.Resolve(Cfg.Monitor, Display.List()))
            {
                var h = Hdr.Get(m.Id);
                if (h == true) return true;
                if (h == false) r = false;
            }
            return r;
        }

        public void ToggleHdr()
        {
            bool on = HdrState() == false;
            foreach (var m in Display.Resolve(Cfg.Monitor, Display.List()))
            {
                if (Hdr.Get(m.Id) == null) continue;
                Cfg.HdrPending.Remove(m.Id);   // manda lo que elige el usuario
                SetHdr(m, on);
            }
            Finish();
        }

        bool SetHdr(MonitorInfo m, bool on)
        {
            bool ok = Hdr.Set(m.Id, on);
            Status = ok ? "HDR " + (on ? "activado" : "desactivado") + " en " + m.Name : "Windows no ha dejado cambiar el HDR de " + m.Name;
            hdrMessage = ok ? "HDR " + (on ? "activado" : "desactivado") : "No se ha podido cambiar el HDR";
            return ok;
        }

        void Finish() { forceTicks = 2; if (SaveNeeded != null) SaveNeeded(); Notify(); }

        void HdrTick(bool run)
        {
            if (run && !hdrGameRunning && Cfg.HdrOffInGame)
            {
                bool any = false;
                foreach (var m in Display.Resolve(Cfg.Monitor, Display.List()))
                    if (Hdr.Get(m.Id) == true)
                    {
                        any = true;
                        if (SetHdr(m, false) && !Cfg.HdrPending.Contains(m.Id)) Cfg.HdrPending.Add(m.Id);
                    }
                if (any) Finish();
            }
            else if (!run && Cfg.HdrPending.Count > 0)
            {
                if (!Cfg.HdrRestoreAfter) Cfg.HdrPending.Clear();
                else
                    foreach (var id in Cfg.HdrPending.ToArray())
                    {
                        var m = Display.List().Find(x => x.Id == id);
                        if (m == null) continue;      // desconectado: se hara cuando vuelva
                        Cfg.HdrPending.Remove(id); SetHdr(m, true); Finish();
                    }
            }
            hdrGameRunning = run && Cfg.HdrOffInGame;
        }

        public Engine(Config c) { Cfg = c; }

        public bool Apply(Profile p)
        {
            Active = p;
            var all = Display.List();
            var targets = Display.Resolve(Cfg.Monitor, all);
            RestoreExcept(targets, all);
            bool ok = targets.Count > 0;
            var names = new List<string>();
            var ramp = Display.Ramp(p);
            foreach (var m in targets)
            {
                touched[m.Id] = m.Name;
                if (!Display.Set(m.Gdi, ramp)) ok = false;
                names.Add(m.Name);
            }
            if (targets.Count == 0) Status = "No encuentro el monitor elegido. Revísalo en Configuración.";
            else if (!ok) Status = "Windows ha rechazado estos valores. Prueba con unos menos extremos.";
            else Status = p.Name + " aplicado en " + string.Join(" y ", names.ToArray());
            Notify();
            return ok;
        }

        void RestoreExcept(List<MonitorInfo> keep, List<MonitorInfo> all)
        {
            var linear = Display.Ramp(new Profile());
            foreach (var m in all)
                if (touched.ContainsKey(m.Id) && !keep.Exists(k => k.Id == m.Id)) { Display.Set(m.Gdi, linear); touched.Remove(m.Id); }
        }

        public void Reset()
        {
            Active = null;
            RestoreExcept(new List<MonitorInfo>(), Display.List());
            Status = "Ningún perfil aplicado";
            Notify();
        }

        void Notify() { if (Changed != null) Changed(); }

        public void Tick()
        {
            bool run = (Cfg.Auto || Cfg.HdrOffInGame || Cfg.HdrPending.Count > 0) && IsRunning(Cfg.AutoProcess);
            hdrMessage = null; string color = null;
            HdrTick(run);   // antes que el color, porque cambiar el HDR borra la curva
            if (Cfg.Auto)
            {
                if (run != gameRunning)
                {
                    gameRunning = run;
                    var p = Cfg.Profiles.Find(x => x.Name == Cfg.AutoProfile);
                    if (run && p != null) color = Apply(p) ? p.Name : "No se ha podido aplicar " + p.Name;
                    else if (!run && Active != null) { Reset(); color = "Color quitado"; }
                }
            }
            else gameRunning = false;
            if (Announce != null && (color != null || hdrMessage != null))
                Announce(color ?? hdrMessage, color != null && hdrMessage != null ? hdrMessage : "NoBlackZone", hdrMessage != null);
            bool force = forceTicks > 0; if (force) forceTicks--;
            if ((Cfg.KeepApplied || force) && Active != null)
            {
                var ramp = Display.Ramp(Active);
                foreach (var m in Display.Resolve(Cfg.Monitor, Display.List()))
                    if (force || !Display.Same(Display.Get(m.Gdi), ramp)) { touched[m.Id] = m.Name; Display.Set(m.Gdi, ramp); }
            }
        }

        static bool IsRunning(string name)
        {
            name = (name ?? "").Trim();
            if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
            if (name.Length == 0) return false;
            var ps = Process.GetProcessesByName(name);
            foreach (var p in ps) p.Dispose();
            return ps.Length > 0;
        }
    }

    public class MainForm : Form
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        readonly Config cfg; readonly Engine engine; readonly HotkeyWindow hot = new HotkeyWindow(); readonly Notice notice = new Notice();
        readonly NotifyIcon tray = new NotifyIcon();
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        readonly System.Windows.Forms.Timer saveTimer = new System.Windows.Forms.Timer();
        bool loading, reallyExit, allowShow, keysPending;

        Panel pgProfiles, pgConfig; TabButton tabProfiles, tabConfig;
        ListBox list; TextBox name; HotkeyBox key; CurveView curve; Label status, hotWarn;
        Slider[] bars = new Slider[3]; NumericUpDown[] nums = new NumericUpDown[3];
        CheckBox live, keep, startup, hdrGame, hdrBack, showNotice; ComboBox noticePlace; Label hdrText; Button hdrBtn; ComboBox monitor, autoProfile; RadioButton manual, auto; TextBox process;

        public MainForm(Config c, bool show)
        {
            cfg = c; engine = new Engine(c); allowShow = show;
            if (cfg.Monitor == "")
            {
                var prim = Display.List().Find(m => m.Primary);
                if (prim != null) { cfg.Monitor = prim.Id; cfg.MonitorName = prim.Name; }
            }
            Build();
            engine.Changed = RefreshStatus; engine.SaveNeeded = SaveSoon;
            hot.Pressed = i => { if (i >= 0 && i < cfg.Profiles.Count) ApplyAndSay(cfg.Profiles[i]); };
            engine.Announce = Say;
            RegisterKeys();
            FillList(0); FillConfig(); BuildTray(); RefreshStatus();
            timer.Interval = 2000; timer.Tick += delegate { engine.Tick(); if (keysPending && !key.Focused) RegisterKeys(); if (Visible && pgConfig.Visible) RefreshHdr(); }; timer.Start();
            saveTimer.Interval = 400; saveTimer.Tick += delegate { saveTimer.Stop(); SaveNow(); };
            SystemEvents.DisplaySettingsChanged += OnDisplays;
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Theme.DarkTitle(this); Theme.DarkScroll(list); }

        protected override void SetVisibleCore(bool v)
        {
            if (!allowShow) { if (!IsHandleCreated) CreateHandle(); v = false; }
            base.SetVisibleCore(v);
        }

        public void Open() { allowShow = true; Show(); WindowState = FormWindowState.Normal; Activate(); }

        void OnDisplays(object s, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)delegate { FillMonitors(); if (engine.Active != null) engine.Apply(engine.Active); });
        }

        // ---------- construccion de la ventana ----------
        static T Add<T>(Control parent, T c, int x, int y, int w, int h) where T : Control
        { c.SetBounds(x, y, w, h); parent.Controls.Add(c); return c; }
        static Label Lbl(Control p, string t, int x, int y, int w, bool dim)
        { var l = Add(p, new Label(), x - 3, y, w, 20); l.Text = t; l.ForeColor = dim ? Theme.Dim : Theme.Text; return l; }
        static Button Btn(Control p, string t, int x, int y, int w, bool main)
        {
            var b = Add(p, new Button(), x, y, w, 32); b.Text = t; b.Font = Theme.Head; b.FlatStyle = FlatStyle.Flat;
            b.BackColor = main ? Theme.Accent : Theme.Field; b.ForeColor = main ? Theme.Back : Theme.Text;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = main ? Color.FromArgb(176, 255, 146) : Theme.Line; b.FlatAppearance.MouseDownBackColor = main ? Theme.Dim : Theme.Back; return b;
        }
        static void Field(Control c) { c.BackColor = Theme.Field; c.ForeColor = Theme.Text; }

        void Build()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
            Text = "NoBlackZone"; Font = new Font("Segoe UI", 9.5f); BackColor = Theme.Back; ForeColor = Theme.Text;
            ClientSize = new Size(760, 612); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen; Icon = Logo.ToIcon(32);

            var head = Add(this, new Header(), 0, 0, 760, 112);
            tabProfiles = Add(head, new TabButton(), 486, 38, 110, 38); tabProfiles.Text = "Perfiles";
            tabConfig = Add(head, new TabButton(), 604, 38, 140, 38); tabConfig.Text = "Configuración";
            tabProfiles.Click += delegate { ShowTab(true); }; tabConfig.Click += delegate { ShowTab(false); };
            pgProfiles = Add(this, new Panel(), 16, 116, 728, 440); pgConfig = Add(this, new Panel(), 16, 116, 728, 440);
            pgProfiles.BackColor = pgConfig.BackColor = Theme.Panel;
            status = Lbl(this, "", 18, 574, 724, false);

            // Perfiles
            list = Add(pgProfiles, new ListBox(), 16, 16, 220, 330);
            Field(list); list.BorderStyle = BorderStyle.None; list.DrawMode = DrawMode.OwnerDrawFixed; list.IntegralHeight = false;
            list.DrawItem += DrawProfile; list.SelectedIndexChanged += delegate { LoadProfile(); };
            list.DoubleClick += delegate { if (Cur != null) engine.Apply(Cur); };
            Btn(pgProfiles, "Nuevo", 16, 354, 106, false).Click += delegate { AddProfile(new Profile { Name = "Nuevo perfil" }); };
            Btn(pgProfiles, "Duplicar", 130, 354, 106, false).Click += delegate
            { if (Cur != null) { var p = Cur.Clone(); p.Key = p.Mods = 0; AddProfile(p); } };
            Btn(pgProfiles, "Eliminar", 16, 392, 220, false).Click += delegate { DeleteProfile(); };

            Lbl(pgProfiles, "Nombre", 260, 16, 200, true);
            name = Add(pgProfiles, new TextBox(), 260, 38, 212, 26); Field(name); name.BorderStyle = BorderStyle.FixedSingle; name.MaxLength = 30;
            name.TextChanged += delegate { if (!loading) Rename(name.Text); };
            name.Leave += delegate { if (Cur != null) name.Text = Cur.Name; };
            Lbl(pgProfiles, "Tecla (haz clic y púlsala)", 492, 16, 220, true);
            key = Add(pgProfiles, new HotkeyBox(), 492, 38, 220, 26); Field(key); key.BorderStyle = BorderStyle.FixedSingle;
            key.Enter += delegate { hot.Clear(); }; key.Leave += delegate { RegisterKeys(); };
            key.HotkeyChanged += delegate { SetKey(); };
            hotWarn = Lbl(pgProfiles, "", 260, 70, 452, false); hotWarn.ForeColor = Theme.Warn;

            string[] t = { "Brillo", "Contraste", "Gamma" }; int[] lo = { -100, -100, 50 }, hi = { 100, 99, 400 };
            for (int i = 0; i < 3; i++)
            {
                int k = i, y = 98 + i * 46;
                Lbl(pgProfiles, t[i], 260, y + 4, 76, false);
                var b = bars[i] = Add(pgProfiles, new Slider(), 336, y, 290, 34);
                b.Minimum = lo[i]; b.Maximum = hi[i]; b.Neutral = i == 2 ? 100 : 0; b.AccessibleName = t[i];
                b.LargeChange = i == 2 ? 10 : 5;
                var n = nums[i] = Add(pgProfiles, new Num(), 636, y + 1, 76, 26); Field(n); n.AccessibleName = t[i];
                if (i == 2) { n.DecimalPlaces = 2; n.Increment = 0.05m; n.Minimum = 0.5m; n.Maximum = 4m; }
                else { n.Minimum = lo[i]; n.Maximum = hi[i]; }
                b.ValueChanged += delegate { if (!loading) { loading = true; nums[k].Value = k == 2 ? b.Value / 100m : b.Value; loading = false; Edited(); } };
                n.ValueChanged += delegate { if (!loading) { loading = true; bars[k].Value = (int)(k == 2 ? n.Value * 100 : n.Value); loading = false; Edited(); } };
            }
            curve = Add(pgProfiles, new CurveView(), 260, 242, 182, 182); curve.BackColor = Theme.Back;
            live = Add(pgProfiles, new Check(), 462, 242, 250, 44); live.Text = "Ver los cambios en pantalla mientras ajusto";
            live.CheckedChanged += delegate { if (!loading) { cfg.LivePreview = live.Checked; SaveSoon(); } };
            Btn(pgProfiles, "Aplicar este perfil", 462, 354, 250, true).Click += delegate { if (Cur != null) engine.Apply(Cur); };
            Btn(pgProfiles, "Quitar color", 462, 392, 250, false).Click += delegate { engine.Reset(); };

            // Configuracion
            Lbl(pgConfig, "Monitor al que se aplica el color", 20, 14, 400, false).Font = Theme.Head;
            monitor = Cmb(pgConfig, 20, 38, 400);
            monitor.SelectedIndexChanged += delegate { PickMonitor(); };
            hdrText = Lbl(pgConfig, "", 450, 14, 260, false);
            hdrBtn = Btn(pgConfig, "", 450, 36, 200, false);
            hdrBtn.Click += delegate { engine.ToggleHdr(); };

            Lbl(pgConfig, "Juego (nombre del proceso)", 20, 84, 300, false).Font = Theme.Head;
            process = Add(pgConfig, new TextBox(), 20, 108, 250, 26); Field(process); process.BorderStyle = BorderStyle.FixedSingle;
            process.TextChanged += delegate { if (!loading) { cfg.AutoProcess = process.Text; SaveSoon(); } };
            hdrGame = Add(pgConfig, new Check(), 20, 144, 690, 26); hdrGame.Text = "Desactivar el HDR al entrar en el juego";
            hdrGame.CheckedChanged += delegate { hdrBack.Enabled = hdrGame.Checked; if (!loading) { cfg.HdrOffInGame = hdrGame.Checked; SaveSoon(); } };
            hdrBack = Add(pgConfig, new Check(), 42, 172, 668, 26); hdrBack.Text = "Volver a activarlo al salir, si estaba activado";
            hdrBack.CheckedChanged += delegate { if (!loading) { cfg.HdrRestoreAfter = hdrBack.Checked; SaveSoon(); } };

            Lbl(pgConfig, "Activación del color", 20, 210, 400, false).Font = Theme.Head;
            manual = Add(pgConfig, new Radio(), 20, 232, 680, 26); manual.Text = "Manual: solo cuando pulso una tecla";
            auto = Add(pgConfig, new Radio(), 20, 260, 470, 26); auto.Text = "Automática: al entrar en el juego, y se quita al salir. Perfil:";
            autoProfile = Cmb(pgConfig, 500, 260, 200);
            auto.CheckedChanged += delegate { autoProfile.Enabled = auto.Checked; if (!loading) { cfg.Auto = auto.Checked; SaveSoon(); } };
            autoProfile.SelectedIndexChanged += delegate { if (!loading && autoProfile.SelectedItem != null) { cfg.AutoProfile = autoProfile.SelectedItem.ToString(); SaveSoon(); } };

            Lbl(pgConfig, "General", 20, 300, 400, false).Font = Theme.Head;
            keep = Add(pgConfig, new Check(), 20, 322, 690, 26); keep.Text = "Volver a aplicar el perfil si el juego o Windows lo quitan";
            keep.CheckedChanged += delegate { if (!loading) { cfg.KeepApplied = keep.Checked; SaveSoon(); } };
            startup = Add(pgConfig, new Check(), 20, 350, 690, 26); startup.Text = "Iniciar con Windows (minimizado junto al reloj)";
            startup.CheckedChanged += delegate { if (!loading) SetStartup(startup.Checked); };
            showNotice = Add(pgConfig, new Check(), 20, 378, 470, 26); showNotice.Text = "Mostrar un aviso en pantalla al cambiar de perfil o de HDR";
            noticePlace = Cmb(pgConfig, 500, 378, 200); noticePlace.AccessibleName = "Posición del aviso"; noticePlace.Items.AddRange(Notice.Places);
            showNotice.CheckedChanged += delegate { noticePlace.Enabled = showNotice.Checked; if (!loading) { cfg.ShowNotice = showNotice.Checked; SaveSoon(); Sample(); } };
            noticePlace.SelectedIndexChanged += delegate { if (!loading) { cfg.NoticePlace = noticePlace.SelectedIndex; SaveSoon(); Sample(); } };
            var info = Lbl(pgConfig, "Al cerrar la ventana, la app sigue junto al reloj. Para cerrarla del todo: clic derecho en el icono > Salir.", 20, 412, 690, true);
            ShowTab(true);
            ResumeLayout(false); PerformAutoScale();
            list.ItemHeight = list.Font.Height * 2 + 10;
        }

        static ComboBox Cmb(Control p, int x, int y, int w) { return Add(p, new Combo(), x, y, w, 28); }

        public void ShowTab(bool prof)
        {
            pgProfiles.Visible = prof; pgConfig.Visible = !prof;
            tabProfiles.On = prof; tabConfig.On = !prof;
        }

        // ---------- perfiles ----------
        Profile Cur { get { return list.SelectedIndex >= 0 && list.SelectedIndex < cfg.Profiles.Count ? cfg.Profiles[list.SelectedIndex] : null; } }

        void DrawProfile(object s, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= cfg.Profiles.Count) return;
            var p = cfg.Profiles[e.Index]; bool sel = (e.State & DrawItemState.Selected) != 0;
            using (var b = new SolidBrush(sel ? Theme.Line : Theme.Field)) e.Graphics.FillRectangle(b, e.Bounds);
            if (sel) using (var b = new SolidBrush(Theme.Accent)) e.Graphics.FillRectangle(b, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
            int half = e.Bounds.Height / 2;
            var f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            bool act = p == engine.Active; int tag = act ? 62 : 0;
            TextRenderer.DrawText(e.Graphics, p.Name, Font, new Rectangle(e.Bounds.X + 12, e.Bounds.Y + 4, e.Bounds.Width - 16 - tag, half), sel ? Theme.Accent : Theme.Text, f);
            if (act) TextRenderer.DrawText(e.Graphics, "Activo", Font, new Rectangle(e.Bounds.X, e.Bounds.Y + 4, e.Bounds.Width - 8, half), Theme.Accent, f | TextFormatFlags.Right);
            TextRenderer.DrawText(e.Graphics, HotkeyBox.Describe(p.Mods, p.Key), Font, new Rectangle(e.Bounds.X + 12, e.Bounds.Y + half, e.Bounds.Width - 16, half), Theme.Dim, f);
        }

        void FillList(int sel)
        {
            list.Items.Clear();
            foreach (var p in cfg.Profiles) list.Items.Add(p);
            list.SelectedIndex = Math.Min(sel, cfg.Profiles.Count - 1);
        }

        void LoadProfile()
        {
            var p = Cur; if (p == null) return;
            loading = true;
            name.Text = p.Name; key.SetHotkey(p.Mods, p.Key);
            bars[0].Value = p.Brightness; nums[0].Value = p.Brightness;
            bars[1].Value = p.Contrast; nums[1].Value = p.Contrast;
            bars[2].Value = (int)Math.Round(p.Gamma * 100); nums[2].Value = bars[2].Value / 100m;
            loading = false;
            curve.P = p; curve.Invalidate();
        }

        void Edited()
        {
            var p = Cur; if (p == null) return;
            p.Brightness = bars[0].Value; p.Contrast = bars[1].Value; p.Gamma = bars[2].Value / 100.0;
            curve.Invalidate();
            if (cfg.LivePreview || engine.Active == p) engine.Apply(p);
            SaveSoon();
        }

        string Unique(string n, Profile self)
        {
            string r = n; int i = 2;
            while (cfg.Profiles.Exists(p => p != self && string.Equals(p.Name, r, StringComparison.OrdinalIgnoreCase))) r = n + " " + i++;
            return r;
        }

        void Rename(string n)
        {
            var p = Cur; n = n.Trim(); if (p == null || n.Length == 0) return;
            bool wasAuto = cfg.AutoProfile == p.Name;
            p.Name = Unique(n, p); if (wasAuto) cfg.AutoProfile = p.Name;
            list.Invalidate(); ProfilesChanged();
        }

        public void AddProfile(Profile p)
        {
            p.Name = Unique(p.Name, p); cfg.Profiles.Add(p);
            FillList(cfg.Profiles.Count - 1); ProfilesChanged(); RegisterKeys(); name.Focus(); name.SelectAll();
        }

        void DeleteProfile()
        {
            var p = Cur; if (p == null) return;
            if (cfg.Profiles.Count == 1) { MessageBox.Show(this, "Tiene que quedar al menos un perfil.", Text); return; }
            if (MessageBox.Show(this, "¿Eliminar el perfil \"" + p.Name + "\"?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int i = list.SelectedIndex; cfg.Profiles.Remove(p);
            if (engine.Active == p) engine.Reset();
            if (cfg.AutoProfile == p.Name) cfg.AutoProfile = cfg.Profiles[0].Name;
            FillList(i); ProfilesChanged(); RegisterKeys();
        }

        void ProfilesChanged() { FillAutoProfiles(); BuildTray(); SaveSoon(); }

        void SetKey()
        {
            var p = Cur; if (p == null) return;
            var other = cfg.Profiles.Find(x => x != p && key.KeyCode2 != 0 && x.Key == key.KeyCode2 && x.Mods == key.Mods);
            if (other != null)
            {
                hotWarn.Text = "Esa tecla ya la usa el perfil " + other.Name + ".";
                key.SetHotkey(p.Mods, p.Key); return;
            }
            p.Mods = key.Mods; p.Key = key.KeyCode2;
            list.Invalidate(); BuildTray(); SaveSoon(); list.Focus();   // al salir del campo se registran las teclas
        }

        void RegisterKeys()
        {
            var bad = hot.Register(cfg.Profiles);
            hotWarn.Text = bad.Count == 0 ? "" : "Teclas ocupadas por otro programa: " + string.Join(", ", bad.ToArray()); keysPending = bad.Count > 0;
        }

        // ---------- configuracion ----------
        void FillConfig()
        {
            FillMonitors(); FillAutoProfiles();
            loading = true;
            manual.Checked = !cfg.Auto; auto.Checked = cfg.Auto; process.Text = cfg.AutoProcess;
            autoProfile.Enabled = cfg.Auto; hdrGame.Checked = cfg.HdrOffInGame; hdrBack.Checked = cfg.HdrRestoreAfter; hdrBack.Enabled = cfg.HdrOffInGame;
            showNotice.Checked = noticePlace.Enabled = cfg.ShowNotice;
            noticePlace.SelectedIndex = Math.Max(0, Math.Min(Notice.Places.Length - 1, cfg.NoticePlace));
            keep.Checked = cfg.KeepApplied; live.Checked = cfg.LivePreview;
            using (var k = Registry.CurrentUser.OpenSubKey(RunKey)) startup.Checked = k != null && k.GetValue("NoBlackZone") != null;
            loading = false;
        }

        void RefreshHdr()
        {
            var h = engine.HdrState();
            string t = h == null ? "HDR: no disponible" : h == true ? "HDR: activado" : "HDR: desactivado";
            if (hdrText.Text == t) return;
            hdrText.Text = t; hdrBtn.Enabled = h != null; hdrBtn.Text = h == false ? "Activar HDR" : "Desactivar HDR";
        }

        void FillMonitors()
        {
            loading = true;
            monitor.Items.Clear();
            var all = Display.List();
            foreach (var m in all) monitor.Items.Add(m);
            monitor.Items.Add("Todos los monitores");
            if (cfg.Monitor == "*") monitor.SelectedIndex = all.Count;
            else
            {
                var r = Display.Resolve(cfg.Monitor, all);
                if (r.Count > 0) monitor.SelectedItem = r[0];
                else monitor.SelectedIndex = monitor.Items.Add(cfg.MonitorName + " (no conectado)");
            }
            loading = false; RefreshHdr();
        }

        void PickMonitor()
        {
            if (loading) return;
            var m = monitor.SelectedItem as MonitorInfo;
            if (m != null) { cfg.Monitor = m.Id; cfg.MonitorName = m.Name; }
            else if (monitor.SelectedItem.ToString() == "Todos los monitores") { cfg.Monitor = "*"; cfg.MonitorName = "Todos"; }
            else return;
            RefreshHdr();
            if (engine.Active != null) engine.Apply(engine.Active);
            SaveSoon();
        }

        void FillAutoProfiles()
        {
            bool old = loading; loading = true;
            autoProfile.Items.Clear();
            foreach (var p in cfg.Profiles) autoProfile.Items.Add(p.Name);
            int i = autoProfile.Items.IndexOf(cfg.AutoProfile);
            autoProfile.SelectedIndex = i < 0 ? 0 : i; cfg.AutoProfile = autoProfile.SelectedItem.ToString();
            loading = old;
        }

        void SetStartup(bool on)
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                    if (on) k.SetValue("NoBlackZone", "\"" + Application.ExecutablePath + "\" --bandeja"); else k.DeleteValue("NoBlackZone", false);
            }
            catch (Exception ex) { MessageBox.Show(this, "No se ha podido cambiar el inicio con Windows: " + ex.Message, Text); }
        }

        // ---------- aviso en pantalla ----------
        void ApplyAndSay(Profile p)
        {
            bool ok = engine.Apply(p);
            Say(ok ? p.Name : "No se ha podido aplicar " + p.Name, ok ? "Perfil aplicado" : "Abre la app para ver el motivo", false);
        }

        void Say(string title, string sub, bool afterHdr)
        {
            if (cfg.ShowNotice) notice.Say(title, sub, NoticeArea, cfg.NoticePlace, afterHdr);
        }

        void Sample() { Say("Aviso de ejemplo", "Así se verá en el juego", false); }

        // El monitor al que se aplica el color; si son todos, el principal
        Rectangle NoticeArea()
        {
            var ms = Display.Resolve(cfg.Monitor, Display.List());
            var m = ms.Find(x => x.Primary) ?? (ms.Count > 0 ? ms[0] : null);
            if (m != null) foreach (var s in Screen.AllScreens) if (s.DeviceName == m.Gdi) return s.Bounds;
            return Screen.PrimaryScreen.Bounds;
        }

        // ---------- bandeja, estado, guardado ----------
        void BuildTray()
        {
            var old = tray.ContextMenuStrip; var m = new ContextMenuStrip();
            m.Renderer = new ToolStripProfessionalRenderer(new MenuColors()); m.ForeColor = Theme.Text;
            foreach (var p in cfg.Profiles)
            {
                var q = p; var it = new ToolStripMenuItem(p.Name.Replace("&", "&&")); it.Checked = p == engine.Active;
                it.ShortcutKeyDisplayString = p.Key == 0 ? "" : HotkeyBox.Describe(p.Mods, p.Key);
                it.Click += delegate { ApplyAndSay(q); }; m.Items.Add(it);
            }
            m.Opening += delegate { for (int i = 0; i < cfg.Profiles.Count; i++) ((ToolStripMenuItem)m.Items[i]).Checked = cfg.Profiles[i] == engine.Active; };
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add("Quitar color", null, delegate { engine.Reset(); Say("Color quitado", "NoBlackZone", false); });
            var hd = m.Items.Add("HDR", null, delegate { engine.ToggleHdr(); });
            m.Opening += delegate { var h = engine.HdrState(); hd.Enabled = h != null; hd.Text = h == null ? "HDR no disponible" : h == true ? "Desactivar HDR" : "Activar HDR"; };
            m.Items.Add("Abrir", null, delegate { Open(); });
            m.Items.Add("Salir", null, delegate { reallyExit = true; Close(); });
            tray.ContextMenuStrip = m; if (old != null) old.Dispose();
            if (tray.Icon == null) { tray.Icon = Logo.ToIcon(SystemInformation.SmallIconSize.Width); tray.Visible = true; tray.DoubleClick += delegate { Open(); }; }
        }

        void RefreshStatus()
        {
            status.Text = engine.Status; list.Invalidate(); RefreshHdr();
            string t = "NoBlackZone: " + (engine.Active == null ? "sin perfil" : engine.Active.Name);
            tray.Text = t.Length > 63 ? t.Substring(0, 63) : t;
        }

        void SaveSoon() { saveTimer.Stop(); saveTimer.Start(); }
        void SaveNow()
        {
            try { cfg.Save(); } catch (Exception ex) { status.Text = "No se ha podido guardar: " + ex.Message; }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !reallyExit) { e.Cancel = true; Hide(); return; }
            base.OnFormClosing(e);
            saveTimer.Stop(); SaveNow(); timer.Stop();
            SystemEvents.DisplaySettingsChanged -= OnDisplays;
            engine.Reset(); hot.Dispose(); notice.Dispose(); tray.Visible = false; tray.Dispose();
        }
        protected override void OnFormClosed(FormClosedEventArgs e) { base.OnFormClosed(e); Application.ExitThread(); }
        public void Quit() { reallyExit = true; Close(); }
    }

    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            SetProcessDPIAware();
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
#if TEST
            Tests.Run(args); return;
#else
            bool first;
            using (var mutex = new Mutex(true, "NoBlackZone_instancia", out first))
            using (var ev = new EventWaitHandle(false, EventResetMode.AutoReset, "NoBlackZone_abrir"))
            {
                if (!first) { ev.Set(); return; }
                var f = new MainForm(Config.Load(), Array.IndexOf(args, "--bandeja") < 0);
                var h = f.Handle;
                ThreadPool.RegisterWaitForSingleObject(ev, delegate { try { f.BeginInvoke((Action)f.Open); } catch (InvalidOperationException) { } }, null, -1, false);
                Application.Run(f);
                GC.KeepAlive(mutex);
            }
#endif
        }
    }
}
