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

            string file = Config.FilePath;
            try
            {
                var c = Config.Defaults(); c.Profiles[1].Gamma = 99; c.Save();
                Check(Config.Load().Profiles[1].Gamma == 4.0, "al cargar corrige valores fuera de rango");
                File.WriteAllText(file, "{roto");
                Check(Config.Load().Profiles.Count == 3 && File.Exists(file + ".danado"), "aparta un archivo de ajustes danado");
            }
            finally { File.Delete(file); File.Delete(file + ".danado"); }
        }
    }
}
