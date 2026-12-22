// Pruebas de logica: no cambian el color ni el HDR de la pantalla.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NoBlackZone
{
    static class Tests
    {
        static StreamWriter log;
        static int failed;

        static void Check(bool ok, string what)
        {
            log.WriteLine((ok ? "OK    " : "FALLO ") + what);
            if (!ok) failed++;
        }

        public static void Run(string[] args)
        {
            using (log = new StreamWriter(args[0], false, Encoding.UTF8))
            {
                try { All(); } catch (Exception ex) { Check(false, ex.ToString()); }
                log.WriteLine("Fallos: " + failed);
            }
            Environment.Exit(failed == 0 ? 0 : 1);
        }

        static void All()
        {
            var normal = Display.Ramp(new Profile());
            bool linear = true;
            for (int i = 0; i < 256; i++) if (normal[i] != i * 257) linear = false;
            Check(linear, "el perfil neutro es una curva lineal");

            // Valores medidos en RivaTuner 2.24 (que redondea a 8 bits)
            var d = Config.Defaults().Profiles;
            Check((d[0].Name == "Por defecto" || d[0].Name == "Default") && d[1].Name == "Tarkov Low" && d[2].Name == "Tarkov Full" && d[0].SameColor(new Profile()), "perfiles de serie");
            Check(Math.Abs(Display.Ramp(d[1])[128] - 46080) <= 512, "LOW coincide con RivaTuner");
            Check(Math.Abs(Display.Ramp(d[2])[128] - 49408) <= 512, "FULL coincide con RivaTuner");

            bool rising = true;
            foreach (int c in new[] { -100, 0, 99 })
                foreach (double g in new[] { 0.5, 1.0, 4.0 })
                {
                    var r = Display.Ramp(new Profile { Contrast = c, Gamma = g });
                    for (int i = 1; i < 256; i++) if (r[i] < r[i - 1]) rising = false;
                }
            Check(rising, "la curva nunca baja");

            bool lifts = true, safe = true;
            foreach (int s in new[] { 0, 50, 100 })
                foreach (double g in new[] { 0.5, 1.0, 2.5, 4.0 })
                {
                    var r = Display.Ramp(new Profile { Shadows = s, Gamma = g, Contrast = 5 });
                    for (int i = 1; i < 256; i++) if (r[i] < r[i - 1] || Math.Abs(r[i] - i * 257) > 32767) safe = false;
                }
            var dark = Display.Ramp(new Profile { Shadows = 100 });
            if (dark[0] != 0 || dark[26] < 2 * 26 * 257) lifts = false;
            for (int i = 153; i < 256; i++) if (dark[i] != i * 257) lifts = false;
            Check(lifts, "las sombras aclaran lo oscuro y no tocan el negro puro ni lo claro");
            Check(safe, "toda curva con sombras sube siempre y cabe en el limite de Windows");

            Func<string, MonitorInfo> mon = id => new MonitorInfo { Id = id, Name = id };
            var a = mon(@"\\?\DISPLAY#AAA1111#5&1&0&UID1#{x}");
            var b = mon(@"\\?\DISPLAY#BBB2222#5&1&0&UID2#{x}");
            var all = new List<MonitorInfo> { a, b };
            var found = Display.Resolve(@"\\?\DISPLAY#BBB2222#5&9&0&UID99#{x}", all);
            Check(found.Count == 1 && found[0] == b, "encuentra el monitor por modelo si cambia la ruta");
            Check(Display.Resolve("*", all).Count == 2, "todos los monitores");
            all.Add(mon(@"\\?\DISPLAY#BBB2222#5&1&0&UID3#{x}"));
            Check(Display.Resolve(@"\\?\DISPLAY#BBB2222#5&9&0&UID99#{x}", all).Count == 0, "con dos iguales no adivina");

            Check(HotkeyBox.Describe(3, (int)Keys.D9) == "Ctrl + Alt + 9", "texto de la tecla");

            Check(new Game { Process = "Juego.EXE" }.Key == "juego", "el proceso vale con o sin .exe");

            bool complete = true;
            foreach (var kv in L.En)
                if (kv.Value.Length == 0 || kv.Key.Contains("{0}") != kv.Value.Contains("{0}") || kv.Key.Contains("{1}") != kv.Value.Contains("{1}")) complete = false;
            L.Language = "en"; Check(complete && L.T("Perfiles") == "Profiles", "traduccion al ingles"); L.Language = "es";

            var send = new Profile { Name = "Ñandú & co", Gamma = 1.75, Shadows = 30, Vibrance = 70, Brightness = -5, Contrast = 9, Mods = 3, Key = (int)Keys.D7, Monitor = "ruta-privada", MonitorName = "modelo" };
            string shared = Share.Text(new[] { send }); var got = Share.Read(shared)[0];
            Check(got.SameColor(send) && got.Name == send.Name && got.Key == send.Key && got.Mods == 3, "exportar e importar conserva el perfil");
            Check(!shared.Contains("ruta-privada") && !shared.Contains("modelo") && got.Monitor == "", "el archivo no lleva datos del monitor");
            var odd = Share.Read("{\"Profiles\":[{\"Name\":\"  \\n \",\"Gamma\":999,\"Shadows\":-8,\"Mods\":0,\"Key\":65},{\"Name\":\"F\",\"Mods\":0,\"Key\":120},{\"Name\":\"" + new string('x', 500) + "\",\"Mods\":64,\"Key\":65}]}");
            Check(odd[0].Name == "Nuevo perfil" && odd[0].Gamma == 4 && odd[0].Shadows == 0 && odd[0].Key == 0 && odd[1].Key == 120 && odd[2].Name.Length == 30 && odd[2].Key == 0, "al importar corrige valores, nombres y teclas peligrosas");
            bool rejects = true;
            foreach (var junk in new[] { "", "hola", "[]", "{}", "null", "{\"Profiles\":5}", "{\"Profiles\":[]}", "{\"Profiles\":[7]}", "{\"Profiles\":[{\"Gamma\":\"x\"}]}" })
                try { Share.Read(junk); rejects = false; } catch (InvalidDataException) { }
            Check(rejects, "rechaza archivos que no son de perfiles");

            var es = Release.All("es"); var en = Release.All("en"); bool twins = es.Count == en.Count && es.Count > 5;
            for (int i = 0; twins && i < es.Count; i++)
            {
                twins = es[i].Number == en[i].Number && es[i].Sections.Count == en[i].Sections.Count && es[i].Sections.Count > 0;
                for (int s = 0; twins && s < es[i].Sections.Count; s++) twins = es[i].Sections[s].Value.Count == en[i].Sections[s].Value.Count && es[i].Sections[s].Value.Count > 0;
            }
            Check(twins, "los registros en espanol e ingles tienen las mismas versiones y cambios");
            Check(es[0].Number == Updates.Current, "el registro empieza por la version actual");
            Check(Release.Since("", es).Count == 1 && Release.Since("1.3.0", es).Count == es.FindIndex(r => r.Number == new Version(1, 3, 0)) && Release.Since(Updates.Current.ToString(), es).Count == 0 && Release.Since("2.2.4", es).Count == 1 && Release.Since("2.2.4", es)[0].Number == Updates.Current,
                "novedades desde la version que se tenia");
            Check(Config.Defaults().SeenVersion == Updates.Current.ToString() && new Config().SeenVersion == "", "una instalacion nueva no ensena novedades");

            bool images = true;
            foreach (var s in SceneImage.All) using (var b1 = s.Open()) if (b1.Width * 9 != b1.Height * 16 || !L.En.ContainsKey(s.Title)) images = false;
            Check(images, "todas las imagenes de prueba se abren, son 16:9 y tienen nombre traducido");

            Check(Updates.Name(new Version(1, 5, 0)) == "1.5" && Updates.Name(new Version(1, 4, 1)) == "1.4.1" && Updates.Parse("v1.5").Equals(new Version(1, 5, 0)), "nombres de version");
            bool curveOk = true; var gp = new Profile { Shadows = 20, Brightness = 4, Contrast = 10, Gamma = 1.6 };
            int[] gRow = { 0, 1, 2, 3 }, gAt = { 30, 153, 216, 90 }, gLo = { 0, -100, -100, 50 }, gHi = { 100, 100, 99, 400 }, gNow = { 20, 4, 10, 160 };
            for (int i = 0; i < 4; i++)
            {
                var g = new CurveView.Grip { Row = gRow[i], At = gAt[i], Min = gLo[i], Max = gHi[i] }; int y = Display.Level(gp, gAt[i]);
                curveOk &= CurveView.Solve(gp, g, y) == gNow[i] && CurveView.Solve(gp, g, y + 4000) > gNow[i] && CurveView.Solve(gp, g, y - 4000) < gNow[i];
            }
            Check(curveOk && gp.Shadows == 20 && gp.Gamma == 1.6, "arrastrar la curva mueve cada ajuste en su sentido");
            var me = Updates.Current; string next = "v" + me.Major + "." + (me.Minor + 1), big = me.Major + "." + me.Minor + "." + (me.Build + 10);
            Check(Updates.IsNew(next) && Updates.IsNew(big) && Updates.IsNew("v" + me) == (typeof(Updates).Assembly.GetName().Version.Revision > 0) && !Updates.IsNew("v1.0.10") && Updates.IsNew("v99") == false && !Updates.IsNew("") && !Updates.IsNew(null) && !Updates.IsNew("v9.x"),
                "compara versiones y no avisa de iguales, antiguas o ilegibles");

            bool added = Release.All("en")[0].Sections.Exists(s => s.Key == "Added"), words = true; foreach (var s in Tour.Steps) words &= L.En.ContainsKey(s.Title) && L.En.ContainsKey(s.Text);
            Check(words, "el tutorial esta traducido");
            Check(!added || Array.Exists(Tour.Steps, s => s.Since == Updates.Current), "una version con funciones nuevas tiene pasos en el tutorial");
            Check(Tour.Pending("").Count == Tour.Steps.Length && Tour.Pending(me.ToString()).Count == 0 && Config.Defaults().SeenTour == "", "el tutorial sale entero la primera vez y no se repite");

            var warm = Display.Ramp(new Profile { Warmth = 100 }); var cold = Display.Ramp(new Profile { Warmth = -100 }); bool climbs = true, near = true;
            foreach (var w in new[] { warm, cold }) for (int i = 0; i < 768; i++) { if (i % 256 > 0 && w[i] < w[i - 1]) climbs = false; if (Math.Abs(w[i] - i % 256 * 257) > 32767) near = false; }
            Check(warm[255] == 65535 && warm[511] < 65535 && warm[767] < warm[511] && cold[767] == 65535 && cold[255] < cold[511] && climbs && near, "la temperatura baja el azul o el rojo y Windows la admite");
            Check(Share.Read(Share.Text(new[] { new Profile { Warmth = 40 } }))[0].Warmth == 40 && !new Profile { Warmth = 1 }.SameColor(new Profile()), "la temperatura se comparte y cuenta como cambio");
            var kc = new Config(); kc.Shortcuts["Next"] = Shortcut.Pack(3, (int)Keys.N); kc.Shortcuts["Reset"] = -5; var kn = Shortcut.All[0].With(kc);
            Check(kn.Mods == 3 && kn.Key == (int)Keys.N && Shortcut.All[5].With(kc).Key == 0 && Shortcut.All[1].With(kc).Key == 0 && Shortcut.All[0].Key == 0, "atajos generales: se guardan y se ignoran los que no valen");
            bool titled = true; foreach (var s in Shortcut.All) titled &= L.En.ContainsKey(s.Title); Check(titled, "los atajos estan traducidos");
            File.WriteAllText(Log.FilePath, new string('x', 300000) + "\r\n" + "ultima\r\n"); Log.Add("Juego cerrado: {0}", "a\nb"); string lg = File.ReadAllText(Log.FilePath); File.Delete(Log.FilePath);
            Check(lg.Length < 200 && lg.EndsWith(": a b\r\n"), "el registro no crece sin limite ni admite saltos de linea");

            string home = Path.Combine(Config.Folder, "prueba-carpeta"); Directory.CreateDirectory(home);
            bool loose = Config.FolderFor(home) == home; File.WriteAllText(Path.Combine(home, "unins000.exe"), "");
            Check(loose && Config.FolderFor(home).EndsWith("\\NoBlackZone") && !Config.FolderFor(home).StartsWith(home), "suelta guarda junto al exe; instalada, en la carpeta del usuario");
            Directory.Delete(home, true);

            string file = Config.FilePath;
            try
            {
                var c = Config.Defaults(); c.Profiles[1].Gamma = 99; c.Save();
                Check(Config.Load().Profiles[1].Gamma == 4.0, "al cargar corrige valores fuera de rango");
                File.WriteAllText(file, "{\"Profiles\":[{\"Name\":\"LOW\",\"Gamma\":2}],\"Monitor\":\"*\",\"Auto\":true,\"AutoProcess\":\"EscapeFromTarkov\",\"AutoProfile\":\"LOW\",\"HdrOffInGame\":false}");
                var v1 = Config.Load();
                Check(v1.Games.Count == 1 && v1.Games[0].Profile == "LOW" && !v1.Games[0].HdrOff && v1.Games[0].HdrRestore && v1.Profiles[0].Vibrance == 50 && v1.Profiles[0].Monitor == "",
                    "convierte los ajustes de la version 1");
                v1.Games.Clear(); v1.Save();
                Check(Config.Load().Games.Count == 0, "una lista de juegos vacia se respeta");
                File.WriteAllText(file, "{roto");
                Check(Config.Load().Profiles.Count == 3 && File.Exists(file + ".danado"), "aparta un archivo de ajustes danado");
            }
            finally { File.Delete(file); File.Delete(file + ".danado"); }
        }
    }
}
