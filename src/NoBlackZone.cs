// NoBlackZone: perfiles de brillo/contraste/gamma por monitor, con teclas globales.
// Solo usa la curva de gamma de Windows (SetDeviceGammaRamp). No toca ningun juego.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Management;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("NoBlackZone")]
// El cuarto numero es 0 en las versiones publicadas y 1, 2... en las de prueba
[assembly: AssemblyVersion("1.6.0.1")]

namespace NoBlackZone
{
    // Textos. El espanol es el original y hace de clave; si falta una traduccion se ve en espanol.
    public static class L
    {
        public static string Language = "es";
        public static string T(string es)
        {
            string en;
            return Language == "en" && En.TryGetValue(es, out en) ? en : es;
        }
        public static string YesNo(bool v) { return T(v ? "Sí" : "No"); }
        public static string T(string es, params object[] args) { return string.Format(T(es), args); }

        public static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            { "Perfiles", "Profiles" }, { "Juegos", "Games" }, { "Configuración", "Settings" },
            { "Nuevo", "New" }, { "Duplicar", "Duplicate" }, { "Eliminar", "Delete" }, { "Nuevo perfil", "New profile" },
            { "Nombre", "Name" }, { "Combinación de teclas", "Keyboard shortcut" }, { "Monitor", "Monitor" },
            { "Sombras", "Shadows" }, { "Brillo", "Brightness" }, { "Contraste", "Contrast" }, { "Gamma", "Gamma" }, { "Saturación", "Vibrance" },
            { "Aplicar los cambios en tiempo real", "Apply changes in real time" },
            { "Guardar cambios", "Save changes" }, { "Guardar como nuevo", "Save as new" }, { "Descartar cambios", "Discard changes" }, { "Sin guardar", "Unsaved" },
            { "Hay perfiles con cambios sin guardar. ¿Desea salir sin guardarlos?", "Some profiles have unsaved changes. Exit without saving them?" },
            { "Aplicar perfil", "Apply profile" }, { "Restablecer color", "Reset color" }, { "Color restablecido", "Color reset" }, { "Activo", "Active" },
            { "Sin asignar", "Not assigned" }, { "Presione la combinación…", "Press the shortcut…" }, { "Debe incluir Ctrl o Alt", "Must include Ctrl or Alt" }, { "Mayús", "Shift" },
            { "Predeterminado", "Default" }, { "Todos los monitores", "All monitors" }, { "principal", "main" }, { "no conectado", "not connected" },
            { "Añadir juego", "Add game" }, { "Seleccionar archivo .exe…", "Select .exe file…" }, { "Programas", "Programs" }, { "Nombre del proceso", "Process name" }, { "Cambiar…", "Change…" },
            { "Perfil durante la ejecución del juego", "Profile while the game is running" },
            { "Ninguno (cambio manual)", "None (manual switching)" },
            { "Desactivar el HDR al iniciar el juego", "Turn off HDR when the game starts" },
            { "Restaurar el estado del HDR al cerrar el juego", "Restore the HDR state when the game closes" },
            { "El HDR se modifica en el monitor del perfil seleccionado o, si no hay perfil, en el monitor predeterminado.", "HDR is changed on the selected profile's monitor or, with no profile, on the default monitor." },
            { "No hay juegos configurados. Inicie el juego y seleccione \"Añadir juego\".", "No games configured. Start the game and select \"Add game\"." },
            { "Monitor predeterminado", "Default monitor" }, { "Idioma", "Language" }, { "General", "General" },
            { "HDR: activado", "HDR: on" }, { "HDR: desactivado", "HDR: off" }, { "HDR: no disponible", "HDR: not available" },
            { "Activar HDR", "Turn HDR on" }, { "Desactivar HDR", "Turn HDR off" }, { "HDR no disponible", "HDR not available" },
            { "HDR activado", "HDR on" }, { "HDR desactivado", "HDR off" }, { "No se ha podido cambiar el HDR", "Could not change HDR" },
            { "Restaurar el perfil si el juego o Windows lo modifican", "Restore the profile if the game or Windows changes it" },
            { "Iniciar con Windows, minimizado en la barra de tareas", "Start with Windows, minimized to the taskbar" },
            { "Mostrar una notificación al cambiar el perfil o el HDR", "Show a notification when the profile or HDR changes" },
            { "Posición de la notificación", "Notification position" },
            { "Superior central", "Top center" }, { "Superior izquierda", "Top left" }, { "Superior derecha", "Top right" }, { "Inferior central", "Bottom center" },
            { "Notificación de ejemplo", "Sample notification" }, { "Vista previa", "Preview" },
            { "Al cerrar la ventana, la aplicación permanece en el área de notificación de la barra de tareas. Para finalizarla, haga clic derecho en su icono y seleccione Salir.", "When the window is closed, the application remains in the notification area of the taskbar. To end it, right-click its icon and select Exit." },
            { "Abrir", "Open" }, { "Salir", "Exit" }, { "sin perfil", "no profile" },
            { "Perfil aplicado", "Profile applied" }, { "Consulte el motivo en la aplicación", "See the application for details" },
            { "Ningún perfil aplicado", "No profile applied" }, { "{0} aplicado en {1}", "{0} applied to {1}" },
            { "No se ha podido aplicar {0}", "Could not apply {0}" }, { "Windows ha rechazado el perfil {0}.", "Windows rejected the profile {0}." },
            { "No se encuentra el monitor asignado a {0}. Revise la configuración del perfil.", "The monitor assigned to {0} was not found. Check the profile settings." },
            { "La saturación no está disponible en ese monitor.", "Vibrance is not available on that monitor." },
            { "La aplicación no se cerró correctamente. Se ha restablecido el color original.", "The application did not close properly. The original color has been restored." },
            { "Debe existir al menos un perfil.", "At least one profile is required." },
            { "¿Desea eliminar el perfil \"{0}\"?", "Delete the profile \"{0}\"?" }, { "¿Desea eliminar \"{0}\" de la lista?", "Remove \"{0}\" from the list?" },
            { "La combinación ya está asignada a {0}.", "The shortcut is already assigned to {0}." },
            { "Combinaciones en uso por otro programa: {0}", "Shortcuts in use by another program: {0}" },
            { "No se ha podido configurar el inicio con Windows: {0}", "Could not configure startup with Windows: {0}" },
            { "No se ha podido guardar: {0}", "Could not save: {0}" },
            { "Flecha arriba", "Up arrow" },
            { "Flecha abajo", "Down arrow" },
            { "Flecha izquierda", "Left arrow" },
            { "Flecha derecha", "Right arrow" },
            { "Re Pág", "Page Up" },
            { "Av Pág", "Page Down" },
            { "Inicio", "Home" },
            { "Fin", "End" },
            { "Insertar", "Insert" },
            { "Perfil {0} no aplicado: monitor no encontrado", "Profile {0} not applied: monitor not found" },
            { "Perfil {0} no aplicado: rechazado por Windows", "Profile {0} not applied: rejected by Windows" },
            { "HDR activado en {0}", "HDR turned on on {0}" },
            { "HDR desactivado en {0}", "HDR turned off on {0}" },
            { "Error al activar el HDR en {0}", "Error turning HDR on on {0}" },
            { "Error al desactivar el HDR en {0}", "Error turning HDR off on {0}" },
            { "Ajuste rápido de {0}: {1}", "Quick adjustment of {0}: {1}" },
            { "Perfil aplicado: {0}", "Profile applied: {0}" },
            { "Registro creado", "Log created" },
            { "Sí", "Yes" },
            { "No", "No" },
            { "Color restablecido tras un cierre incorrecto", "Color restored after an unexpected shutdown" },
            { "Juego en ejecución: {0}. Perfil: {1}. Desactivar HDR: {2}", "Game running: {0}. Profile: {1}. Turn HDR off: {2}" },
            { "Juego cerrado: {0}", "Game closed: {0}" },
            { "---- NoBlackZone {0}, {1}, idioma: {2}", "---- NoBlackZone {0}, {1}, language: {2}" },
            { "Monitor: {0}. HDR: {1}", "Monitor: {0}. HDR: {1}" },
            { "Saturación disponible: {0}. Restaurar el perfil: {1}", "Vibrance available: {0}. Restore the profile: {1}" },
            { "Color restablecido con el atajo general", "Color reset with the general shortcut" },
            { "Actualización a la versión {0} iniciada", "Update to version {0} started" },
            { "Aplicación cerrada ({0})", "Application closed ({0})" },
            { "Temperatura", "Temperature" },
            { "Atajos", "Shortcuts" },
            { "Perfil siguiente", "Next profile" },
            { "Aumentar sombras", "Increase shadows" },
            { "Reducir sombras", "Decrease shadows" },
            { "Aumentar gamma", "Increase gamma" },
            { "Reducir gamma", "Decrease gamma" },
            { "Atajos generales", "General shortcuts" },
            { "Funcionan también durante el juego. Para quitar una combinación, selecciónela y presione Supr.", "They also work during the game. To remove a shortcut, select it and press Delete." },
            { "Ajuste rápido", "Quick adjustment" },
            { "Los atajos de sombras y gamma modifican el perfil aplicado. Los cambios no se guardan automáticamente: puede guardarlos o descartarlos en Perfiles.", "The shadows and gamma shortcuts change the applied profile. Changes are not saved automatically: they can be saved or discarded in Profiles." },
            { "Aplique un perfil para ajustarlo", "Apply a profile to adjust it" },
            { "Abrir registro", "Open log" },
            { "No se ha podido abrir el registro: {0}", "Could not open the log: {0}" },
            { "Temperatura de color", "Color temperature" },
            { "Los valores negativos proporcionan una imagen más fría y los positivos, más cálida. El valor 0 no modifica la temperatura.", "Negative values give a cooler image and positive values a warmer one. A value of 0 leaves the temperature unchanged." },
            { "Asigne combinaciones para aplicar el perfil siguiente o restablecer el color desde cualquier programa. Inicialmente no hay ninguna asignada.", "Assign shortcuts to apply the next profile or reset the color from any program. None is assigned initially." },
            { "Estos atajos modifican las sombras y la gamma del perfil aplicado sin abrir la ventana. Los cambios quedan pendientes de guardar.", "These shortcuts change the shadows and gamma of the applied profile without opening the window. Changes remain unsaved until they are saved." },
            { "Actualización obligatoria", "Required update" },
            { "Actualizar", "Update" },
            { "Reintentar", "Try again" },
            { "Continuar sin actualizar", "Continue without updating" },
            { "No se ha podido actualizar: {0}", "Could not update: {0}" },
            { "La versión {0} está disponible. Es necesario instalarla para utilizar la aplicación. La configuración y los perfiles se conservan.", "Version {0} is available. It must be installed to use the application. Settings and profiles are kept." },
            { "Ver tutorial", "View tutorial" },
            { "Tutorial", "Tutorial" },
            { "Omitir", "Skip" },
            { "Anterior", "Previous" },
            { "Siguiente", "Next" },
            { "Finalizar", "Finish" },
            { "Paso {0} de {1}", "Step {0} of {1}" },
            { "Introducción a NoBlackZone", "Introduction to NoBlackZone" },
            { "Este tutorial presenta las funciones principales de la aplicación. Puede omitirlo ahora y repetirlo en cualquier momento desde Configuración.", "This tutorial presents the main features of the application. It can be skipped now and repeated at any time from Settings." },
            { "Cada perfil contiene una configuración de color. Haga doble clic para aplicarlo o clic derecho para ver todas sus opciones.", "Each profile contains a color configuration. Double-click to apply it or right-click to see all its options." },
            { "Combinación de teclas y monitor", "Keyboard shortcut and monitor" },
            { "La combinación de teclas aplica el perfil en cualquier momento, también durante el juego. Cada perfil puede asignarse a un monitor.", "The keyboard shortcut applies the profile at any time, including during the game. Each profile can be assigned to a monitor." },
            { "Ajustes de color", "Color settings" },
            { "Modifique la imagen con los controles deslizantes. Sombras aclara únicamente las zonas oscuras. La saturación requiere una gráfica NVIDIA.", "Adjust the image with the sliders. Shadows brightens only the dark areas. Vibrance requires an NVIDIA graphics card." },
            { "Curva de color", "Color curve" },
            { "Arrastre los puntos de la curva para modificar los mismos ajustes. Un doble clic en un punto restablece su valor neutro.", "Drag the points of the curve to change the same settings. Double-clicking a point restores its neutral value." },
            { "Guardar los cambios", "Saving changes" },
            { "Los cambios no se guardan automáticamente. Puede guardarlos en el perfil, crear uno nuevo o descartarlos.", "Changes are not saved automatically. They can be saved to the profile, saved as a new one or discarded." },
            { "Muestra una escena oscura del juego para ajustar el perfil sin necesidad de iniciarlo.", "Shows a dark game scene to adjust the profile without starting the game." },
            { "Seleccione el perfil que se aplicará al iniciar cada juego y si el HDR debe desactivarse durante su ejecución.", "Select the profile applied when each game starts and whether HDR is turned off while it is running." },
            { "Monitor predeterminado y HDR", "Default monitor and HDR" },
            { "Seleccione el monitor en el que se aplican los perfiles sin monitor asignado. El HDR también se puede activar o desactivar aquí.", "Select the monitor used by profiles with no assigned monitor. HDR can also be turned on or off here." },
            { "Actualizaciones y tutorial", "Updates and tutorial" },
            { "La aplicación busca actualizaciones al iniciarse. Desde aquí puede buscarlas manualmente y repetir este tutorial.", "The application checks for updates when it starts. Updates can be checked manually and this tutorial repeated from here." },
            { "Tutorial completado", "Tutorial completed" },
            { "Al cerrar la ventana, la aplicación permanece en el área de notificación de la barra de tareas y las combinaciones de teclas siguen disponibles.", "When the window is closed, the application remains in the notification area of the taskbar and the keyboard shortcuts stay available." },
            { "Descargando… {0} %", "Downloading… {0} %" },
            { "Instalando…", "Installing…" },
            { "Hay un juego en ejecución. Ciérrelo antes de actualizar.", "A game is running. Close it before updating." },
            { "Hay perfiles con cambios sin guardar. ¿Desea actualizar sin guardarlos?", "Some profiles have unsaved changes. Update without saving them?" },
            { "No se ha podido actualizar: {0}\n\n¿Desea abrir la página de descarga?", "Could not update: {0}\n\nOpen the download page?" },
            { "La descarga no es válida.", "The download is not valid." },
            { "El instalador ha devuelto el código {0}.", "The installer returned code {0}." },
            { "Curva de color. Sus puntos se pueden arrastrar para ajustar sombras, gamma, brillo y contraste.", "Color curve. Its points can be dragged to adjust shadows, gamma, brightness and contrast." },
            { "{0} (prueba {1})", "{0} (test {1})" },
            { "Cerrar imagen", "Close image" },
            { "El perfil se aplica en otro monitor ({0}). Los cambios no son visibles en esta ventana.", "The profile is applied to another monitor ({0}). Changes are not visible in this window." },
            { "Mover la ventana a ese monitor", "Move the window to that monitor" },
            { "Versiones", "Versions" },
            { "Novedades", "What's new" },
            { "NoBlackZone se ha actualizado a la versión {0}", "NoBlackZone has been updated to version {0}" },
            { "Aceptar", "OK" },
            { "Ver todas las versiones", "See all versions" },
            { "versión instalada", "installed version" },
            { "desplegada", "expanded" },
            { "plegada", "collapsed" },
            { "Seleccione una versión para consultar sus cambios.", "Select a version to view its changes." },
            { "Renombrar", "Rename" },
            { "Cambiar combinación de teclas", "Change keyboard shortcut" },
            { "Asignar a un juego", "Assign to a game" },
            { "Subir", "Move up" },
            { "Bajar", "Move down" },
            { "Intro", "Enter" },
            { "Supr", "Del" },
            { "Pasillo (ilustración)", "Corridor (illustration)" },
            { "Escape from Tarkov - Túnel", "Escape from Tarkov - Tunnel" },
            { "Imagen", "Image" },
            { "Ajuste el perfil hasta distinguir las paredes y el suelo sin que los negros se aclaren en exceso. Es una referencia: la iluminación varía según el mapa.", "Adjust the profile until the walls and floor are distinguishable without over-brightening the blacks. This is a reference: lighting varies between maps." },
            { "Versión {0}", "Version {0}" },
            { "Buscar actualizaciones", "Check for updates" },
            { "Buscando…", "Checking…" },
            { "La aplicación está actualizada.", "The application is up to date." },
            { "No se ha podido comprobar. Inténtelo más tarde.", "Could not check. Try again later." },
            { "Actualizar a la versión {0}", "Update to version {0}" },
            { "Nueva versión disponible: {0}", "New version available: {0}" },
            { "Imagen de prueba", "Test image" },
            { "Mantener pulsado: ver sin perfil", "Hold to view without profile" },
            { "Sin perfil", "No profile" },
            { "Ajuste el perfil hasta distinguir las tres siluetas, manteniendo negro el cuadro 0. Es una referencia: la iluminación varía según el mapa.", "Adjust the profile until the three figures are distinguishable while square 0 remains black. This is a reference: lighting varies between maps." },
            { "Importar", "Import" },
            { "Exportar", "Export" },
            { "Perfiles de NoBlackZone", "NoBlackZone profiles" },
            { "perfiles", "profiles" },
            { "Solo {0}", "Only {0}" },
            { "Todos los perfiles", "All profiles" },
            { "Perfil {0} exportado", "Profile {0} exported" },
            { "{0} perfiles exportados", "{0} profiles exported" },
            { "Perfiles importados: {0}", "Profiles imported: {0}" },
            { "No se ha podido exportar: {0}", "Could not export: {0}" },
            { "No se ha podido importar: {0}", "Could not import: {0}" },
            { "El archivo no contiene perfiles de NoBlackZone.", "The file does not contain NoBlackZone profiles." },
            { "Importar perfiles", "Import profiles" },
            { "Seleccione los perfiles que desea añadir. Los existentes no se modifican.", "Select the profiles to add. Existing profiles are not changed." },
            { "Cancelar", "Cancel" },
        };
    }

    public class Profile
    {
        public string Name { get; set; }
        public int Brightness { get; set; }   // -100..100
        public int Contrast { get; set; }     // -100..99
        public double Gamma { get; set; }     // 0.50..4.00
        public int Shadows { get; set; }      // 0..100: aclara solo las zonas oscuras
        public int Vibrance { get; set; }     // 0..100; 50 = la que tenga el usuario en NVIDIA
        public int Warmth { get; set; }       // -100 (fria)..100 (calida)
        public string Monitor { get; set; }   // "" = el predeterminado; "*" = todos; si no, ruta del monitor
        public string MonitorName { get; set; }
        public int Mods { get; set; }         // 1=Alt 2=Ctrl 4=Shift
        public int Key { get; set; }
        public Profile() { Name = "Perfil"; Gamma = 1.0; Vibrance = 50; Monitor = ""; MonitorName = ""; }
        public Profile Clone() { return (Profile)MemberwiseClone(); }
        // Borrador sin guardar: copia con otros valores que recuerda de que perfil sale
        [ScriptIgnore] public Profile Base;
        [ScriptIgnore] public Profile Root { get { return Base ?? this; } }
        public void CopyColor(Profile p) { Shadows = p.Shadows; Brightness = p.Brightness; Contrast = p.Contrast; Gamma = p.Gamma; Vibrance = p.Vibrance; Warmth = p.Warmth; }
        public bool SameColor(Profile p)
        {
            return Shadows == p.Shadows && Brightness == p.Brightness && Contrast == p.Contrast && Vibrance == p.Vibrance && Warmth == p.Warmth
                && Math.Round(Gamma * 100) == Math.Round(p.Gamma * 100);
        }
        static int Clamp(int v, int lo, int hi) { return Math.Max(lo, Math.Min(hi, v)); }
        // Corrige los valores que se salgan de los limites
        public void Fix()
        {
            Brightness = Clamp(Brightness, -100, 100); Contrast = Clamp(Contrast, -100, 99);
            Shadows = Clamp(Shadows, 0, 100); Vibrance = Clamp(Vibrance, 0, 100); Warmth = Clamp(Warmth, -100, 100);
            Gamma = double.IsNaN(Gamma) ? 1.0 : Math.Max(0.5, Math.Min(4.0, Gamma));
            if (Monitor == null) Monitor = "";
        }
        public override string ToString() { return Name; }
    }

    public class Game
    {
        public string Name { get; set; }
        public string Process { get; set; }
        public string Profile { get; set; }   // "" = no aplica ninguno
        public bool HdrOff { get; set; }
        public bool HdrRestore { get; set; }
        public Game() { Name = ""; Process = ""; Profile = ""; HdrOff = true; HdrRestore = true; }
        public string Key
        {
            get
            {
                string p = (Process ?? "").Trim().ToLowerInvariant();
                return p.EndsWith(".exe") ? p.Substring(0, p.Length - 4) : p;
            }
        }
    }

    public class Config
    {
        public List<Profile> Profiles { get; set; }
        public List<Game> Games { get; set; }
        public string Monitor { get; set; }        // predeterminado: "*" = todos; si no, ruta del monitor
        public string MonitorName { get; set; }
        public string Language { get; set; }       // "es" o "en"
        public bool KeepApplied { get; set; }
        public bool LivePreview { get; set; }
        public bool ShowNotice { get; set; }
        public int NoticePlace { get; set; }           // indice de Notice.Places
        public string LastCheck { get; set; }          // dia de la ultima consulta, aaaa-mm-dd
        public string NewVersion { get; set; }         // version mas nueva que se ha visto
        public string Scene { get; set; }              // imagen de prueba elegida; "" = la dibujada
        public string SeenVersion { get; set; }        // ultima version cuyas novedades se han visto; "" = anterior a la 1.5
        public string SeenTour { get; set; }           // version del ultimo tutorial visto; "" = ninguno
        public int WindowWidth { get; set; }           // tamano de la ventana al 100 %; 0 = el minimo
        public int WindowHeight { get; set; }
        public bool Maximized { get; set; }
        public Dictionary<string, int> Shortcuts { get; set; }   // atajo general -> teclas (Shortcut.Pack)
        public List<string> HdrPending { get; set; }   // monitores cuyo HDR apago la app y hay que devolver

        public Config()
        {
            Profiles = new List<Profile>(); Games = new List<Game>();
            Monitor = ""; MonitorName = "";
            Language = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" ? "es" : "en";
            KeepApplied = true; LivePreview = true; ShowNotice = true; LastCheck = NewVersion = SeenVersion = SeenTour = ""; Scene = SceneImage.All[0].File; HdrPending = new List<string>(); Shortcuts = new Dictionary<string, int>();
        }

        // Instalada: en la carpeta de datos del usuario. Suelta: junto al .exe.
        public static string Folder { get { return FolderFor(Path.GetDirectoryName(Application.ExecutablePath)); } }
        public static string FolderFor(string exeFolder)
        {
            if (!File.Exists(Path.Combine(exeFolder, "unins000.exe"))) return exeFolder;   // lo crea el instalador
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NoBlackZone");
        }
        public static string FilePath { get { return Path.Combine(Folder, "NoBlackZone.json"); } }

        public static Config Defaults()
        {
            // Valores importados de RivaTuner (gamma 50/60/65 => 1.0/2.0/2.5)
            var c = new Config { SeenVersion = Updates.Current.ToString() };   // instalacion nueva: nada que contar
            c.Profiles.Add(new Profile { Name = c.Language == "en" ? "Default" : "Por defecto", Mods = 3, Key = (int)Keys.D0 });
            c.Profiles.Add(new Profile { Name = "Tarkov Low", Contrast = 5, Gamma = 2.0, Mods = 3, Key = (int)Keys.D9 });
            c.Profiles.Add(new Profile { Name = "Tarkov Full", Contrast = 5, Gamma = 2.5, Mods = 3, Key = (int)Keys.D8 });
            c.Games.Add(new Game { Name = "Escape from Tarkov", Process = "EscapeFromTarkov" });
            return c;
        }

        public static Config Load()
        {
            if (!File.Exists(FilePath)) return Defaults();
            try
            {
                string text = File.ReadAllText(FilePath, Encoding.UTF8);
                var js = new JavaScriptSerializer();
                var c = js.Deserialize<Config>(text);
                if (c == null || c.Profiles == null || c.Profiles.Count == 0) throw new InvalidDataException();
                var raw = (Dictionary<string, object>)js.DeserializeObject(text);
                if (!raw.ContainsKey("Games")) c.Games = new List<Game> { FromVersion1(raw) };
                if (c.Games == null) c.Games = new List<Game>();
                if (c.Shortcuts == null) c.Shortcuts = new Dictionary<string, int>();
                if (c.HdrPending == null) c.HdrPending = new List<string>();
                foreach (var p in c.Profiles) p.Fix();
                return c;
            }
            catch (Exception)
            {
                // No se pierde el archivo danado: se aparta y se empieza con los valores iniciales
                try { File.Copy(FilePath, FilePath + ".danado", true); } catch (Exception) { }
                return Defaults();
            }
        }

        // La version 1 solo admitia un juego, con sus opciones sueltas
        static Game FromVersion1(Dictionary<string, object> raw)
        {
            Func<string, object, object> get = (k, d) => raw.ContainsKey(k) && raw[k] != null ? raw[k] : d;
            string process = (string)get("AutoProcess", "EscapeFromTarkov");
            return new Game
            {
                Process = process, Name = process.StartsWith("EscapeFromTarkov", StringComparison.OrdinalIgnoreCase) ? "Escape from Tarkov" : process,
                Profile = (bool)get("Auto", false) ? (string)get("AutoProfile", "") : "",
                HdrOff = (bool)get("HdrOffInGame", true), HdrRestore = (bool)get("HdrRestoreAfter", true)
            };
        }

        public void Save() { Files.Write(FilePath, new JavaScriptSerializer().Serialize(this)); }
    }

    static class Files
    {
        // Escribe aparte y sustituye, para no dejar nunca un archivo a medias
        public static void Write(string path, string text)
        {
            string tmp = path + ".tmp";
            for (int i = 0; ; i++)   // el antivirus puede tener el archivo cogido un instante
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(tmp, text, Encoding.UTF8);
                    if (File.Exists(path)) File.Replace(tmp, path, null); else File.Move(tmp, path);
                    return;
                }
                catch (Exception ex)
                {
                    if (i == 5 || !(ex is IOException || ex is UnauthorizedAccessException)) throw;
                    System.Threading.Thread.Sleep(40);
                }
        }
    }

    // Mira en GitHub si hay una version mas nueva. No envia datos del usuario y no descarga ni instala nada.
    public static class Updates
    {
        public const string Page = "https://github.com/jesus1pinilla/NoBlackZone/releases/latest";
        const string Api = "https://api.github.com/repos/jesus1pinilla/NoBlackZone/releases/latest";
        const string Files = "https://github.com/jesus1pinilla/NoBlackZone/releases/latest/download/";

        public static Version Current { get { var v = Assembly.GetExecutingAssembly().GetName().Version; return new Version(v.Major, v.Minor, v.Build); } }

        static int Trial { get { return Assembly.GetExecutingAssembly().GetName().Version.Revision; } }
        public static string Name(Version v) { return v.Build > 0 ? v.ToString(3) : v.ToString(2); }   // 1.5.0 -> 1.5
        public static string CurrentName { get { return Trial > 0 ? L.T("{0} (prueba {1})", Name(Current), Trial) : Name(Current); } }

        // "v1.5" o "v1.5.0" -> 1.5.0; null si no se entiende
        public static Version Parse(string tag)
        {
            Version v; tag = (tag ?? "").Trim().TrimStart('v', 'V');
            if (!Version.TryParse(tag, out v)) return null;
            return new Version(v.Major, v.Minor, Math.Max(0, v.Build));
        }
        public static bool IsNew(string tag) { var v = Parse(tag); return v != null && (v > Current || v == Current && Trial > 0); }   // quien tiene la de prueba recibe la publicada

        // Descarga un archivo de la ultima version publicada y lo comprueba: huella SHA-256 y numero de version
        public static void Fetch(string name, string target, Action<int> progress)
        {
            string hash = null;
            using (var m = new MemoryStream())
            {
                Download("SHA256.txt", m, 1 << 16, null);
                foreach (var line in Encoding.ASCII.GetString(m.ToArray()).Split('\n'))
                {
                    var p = line.Trim().Split(new[] { ' ', '*' }, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length == 2 && p[1] == name) hash = p[0];
                }
            }
            string got;
            using (var f = new FileStream(target, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            {
                Download(name, f, 200 << 20, progress);
                f.Position = 0; using (var sha = System.Security.Cryptography.SHA256.Create()) got = BitConverter.ToString(sha.ComputeHash(f)).Replace("-", "");
            }
            if (hash == null || !got.Equals(hash, StringComparison.OrdinalIgnoreCase) || !IsNew((FileVersionInfo.GetVersionInfo(target).FileVersion ?? "").Trim()))
                throw new InvalidDataException(L.T("La descarga no es válida."));
        }

        static void Download(string name, Stream to, int limit, Action<int> progress)
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;   // TLS 1.2
            var q = (HttpWebRequest)WebRequest.Create(Files + name); q.UserAgent = "NoBlackZone"; q.Timeout = q.ReadWriteTimeout = 20000;
            using (var a = q.GetResponse()) using (var s = a.GetResponseStream())
            {
                if (a.ResponseUri.Scheme != q.RequestUri.Scheme) throw new InvalidDataException(L.T("La descarga no es válida."));   // nunca de https a http
                var b = new byte[65536]; long sum = 0, total = a.ContentLength; int n, last = -1;
                while ((n = s.Read(b, 0, b.Length)) > 0)
                {
                    sum += n; if (sum > limit) throw new InvalidDataException(L.T("La descarga no es válida."));
                    to.Write(b, 0, n); int pct = total > 0 ? (int)(sum * 100 / total) : 0;
                    if (progress != null && pct != last) { last = pct; progress(pct); }
                }
                if (total > 0 && sum != total) throw new InvalidDataException(L.T("La descarga no es válida."));
            }
        }

        // Llama a done con la version publicada, o con null si no se ha podido saber
        public static void Check(Action<Version> done)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                Version v = null;
                try
                {
                    ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;   // TLS 1.2
                    var q = (HttpWebRequest)WebRequest.Create(Api);
                    q.UserAgent = "NoBlackZone"; q.Accept = "application/vnd.github+json"; q.Timeout = q.ReadWriteTimeout = 10000;
                    using (var a = q.GetResponse()) using (var s = new StreamReader(a.GetResponseStream(), Encoding.UTF8))
                    {
                        var o = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(s.ReadToEnd());
                        v = Parse(o["tag_name"] as string);
                    }
                }
                catch (Exception) { }   // sin conexion o respuesta rara: se vuelve a mirar mas tarde
                done(v);
            });
        }
    }

    // Cambios de cada version. Se leen de CHANGELOG.md y CHANGELOG.en.md, que van dentro del .exe.
    public class Release
    {
        public Version Number;
        public readonly List<KeyValuePair<string, List<string>>> Sections = new List<KeyValuePair<string, List<string>>>();

        public static List<Release> All(string language)
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(language == "en" ? "CHANGELOG.en.md" : "CHANGELOG.md"))
            using (var r = new StreamReader(s, Encoding.UTF8)) return Read(r.ReadToEnd());
        }

        public static List<Release> Read(string text)
        {
            var all = new List<Release>(); Release now = null;
            foreach (var raw in text.Split('\n'))
            {
                string line = raw.Trim();
                if (line.StartsWith("## [")) { var v = Updates.Parse(line.Substring(4).Split(']')[0]); now = v == null ? null : new Release { Number = v }; if (now != null) all.Add(now); }
                else if (now == null) continue;
                else if (line.StartsWith("### ")) now.Sections.Add(new KeyValuePair<string, List<string>>(line.Substring(4), new List<string>()));
                else if (line.StartsWith("- ") && now.Sections.Count > 0) now.Sections[now.Sections.Count - 1].Value.Add(line.Substring(2).Replace("*", "").Replace("`", ""));
            }
            return all;
        }

        // Lo que hay que ensenar a quien viene de "seen". Sin ese dato viene de antes de la 1.5, y si es mayor que la actual,
        // de cuando esas mismas versiones se llamaban 2.x: en los dos casos, solo lo de esta.
        public static List<Release> Since(string seen, List<Release> all)
        {
            var from = Updates.Parse(seen); var me = Updates.Current;
            return all.FindAll(r => r.Number <= me && (from == null || from > me ? r.Number == me : r.Number > from));
        }
    }

    // Registro de actividad: solo en este equipo, para averiguar que paso si algo falla. No se envia a ningun sitio.
    public static class Log
    {
        const int MaxSize = 256 * 1024;
        static readonly object gate = new object();
        public static string Last = "";
        public static string FilePath { get { return Path.Combine(Config.Folder, "NoBlackZone.log"); } }

        public static void Add(string text, params object[] args)
        {
            Last = text = args.Length > 0 ? L.T(text, args) : L.T(text);
            lock (gate)
                try
                {
                    Directory.CreateDirectory(Config.Folder); var f = new FileInfo(FilePath);
                    if (f.Exists && f.Length > MaxSize)   // se queda con la mitad mas reciente
                    {
                        string old = File.ReadAllText(FilePath, Encoding.UTF8); int cut = old.IndexOf('\n', old.Length / 2);
                        File.WriteAllText(FilePath, cut < 0 ? "" : old.Substring(cut + 1), Encoding.UTF8);
                    }
                    File.AppendAllText(FilePath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture) + "  " + text.Replace("\r", " ").Replace("\n", " ") + "\r\n", Encoding.UTF8);
                }
                catch (Exception) { }   // sin registro la aplicacion funciona igual
        }

        public static void Start(Config c)
        {
            Add("---- NoBlackZone {0}, {1}, idioma: {2}", Assembly.GetExecutingAssembly().GetName().Version, WindowsName(), c.Language);
            foreach (var m in Display.List()) { var h = Hdr.Get(m.Id); Add("Monitor: {0}. HDR: {1}", m.Name + (m.Primary ? " (" + L.T("principal") + ")" : ""), h == null ? "-" : L.YesNo(h == true)); }
            Add("Saturación disponible: {0}. Restaurar el perfil: {1}", L.YesNo(Vibrance.Available), L.YesNo(c.KeepApplied));
        }

        static string WindowsName()
        {
            using (var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                return k == null ? "Windows" : "Windows " + k.GetValue("DisplayVersion") + " build " + k.GetValue("CurrentBuild");
        }
    }

    // Archivo para compartir perfiles. No lleva datos de monitores ni de juegos.
    public static class Share
    {
        public const string Extension = ".nbz";
        const int MaxProfiles = 200, MaxName = 30;

        public static string Text(IEnumerable<Profile> profiles)
        {
            var items = new List<object>();
            foreach (var p in profiles)
                items.Add(new { p.Name, p.Shadows, p.Brightness, p.Contrast, p.Gamma, p.Vibrance, p.Warmth, p.Mods, p.Key });
            return new JavaScriptSerializer().Serialize(new { NoBlackZone = 1, Profiles = items });
        }

        // Admite tambien un NoBlackZone.json. El archivo puede venir de cualquiera: se comprueba todo.
        public static List<Profile> Read(string text)
        {
            var r = new List<Profile>();
            try
            {
                var js = new JavaScriptSerializer();
                var raw = (Dictionary<string, object>)js.DeserializeObject(text);
                foreach (var o in (object[])raw["Profiles"])
                {
                    var p = js.ConvertToType<Profile>(o);
                    if (p == null || r.Count == MaxProfiles) continue;
                    p.Monitor = p.MonitorName = ""; p.Fix();
                    p.Name = CleanName(p.Name);
                    bool function = p.Key >= (int)Keys.F1 && p.Key <= (int)Keys.F24;
                    if (p.Key < 8 || p.Key > 254 || (p.Mods & ~7) != 0 || ((p.Mods & 3) == 0 && !function)) p.Key = p.Mods = 0;   // sin Ctrl ni Alt bloquearia una tecla normal
                    r.Add(p);
                }
            }
            catch (Exception) { r.Clear(); }
            if (r.Count == 0) throw new InvalidDataException(L.T("El archivo no contiene perfiles de NoBlackZone."));
            return r;
        }

        static string CleanName(string n)
        {
            var b = new StringBuilder();
            foreach (char ch in n ?? "") if (!char.IsControl(ch) && b.Length < MaxName) b.Append(ch);
            n = b.ToString().Trim();
            return n.Length > 0 ? n : L.T("Nuevo perfil");
        }
    }

    // Saturacion de NVIDIA (digital vibrance). NVAPI no documenta estas funciones: si faltan o fallan, se desactiva.
    public static class Vibrance
    {
        [DllImport("nvapi64.dll", EntryPoint = "nvapi_QueryInterface", CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr Query(uint id);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int InitFn();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int HandleFn([MarshalAs(UnmanagedType.LPStr)] string name, out IntPtr h);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int InfoFn(IntPtr h, uint output, ref Info i);
        [StructLayout(LayoutKind.Sequential)] struct Info { public uint Version; public int Current, Min, Max, Default; }
        static HandleFn handle; static InfoFn read, write;
        public static readonly bool Available = Init();

        static T Fn<T>(uint id) { return (T)(object)Marshal.GetDelegateForFunctionPointer(Query(id), typeof(T)); }

        static bool Init()
        {
            try
            {
                if (Fn<InitFn>(0x0150E828)() != 0) return false;
                handle = Fn<HandleFn>(0x35C29134); read = Fn<InfoFn>(0x0E45002D); write = Fn<InfoFn>(0x4A82C2B1);
                return true;
            }
            catch (Exception) { return false; }   // sin NVIDIA, proceso de 32 bits o driver sin estas funciones
        }

        static bool Read(string gdi, out IntPtr h, out Info i)
        {
            i = new Info { Version = 20 | 0x10000 }; h = IntPtr.Zero;
            return Available && handle(gdi, out h) == 0 && read(h, 0, ref i) == 0 && i.Max > i.Min;
        }

        // -1 = este monitor no lo admite
        public static int Get(string gdi)
        {
            IntPtr h; Info i;
            return Read(gdi, out h, out i) ? i.Current : -1;
        }

        public static bool Set(string gdi, int level)
        {
            IntPtr h; Info i;
            if (!Read(gdi, out h, out i)) return false;
            level = Math.Max(i.Min, Math.Min(i.Max, level));
            if (i.Current == level) return true;
            i.Current = level;
            return write(h, 0, ref i) == 0;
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
        public override string ToString() { return Name; }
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

        // Sombras, contraste, gamma y brillo. Con sombras a 0 es la misma formula que RivaTuner 2.24.
        // Salida (0-65535) de un nivel de entrada (0-255)
        public static ushort Level(Profile p, int i) { return Level(p, i, 1); }
        static ushort Level(Profile p, int i, double share)
        {
            double v = Lift(i / 255.0, p.Shadows) * 255;
            if (p.Contrast < 0) v = (v - 128) * (p.Contrast + 128) / 128.0 + 128;
            else if (p.Contrast > 0) v = (v - 127) * 127.0 / (127 - Math.Min(99, p.Contrast)) + 127;
            v = Math.Pow(Math.Max(0, v) / 255.0, 1.0 / p.Gamma) * 255.0 + p.Brightness;
            int w = (int)Math.Round(Math.Max(0, Math.Min(255, v)) * share * 257), id = i * 257;
            // Windows rechaza la curva entera si algun punto se aleja mas de esto del valor neutro
            return (ushort)Math.Max(id - 32767, Math.Min(id + 32767, w));
        }

        static readonly double[] Warm = { 0, 0.23, 0.46 }, Cold = { 0.21, 0.145, 0 };   // al maximo, unos 3500 K y 10000 K
        public static ushort[] Ramp(Profile p)
        {
            var r = new ushort[768];
            for (int ch = 0; ch < 3; ch++)
            {
                // Temperatura: baja el azul y algo el verde (calida), o el rojo y algo el verde (fria)
                double share = 1 - Math.Abs(p.Warmth) / 100.0 * (p.Warmth > 0 ? Warm : Cold)[ch];
                for (int i = 0; i < 256; i++) r[ch * 256 + i] = Level(p, i, share);
            }
            return r;
        }

        // Aclara por debajo del 60 % de luz y deja igual el negro puro y todo lo demas
        static double Lift(double x, int shadows)
        {
            const double top = 0.6;
            return x >= top ? x : x + 2.2 * shadows / 100.0 * x * (1 - x / top) * (1 - x / top);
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

    // Una combinacion de teclas: la de un perfil o la de una accion general
    public class Shortcut
    {
        public string Id, Title; public int Mods, Key, Row = -1, Step;
        public bool Repeats { get { return Step != 0; } }   // los ajustes se repiten al mantener pulsado
        public static readonly Shortcut[] All =
        {
            new Shortcut { Id = "Next", Title = "Perfil siguiente" },
            new Shortcut { Id = "ShadowsUp", Title = "Aumentar sombras", Row = 0, Step = 5 },
            new Shortcut { Id = "ShadowsDown", Title = "Reducir sombras", Row = 0, Step = -5 },
            new Shortcut { Id = "GammaUp", Title = "Aumentar gamma", Row = 3, Step = 5 },
            new Shortcut { Id = "GammaDown", Title = "Reducir gamma", Row = 3, Step = -5 },
            new Shortcut { Id = "Reset", Title = "Restablecer color" }
        };
        public static int Pack(int mods, int key) { return key == 0 ? 0 : mods << 16 | key; }
        public Shortcut With(Config c)
        {
            var s = (Shortcut)MemberwiseClone(); int v;
            if (c.Shortcuts.TryGetValue(Id, out v) && v > 0 && (v & 0xffff) < 255 && v >> 16 < 8) { s.Mods = v >> 16; s.Key = v & 0xffff; }
            return s;
        }
    }

    public class HotkeyWindow : NativeWindow, IDisposable
    {
        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint vk);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
        int count;
        public Action<int> Pressed;   // posicion en la lista registrada
        public HotkeyWindow() { CreateHandle(new CreateParams()); }
        // Devuelve las posiciones que Windows ha rechazado porque las usa otro programa
        public List<int> Register(List<Shortcut> all)
        {
            Clear();
            var failed = new List<int>();
            for (int i = 0; i < all.Count; i++)
                if (all[i].Key != 0 && !RegisterHotKey(Handle, i + 1, (uint)all[i].Mods | (all[i].Repeats ? 0u : 0x4000u), (uint)all[i].Key))
                    failed.Add(i);
            count = all.Count;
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
        static readonly Dictionary<int, string> Names = new Dictionary<int, string>
        {
            { (int)Keys.Up, "Flecha arriba" }, { (int)Keys.Down, "Flecha abajo" }, { (int)Keys.Left, "Flecha izquierda" }, { (int)Keys.Right, "Flecha derecha" },
            { (int)Keys.PageUp, "Re Pág" }, { (int)Keys.PageDown, "Av Pág" }, { (int)Keys.Home, "Inicio" }, { (int)Keys.End, "Fin" }, { (int)Keys.Insert, "Insertar" }, { (int)Keys.Delete, "Supr" },
            { (int)Keys.Add, "Num +" }, { (int)Keys.Subtract, "Num -" }, { (int)Keys.Multiply, "Num *" }, { (int)Keys.Divide, "Num /" }, { (int)Keys.Oemplus, "+" }, { (int)Keys.OemMinus, "-" }, { (int)Keys.Oemcomma, "," }, { (int)Keys.OemPeriod, "." }
        };
        public static string Describe(int mods, int key)
        {
            if (key == 0) return L.T("Sin asignar");
            string s = "";
            if ((mods & 2) != 0) s += "Ctrl + ";
            if ((mods & 1) != 0) s += "Alt + ";
            if ((mods & 4) != 0) s += L.T("Mayús") + " + ";
            if (key >= (int)Keys.D0 && key <= (int)Keys.D9) return s + (char)key;
            if (key >= (int)Keys.NumPad0 && key <= (int)Keys.NumPad9) return s + "Num " + (key - (int)Keys.NumPad0);
            string known; return s + (Names.TryGetValue(key, out known) ? L.T(known) : ((Keys)key).ToString());
        }
        protected override void OnEnter(EventArgs e) { base.OnEnter(e); Text = L.T("Presione la combinación…"); }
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
                if ((mods & 3) == 0 && !alone) { Text = L.T("Debe incluir Ctrl o Alt"); return true; }
                SetHotkey(mods, (int)k);
            }
            if (HotkeyChanged != null) HotkeyChanged(this, EventArgs.Empty);
            return true;
        }
    }

    // Curva del perfil. Cada punto mueve un ajuste: se arrastra arriba o abajo y la curva lo sigue.
    public class CurveView : Control
    {
        public class Grip { public int Row, At, Min, Max, Neutral; }
        public Profile P; public Grip[] Grips = new Grip[0]; public Func<int, string> Caption;
        public event Action<int, int> Moved;   // ajuste, valor nuevo
        public event Action<int> Hot;          // ajuste senalado; -1 = ninguno
        int hot = -1, from; float start; bool drag;
        public CurveView() { DoubleBuffered = true; Cursor = Cursors.SizeNS; }

        float X(int level) { return (Width - 1) * level / 255f; }
        float Y(int level) { return (Height - 1) * (1 - Display.Level(P, level) / 65535f); }

        static void Set(Profile p, int row, int v) { if (row == 0) p.Shadows = v; else if (row == 1) p.Brightness = v; else if (row == 2) p.Contrast = v; else p.Gamma = v / 100.0; }
        static int Get(Profile p, int row) { return row == 0 ? p.Shadows : row == 1 ? p.Brightness : row == 2 ? p.Contrast : (int)Math.Round(p.Gamma * 100); }

        // Valor del ajuste con el que la curva pasa mas cerca de "level" (0-65535) en ese punto. Si empatan, el mas parecido al actual.
        public static int Solve(Profile p, Grip g, double level)
        {
            var t = p.Clone(); int now = Get(p, g.Row), best = now; double miss = double.MaxValue;
            for (int v = g.Min; v <= g.Max; v++)
            {
                Set(t, g.Row, v); double d = Math.Abs(Display.Level(t, g.At) - level);
                if (d < miss || d == miss && Math.Abs(v - now) < Math.Abs(best - now)) { miss = d; best = v; }
            }
            return best;
        }

        int Nearest(int x)
        {
            int best = -1; for (int i = 0; i < Grips.Length; i++) if (best < 0 || Math.Abs(X(Grips[i].At) - x) < Math.Abs(X(Grips[best].At) - x)) best = i;
            return best;
        }
        void Point(int i) { if (i == hot) return; hot = i; Invalidate(); if (Hot != null) Hot(i < 0 ? -1 : Grips[i].Row); }
        void Send(int v) { if (Moved != null) Moved(Grips[hot].Row, v); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e); if (P == null || e.Button != MouseButtons.Left) return;
            Point(Nearest(e.X)); if (hot < 0) return;
            drag = true; from = e.Y; start = Y(Grips[hot].At);   // se mueve lo mismo que el raton, sin saltar hasta el
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e); if (P == null) return;
            if (!drag) { Point(Nearest(e.X)); return; }
            if (e.Y != from) { Send(Solve(P, Grips[hot], 65535.0 * (1 - (start + e.Y - from) / (Height - 1)))); Update(); }
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (e.Button == MouseButtons.Left) drag = false; }
        protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) drag = false; }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); if (!drag) Point(-1); }
        protected override void OnMouseDoubleClick(MouseEventArgs e) { base.OnMouseDoubleClick(e); if (e.Button == MouseButtons.Left && hot >= 0) { drag = false; Send(Grips[hot].Neutral); } }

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
            float k = Font.Height * 0.27f;
            for (int i = 0; i < Grips.Length; i++)
            {
                float q = i == hot ? k * 1.5f : k, x = X(Grips[i].At), y = Math.Max(q, Math.Min(h - q, Y(Grips[i].At)));
                using (var b = new SolidBrush(i == hot ? Theme.Accent : Theme.Back)) g.FillEllipse(b, x - q, y - q, 2 * q, 2 * q);
                using (var pen = new Pen(Theme.Accent, 2f)) g.DrawEllipse(pen, x - q, y - q, 2 * q, 2 * q);
            }
            // nombre y valor, en la esquina que la curva suele dejar libre
            if (hot >= 0 && Caption != null) TextRenderer.DrawText(g, Caption(Grips[hot].Row), Font, new Rectangle(0, 0, w - 4, h - 3), Theme.Text, Theme.Back, TextFormatFlags.Right | TextFormatFlags.Bottom | TextFormatFlags.NoPrefix);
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
                    Logo.Draw(g, "nombre.png", new RectangleF(128 * k, 18 * k, 322 * k, 33 * k));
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
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; Color on = Enabled ? Theme.Accent : Theme.Line;
            float y = Height / 2f, x = Pos(val), n = Pos(Neutral), r = Height / 4.6f;
            using (var p = new Pen(Theme.Line, 4) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(p, Pad, y, Width - Pad, y);
            using (var p = new Pen(Theme.Dim, 1)) g.DrawLine(p, n, y - r, n, y + r);
            if (Math.Abs(x - n) > 1) using (var p = new Pen(on, 4)) g.DrawLine(p, n, y, x, y);
            using (var b = new SolidBrush(Theme.Back)) g.FillEllipse(b, x - r, y - r, 2 * r, 2 * r);
            using (var p = new Pen(on, Focused ? 3.5f : 2.2f)) g.DrawEllipse(p, x - r, y - r, 2 * r, 2 * r);
            using (var b = new SolidBrush(on)) g.FillEllipse(b, x - r / 3, y - r / 3, 2 * r / 3, 2 * r / 3);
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
        public static readonly string[] Places = { "Superior central", "Superior izquierda", "Superior derecha", "Inferior central" };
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

    class MenuRenderer : ToolStripProfessionalRenderer
    {
        public MenuRenderer() : base(new MenuColors()) { }
        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = Theme.Text; base.OnRenderArrow(e); }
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

    // Decide que perfil va en cada monitor. No depende de la ventana.
    public class Engine
    {
        public Config Cfg;
        Func<string> status = () => "";
        public string Status { get { return status(); } set { status = () => value; } }   // se redacta al mostrarlo, para que siga al idioma
        public Action Changed, SaveNeeded;
        public Action<string, string, bool, string> Announce;   // titulo, detalle, hay cambio de HDR, monitor
        readonly Dictionary<string, Profile> active = new Dictionary<string, Profile>();   // monitor -> perfil
        readonly HashSet<Game> running = new HashSet<Game>();
        Dictionary<string, int> saved = new Dictionary<string, int>();   // monitor tocado -> saturacion que tenia
        int forceTicks;   // al cambiar el HDR Windows borra la curva: se vuelve a poner
        string hdrMessage;

        public static string StatePath { get { return Path.Combine(Config.Folder, "NoBlackZone.estado.json"); } }

        public Engine(Config c) { Cfg = c; status = () => L.T("Ningún perfil aplicado"); Recover(); }

        // ---------- recuperacion ----------
        // El archivo de estado existe solo mientras hay color puesto. Si sigue ahi al arrancar, la app no se cerro bien.
        void Recover()
        {
            if (!File.Exists(StatePath)) return;
            try { saved = new JavaScriptSerializer().Deserialize<Dictionary<string, int>>(File.ReadAllText(StatePath)) ?? saved; } catch (Exception) { }
            if (saved.Count == 0) { WriteState(); return; }
            CleanUnused();
            Log.Add("Color restablecido tras un cierre incorrecto");
            status = () => L.T("La aplicación no se cerró correctamente. Se ha restablecido el color original.");
        }

        void WriteState()
        {
            try { if (saved.Count == 0) File.Delete(StatePath); else Files.Write(StatePath, new JavaScriptSerializer().Serialize(saved)); }
            catch (Exception) { }   // sin permiso de escritura la app sigue funcionando, solo se pierde la recuperacion
        }

        // Limpia los monitores tocados que ya no tienen perfil; los desconectados esperan a volver
        void CleanUnused()
        {
            var all = Display.List();
            foreach (var id in new List<string>(saved.Keys))
            {
                if (active.ContainsKey(id)) continue;
                var ms = Display.Resolve(id, all);
                if (ms.Count == 1 && !active.ContainsKey(ms[0].Id)) Clean(ms[0], id);
            }
        }

        void Clean(MonitorInfo m, string id)
        {
            Display.Set(m.Gdi, Display.Ramp(new Profile()));
            if (saved[id] >= 0) Vibrance.Set(m.Gdi, saved[id]);
            saved.Remove(id); WriteState();
        }

        // ---------- perfiles ----------
        public string Spec(Profile p) { return string.IsNullOrEmpty(p.Root.Monitor) ? Cfg.Monitor : p.Root.Monitor; }
        // Lo que hay en pantalla de un perfil: el mismo, un borrador suyo o nada
        public Profile Shown(Profile p) { foreach (var a in active.Values) if (a.Root == p.Root) return a; return null; }
        public bool IsActive(Profile p) { return Shown(p) != null; }
        public bool AnyActive { get { return active.Count > 0; } }
        public string ActiveNames()
        {
            var n = new List<string>();
            foreach (var p in active.Values) if (!n.Contains(p.Root.Name)) n.Add(p.Root.Name);
            return string.Join(", ", n.ToArray());
        }

        // Perfil que cambian los atajos generales: el del monitor predeterminado o, si no tiene, cualquiera de los aplicados
        public Profile Main()
        {
            Profile p;
            foreach (var m in Display.Resolve(Cfg.Monitor, Display.List())) if (active.TryGetValue(m.Id, out p)) return p.Root;
            foreach (var a in active.Values) return a.Root;
            return null;
        }

        public bool Apply(Profile p)
        {
            var targets = Display.Resolve(Spec(p), Display.List());
            foreach (var id in new List<string>(active.Keys))
                if (active[id].Root == p.Root && !targets.Exists(m => m.Id == id)) active.Remove(id);
            bool ok = targets.Count > 0, color = true; var names = new List<string>();
            foreach (var m in targets)
            {
                active[m.Id] = p; names.Add(m.Name);
                if (!Push(m, p, ref color)) ok = false;
            }
            CleanUnused();
            string who = p.Root.Name, where = string.Join(", ", names.ToArray());
            if (targets.Count == 0) status = () => L.T("No se encuentra el monitor asignado a {0}. Revise la configuración del perfil.", who);
            else if (!ok) status = () => L.T("Windows ha rechazado el perfil {0}.", who);
            else status = () => L.T("{0} aplicado en {1}", who, where) + (color ? "" : ". " + L.T("La saturación no está disponible en ese monitor."));
            if (!ok) Log.Add(targets.Count == 0 ? "Perfil {0} no aplicado: monitor no encontrado" : "Perfil {0} no aplicado: rechazado por Windows", who);
            Notify();
            return ok;
        }

        bool Push(MonitorInfo m, Profile p, ref bool color)
        {
            if (!saved.ContainsKey(m.Id)) { saved[m.Id] = Vibrance.Get(m.Gdi); WriteState(); }
            int own = saved[m.Id];
            if (own < 0) { if (p.Vibrance != 50) color = false; } else if (!Vibrance.Set(m.Gdi, p.Vibrance == 50 ? own : p.Vibrance)) color = false;
            return Display.Set(m.Gdi, Display.Ramp(p));
        }

        public void Remove(Profile p)
        {
            foreach (var id in new List<string>(active.Keys)) if (active[id].Root == p.Root) active.Remove(id);
            CleanUnused(); Notify();
        }

        void Clear(List<MonitorInfo> ms)
        {
            foreach (var m in ms) active.Remove(m.Id);
            CleanUnused(); status = () => L.T("Color restablecido"); Notify();
        }

        public void Reset() { active.Clear(); CleanUnused(); status = () => L.T("Ningún perfil aplicado"); Notify(); }

        // Cambia el monitor predeterminado: los perfiles que lo usan se mudan
        public void DefaultMonitorChanged()
        {
            foreach (var p in new List<Profile>(new HashSet<Profile>(active.Values))) if (string.IsNullOrEmpty(p.Root.Monitor)) Apply(p);
        }

        // Se ha conectado, quitado o renumerado un monitor
        public void DisplaysChanged()
        {
            var all = Display.List();
            foreach (var id in new List<string>(active.Keys))
            {
                if (all.Exists(m => m.Id == id)) continue;
                var p = active[id]; var now = Display.Resolve(id, all);
                if (now.Count != 1 || active.ContainsKey(now[0].Id)) continue;   // sigue desconectado
                active.Remove(id); active[now[0].Id] = p;
                if (saved.ContainsKey(id)) { saved[now[0].Id] = saved[id]; saved.Remove(id); WriteState(); }
            }
            CleanUnused(); forceTicks = 2; PushAll(); Notify();
        }

        bool bypass;
        // Ensena la pantalla sin perfil mientras se mantiene pulsado un boton; lo activo no cambia
        public void Compare(bool without)
        {
            if (bypass == without) return;
            bypass = without;
            if (!without) { forceTicks++; PushAll(); return; }
            foreach (var m in Display.List())
            {
                if (!active.ContainsKey(m.Id)) continue;
                Display.Set(m.Gdi, Display.Ramp(new Profile()));
                int own; if (saved.TryGetValue(m.Id, out own) && own >= 0) Vibrance.Set(m.Gdi, own);
            }
        }

        void PushAll()
        {
            if (bypass) return;
            bool force = forceTicks > 0, color = true; if (force) forceTicks--;
            if (active.Count == 0 || !(Cfg.KeepApplied || force)) return;
            foreach (var m in Display.List())
            {
                Profile p;
                if (active.TryGetValue(m.Id, out p) && (force || !Display.Same(Display.Get(m.Gdi), Display.Ramp(p)))) Push(m, p, ref color);
            }
        }

        void Notify() { if (Changed != null) Changed(); }

        // ---------- HDR ----------
        // Estado conjunto del monitor predeterminado: null = ninguno es compatible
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
            HdrDone();
        }

        bool SetHdr(MonitorInfo m, bool on)
        {
            bool ok = Hdr.Set(m.Id, on);
            Func<string> what = () => !ok ? L.T("No se ha podido cambiar el HDR") : on ? L.T("HDR activado") : L.T("HDR desactivado"); string where = m.Name;
            hdrMessage = what(); status = () => what() + " (" + where + ")";
            Log.Add(on ? (ok ? "HDR activado en {0}" : "Error al activar el HDR en {0}") : ok ? "HDR desactivado en {0}" : "Error al desactivar el HDR en {0}", where);
            return ok;
        }

        void HdrDone() { forceTicks = 2; if (SaveNeeded != null) SaveNeeded(); Notify(); }

        // ---------- juegos ----------
        Profile ProfileOf(Game g) { return string.IsNullOrEmpty(g.Profile) ? null : Cfg.Profiles.Find(p => p.Name == g.Profile); }

        // Tras editar un juego que esta abierto, se vuelve a tratar como recien abierto
        public void Restart(Game g) { running.Remove(g); }
        public bool Playing { get { return running.Count > 0; } }

        static HashSet<string> Processes()
        {
            var names = new HashSet<string>();
            foreach (var p in Process.GetProcesses()) { names.Add(p.ProcessName.ToLowerInvariant()); p.Dispose(); }
            return names;
        }

        public void Tick()
        {
            running.RemoveWhere(g => !Cfg.Games.Contains(g));
            if (Cfg.Games.Count > 0 || Cfg.HdrPending.Count > 0)
            {
                var names = Processes();
                foreach (var g in Cfg.Games.ToArray())
                {
                    bool now = g.Key.Length > 0 && names.Contains(g.Key);
                    if (now == running.Contains(g)) continue;
                    if (now) { running.Add(g); Entered(g); } else { running.Remove(g); Left(g); }
                }
                if (Cfg.HdrPending.Count > 0 && !AnyHdrGame()) { hdrMessage = null; RestoreHdr(); Tell(null, Cfg.Monitor); }
            }
            PushAll();
        }

        bool AnyHdrGame() { foreach (var g in running) if (g.HdrOff) return true; return false; }

        void Entered(Game g)
        {
            var p = ProfileOf(g); string spec = p == null ? Cfg.Monitor : Spec(p); hdrMessage = null;
            Log.Add("Juego en ejecución: {0}. Perfil: {1}. Desactivar HDR: {2}", g.Key, p == null ? "-" : p.Name, L.YesNo(g.HdrOff));
            if (g.HdrOff)   // antes que el color, porque cambiar el HDR borra la curva
            {
                bool any = false;
                foreach (var m in Display.Resolve(spec, Display.List()))
                    if (Hdr.Get(m.Id) == true)
                    {
                        any = true;
                        if (SetHdr(m, false) && g.HdrRestore && !Cfg.HdrPending.Contains(m.Id)) Cfg.HdrPending.Add(m.Id);
                    }
                if (any) HdrDone();
            }
            Tell(p == null ? null : Apply(p) ? p.Name : L.T("No se ha podido aplicar {0}", p.Name), spec);
        }

        void Left(Game g)
        {
            Log.Add("Juego cerrado: {0}", g.Key);
            var p = ProfileOf(g); string title = null, spec = p == null ? Cfg.Monitor : Spec(p); hdrMessage = null;
            if (p != null)
            {
                Clear(Display.Resolve(spec, Display.List())); title = L.T("Color restablecido");
                foreach (var other in running)
                {
                    var q = ProfileOf(other); if (q == null) continue;
                    if (Apply(q)) title = q.Name; break;      // sigue abierto otro juego con perfil
                }
            }
            if (!AnyHdrGame()) RestoreHdr();
            Tell(title, spec);
        }

        void RestoreHdr()
        {
            foreach (var id in Cfg.HdrPending.ToArray())
            {
                var m = Display.List().Find(x => x.Id == id);
                if (m == null) continue;      // desconectado: se hara cuando vuelva
                Cfg.HdrPending.Remove(id); SetHdr(m, true); HdrDone();
            }
        }

        // Un solo aviso aunque cambien a la vez el color y el HDR
        void Tell(string color, string spec)
        {
            if (Announce == null || (color == null && hdrMessage == null)) return;
            Announce(color ?? hdrMessage, color != null && hdrMessage != null ? hdrMessage : "NoBlackZone", hdrMessage != null, spec);
        }
    }

    // Imagenes de prueba. Para anadir una: el archivo en assets/escenas y una linea aqui. File = null es la dibujada.
    public class SceneImage
    {
        public string File, Title;
        public override string ToString() { return L.T(Title); }
        public string Tip
        {
            get
            {
                return L.T(File == null
                    ? "Ajuste el perfil hasta distinguir las tres siluetas, manteniendo negro el cuadro 0. Es una referencia: la iluminación varía según el mapa."
                    : "Ajuste el perfil hasta distinguir las paredes y el suelo sin que los negros se aclaren en exceso. Es una referencia: la iluminación varía según el mapa.");
            }
        }
        public static readonly SceneImage[] All =
        {
            new SceneImage { File = "tarkov-tunel.png", Title = "Escape from Tarkov - Túnel" },
            new SceneImage { Title = "Pasillo (ilustración)" },
        };
        public Bitmap Open()
        {
            if (File == null) return SceneView.Drawn();
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(File)) using (var b = new Bitmap(s)) return new Bitmap(b);
        }
    }

    // Muestra la imagen elegida. Dibuja ademas una escena propia para ajustar un perfil fuera de la partida
    public class SceneView : Control
    {
        const int W = 960, H = 540, StripY = 430;
        Bitmap shown;
        public SceneImage Source { set { if (shown != null) shown.Dispose(); shown = value.Open(); Invalidate(); } }
        protected override void Dispose(bool d) { if (d && shown != null) shown.Dispose(); base.Dispose(d); }
        public SceneView() { DoubleBuffered = true; ResizeRedraw = true; }

        static void Quad(Graphics g, int level, params int[] xy)
        {
            var p = new Point[xy.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new Point(xy[2 * i], xy[2 * i + 1]);
            using (var b = new SolidBrush(Gray(level))) g.FillPolygon(b, p);
        }
        static Color Gray(int v) { return Color.FromArgb(v, v, v); }

        // Persona de pie, con los pies en (x, y) y la altura h
        static void Person(Graphics g, int x, int y, int h, int level)
        {
            using (var b = new SolidBrush(Gray(level)))
            {
                float u = h / 100f;
                g.FillEllipse(b, x - 7 * u, y - 100 * u, 14 * u, 17 * u);                       // cabeza con casco
                g.FillRectangle(b, x - 3 * u, y - 86 * u, 6 * u, 6 * u);
                g.FillPolygon(b, new[] { new PointF(x - 15 * u, y - 80 * u), new PointF(x + 15 * u, y - 80 * u), new PointF(x + 11 * u, y - 44 * u), new PointF(x - 11 * u, y - 44 * u) });
                g.FillPolygon(b, new[] { new PointF(x - 15 * u, y - 79 * u), new PointF(x - 20 * u, y - 52 * u), new PointF(x - 14 * u, y - 48 * u), new PointF(x - 8 * u, y - 70 * u) });
                g.FillPolygon(b, new[] { new PointF(x + 15 * u, y - 79 * u), new PointF(x + 19 * u, y - 55 * u), new PointF(x + 12 * u, y - 50 * u), new PointF(x + 8 * u, y - 70 * u) });
                g.FillPolygon(b, new[] { new PointF(x - 11 * u, y - 45 * u), new PointF(x - 1 * u, y - 45 * u), new PointF(x - 3 * u, y), new PointF(x - 12 * u, y) });
                g.FillPolygon(b, new[] { new PointF(x + 1 * u, y - 45 * u), new PointF(x + 11 * u, y - 45 * u), new PointF(x + 12 * u, y), new PointF(x + 3 * u, y) });
                g.FillPolygon(b, new[] { new PointF(x - 22 * u, y - 60 * u), new PointF(x + 26 * u, y - 68 * u), new PointF(x + 26 * u, y - 65 * u), new PointF(x - 20 * u, y - 55 * u) });   // arma
            }
        }

        public static Bitmap Drawn()
        {
            var b = new Bitmap(W, H, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.Black);
                // pasillo en perspectiva hacia una sala algo mas clara
                Quad(g, 9, 0, 0, W, 0, 590, 150, 370, 150); Quad(g, 20, 0, StripY, W, StripY, 590, 290, 370, 290);
                Quad(g, 15, 0, 0, 370, 150, 370, 290, 0, StripY); Quad(g, 12, W, 0, 590, 150, 590, 290, W, StripY);
                Quad(g, 34, 370, 150, 590, 150, 590, 290, 370, 290); Quad(g, 58, 440, 178, 520, 178, 520, 290, 440, 290);
                using (var lamp = new LinearGradientBrush(new Rectangle(440, 289, 80, 142), Color.FromArgb(60, 190, 180, 150), Color.FromArgb(0, 190, 180, 150), 90f))
                    g.FillPolygon(lamp, new[] { new Point(440, 290), new Point(520, 290), new Point(640, StripY), new Point(320, StripY) });
                // puertas, tuberias y cajas
                Quad(g, 6, 90, 75, 205, 115, 205, 352, 90, 396); Quad(g, 5, 720, 125, 840, 86, 840, 384, 720, 339);
                Quad(g, 10, 280, 138, 325, 152, 325, 307, 280, 324);
                for (int i = 0; i < 3; i++) using (var pen = new Pen(Gray(22 - i * 4), 5 - i)) g.DrawLine(pen, W, 22 + i * 16, 590, 158 + i * 6);
                Quad(g, 25, 610, 320, 690, 320, 690, 385, 610, 385); Quad(g, 31, 610, 320, 632, 306, 706, 306, 690, 320); Quad(g, 17, 690, 320, 706, 306, 706, 368, 690, 385);
                // tres siluetas: facil, dificil y muy dificil
                Person(g, 478, 300, 108, 26); Person(g, 152, 372, 240, 11); Person(g, 782, 362, 226, 9);

                // escala de negros y colores apagados
                using (var f = new Font("Segoe UI", 13f, GraphicsUnit.Pixel))
                using (var ink = new SolidBrush(Gray(120)))
                {
                    int[] steps = { 0, 4, 8, 12, 18, 26, 36, 50, 70, 100 };
                    for (int i = 0; i < steps.Length; i++)
                    {
                        using (var s = new SolidBrush(Gray(steps[i]))) g.FillRectangle(s, i * 60, StripY + 10, 60, 72);
                        g.DrawString(steps[i].ToString(), f, ink, i * 60 + 4, StripY + 88);
                    }
                    Color[] tones = { Color.FromArgb(190, 40, 35), Color.FromArgb(200, 120, 40), Color.FromArgb(70, 120, 50), Color.FromArgb(45, 85, 160), Color.FromArgb(185, 135, 105) };
                    for (int i = 0; i < tones.Length; i++)
                        for (int k = 0; k < 2; k++)
                            using (var s = new SolidBrush(k == 0 ? tones[i] : Color.FromArgb(tones[i].R / 5, tones[i].G / 5, tones[i].B / 5)))
                                g.FillRectangle(s, 620 + i * 68, StripY + 10 + k * 36, 68, 36);
                }
            }
            Grain(b); return b;
        }

        // Grano leve en la escena, como en un juego, para que no se vean escalones entre grises
        static void Grain(Bitmap b)
        {
            var d = b.LockBits(new Rectangle(0, 0, W, StripY), System.Drawing.Imaging.ImageLockMode.ReadWrite, b.PixelFormat);
            var px = new byte[d.Stride * StripY]; Marshal.Copy(d.Scan0, px, 0, px.Length); var rnd = new Random(7);
            for (int i = 0; i < px.Length; i += 4)
            {
                int n = rnd.Next(-2, 3);
                for (int k = 0; k < 3; k++) px[i + k] = (byte)Math.Max(0, Math.Min(255, px[i + k] + n));
            }
            Marshal.Copy(px, 0, d.Scan0, px.Length); b.UnlockBits(d);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Black); if (shown == null) return;
            float k = Math.Min(Width / (float)shown.Width, Height / (float)shown.Height), w = shown.Width * k, h = shown.Height * k;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic; e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.DrawImage(shown, (Width - w) / 2, (Height - h) / 2, w, h);
        }
    }

    // Imagen de prueba dentro de la pestana Perfiles
    public class ScenePanel : Panel
    {
        readonly Action<bool> compare; readonly SceneView view; readonly Combo pick; readonly Button hold, move; readonly Label tip; bool holding; string tipText = "";
        public ScenePanel(Config cfg, Action saved, Action<bool> compare, Action moveWindow)
        {
            this.compare = compare; BackColor = Theme.Panel;
            view = MainForm.Add(this, new SceneView(), 0, 0, 560, 315);
            pick = MainForm.Add(this, new Combo(), 0, 324, 270, 28); pick.AccessibleName = L.T("Imagen");
            hold = MainForm.Btn(this, L.T("Mantener pulsado: ver sin perfil"), 280, 322, 280, false);
            tip = MainForm.Lbl(this, "", 0, 362, 560, true); tip.Height = 58;
            move = MainForm.Btn(this, L.T("Mover la ventana a ese monitor"), 0, 424, 280, true); move.Visible = false; move.Click += delegate { moveWindow(); };
            foreach (var s in SceneImage.All) pick.Items.Add(s);
            pick.SelectedIndexChanged += delegate
            {
                var s = (SceneImage)pick.SelectedItem; view.Source = s; tipText = s.Tip; if (!move.Visible) tip.Text = tipText;
                if (cfg.Scene != (s.File ?? "")) { cfg.Scene = s.File ?? ""; saved(); }
            };
            pick.SelectedIndex = Math.Max(0, Array.FindIndex(SceneImage.All, s => (s.File ?? "") == cfg.Scene));
            hold.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) Hold(true); }; hold.MouseUp += delegate { Hold(false); };
            hold.MouseCaptureChanged += delegate { if (!hold.Capture) Hold(false); };
            hold.KeyDown += (s, e) => { if (e.KeyCode == Keys.Space) Hold(true); }; hold.KeyUp += delegate { Hold(false); }; hold.LostFocus += delegate { Hold(false); };
        }

        // "elsewhere": monitor donde se ve el perfil, si no es el de esta ventana
        public void Warn(string elsewhere)
        {
            string t = elsewhere == null ? tipText : L.T("El perfil se aplica en otro monitor ({0}). Los cambios no son visibles en esta ventana.", elsewhere);
            if (tip.Text == t) return;
            tip.Text = t; tip.ForeColor = elsewhere == null ? Theme.Dim : Theme.Warn; move.Visible = elsewhere != null; Arrange();
        }

        public void Hold(bool on)
        {
            if (holding == on) return;
            holding = on; hold.Text = L.T(on ? "Sin perfil" : "Mantener pulsado: ver sin perfil"); compare(on);
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); if (move != null) Arrange(); }
        void Arrange()
        {
            int gap = hold.Height / 4, w = Width; bool wide = w >= hold.Width * 2;
            int below = gap + hold.Height + (wide ? 0 : gap + hold.Height) + gap + tip.Height + move.Height;
            int h = Math.Max(0, Math.Min(Height - below, w * 9 / 16)), y = h + gap;
            view.SetBounds(0, 0, w, h);
            pick.SetBounds(0, y + (hold.Height - pick.Height) / 2, wide ? Math.Min(w - hold.Width - gap, hold.Width * 3 / 2) : w, pick.Height);
            if (!wide) y += hold.Height + gap;
            hold.Location = new Point(wide ? w - hold.Width : 0, y); y += hold.Height + gap;
            tip.SetBounds(0, y, w, tip.Height); move.Location = new Point(0, y + tip.Height);
        }
    }

    // Lista de versiones que se pliegan y despliegan
    public class ChangesView : Panel
    {
        class Entry { public Release R; public Button Head; public Panel Body; public bool Open; }
        readonly List<Entry> entries = new List<Entry>();
        public ChangesView() { AutoScroll = true; BackColor = Theme.Panel; HandleCreated += delegate { Theme.DarkScroll(this); }; }

        int lastWidth;
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e); if (entries.Count == 0 || Width == lastWidth) return;
            foreach (var n in entries) if (n.Body != null) { n.Body.Dispose(); n.Body = null; }   // se vuelven a partir las lineas
            Arrange();
        }

        public void Fill(List<Release> list, bool openAll)
        {
            SuspendLayout();
            foreach (var r in list)
            {
                var e = new Entry { R = r, Head = new Button(), Open = openAll || entries.Count == 0 }; entries.Add(e);
                var b = e.Head; b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.FlatAppearance.MouseOverBackColor = Theme.Line; b.FlatAppearance.MouseDownBackColor = Theme.Back;
                b.BackColor = Theme.Field; b.Font = Theme.Head; b.TextAlign = ContentAlignment.MiddleLeft; b.UseMnemonic = false;
                b.Click += delegate { e.Open = !e.Open; Arrange(); if (e.Open) ScrollControlIntoView(e.Body); ScrollControlIntoView(e.Head); };
                Controls.Add(b);
            }
            ResumeLayout(); Arrange();
        }

        void Arrange()
        {
            SuspendLayout(); lastWidth = Width;
            int em = Font.Height, w = Width - SystemInformation.VerticalScrollBarWidth - 4, y = AutoScrollPosition.Y;
            foreach (var e in entries)
            {
                bool mine = e.R.Number == Updates.Current;
                e.Head.Text = (e.Open ? "▾  " : "▸  ") + Updates.Name(e.R.Number) + (mine ? "   (" + L.T("versión instalada") + ")" : "");
                e.Head.ForeColor = e.Open ? Theme.Accent : Theme.Text;
                e.Head.AccessibleName = L.T("Versión {0}", Updates.Name(e.R.Number)) + ", " + (e.Open ? L.T("desplegada") : L.T("plegada"));
                e.Head.SetBounds(0, y, w, em * 2); y += em * 2 + em / 4;
                if (e.Open && e.Body == null) { e.Body = MakeBody(e.R, w, em); Controls.Add(e.Body); }
                if (e.Body != null) { e.Body.Visible = e.Open; e.Body.Location = new Point(0, e.Open ? y : AutoScrollPosition.Y); }
                if (e.Open) y += e.Body.Height + em / 2;
            }
            ResumeLayout();
        }

        Panel MakeBody(Release r, int w, int em)
        {
            var p = new Panel { BackColor = Theme.Panel }; int y = em / 3;
            Action<string, int, Font, Color> put = (t, x, f, c) =>
            {
                var l = new Label { Text = t, Font = f ?? Font, ForeColor = c, UseMnemonic = false };
                int lw = t == "•" ? em : w - x - em / 2;   // el punto, estrecho: si no, tapa el texto de al lado
                int h = l.GetPreferredSize(new Size(lw, 0)).Height; l.SetBounds(x, y, lw, h); p.Controls.Add(l);
                if (t != "•") y += h + em / 4;
            };
            foreach (var s in r.Sections)
            {
                put(s.Key, em / 2, Theme.Head, Theme.Dim);
                foreach (var t in s.Value) { put("•", em / 2, null, Theme.Accent); put(t, em / 2 + em, null, Theme.Text); }
                y += em / 4;
            }
            p.Size = new Size(w, y); return p;
        }
    }

    // Lo nuevo, la primera vez que se abre la app tras actualizar
    // Actualizacion obligatoria: actualizar o salir. Solo si falla se puede continuar con la version instalada.
    public class UpdateForm : Form
    {
        readonly Label text; readonly Button go, leave; bool failed;
        public UpdateForm(string version, Action start)
        {
            AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
            Text = "NoBlackZone"; Font = new Font("Segoe UI", 9.5f); BackColor = Theme.Panel; ForeColor = Theme.Text;
            ClientSize = new Size(460, 172); FormBorderStyle = FormBorderStyle.FixedDialog; ControlBox = ShowInTaskbar = ShowIcon = false; StartPosition = FormStartPosition.CenterParent;
            var t = MainForm.Lbl(this, L.T("Actualización obligatoria"), 20, 18, 420, false); t.Font = new Font(Theme.Head.FontFamily, 13f); t.Height = 26;
            text = MainForm.Lbl(this, L.T("La versión {0} está disponible. Es necesario instalarla para utilizar la aplicación. La configuración y los perfiles se conservan.", version), 20, 54, 424, true); text.Height = 58;
            leave = MainForm.Btn(this, L.T("Salir"), 20, 124, 190, false); leave.Click += delegate { DialogResult = failed ? DialogResult.Ignore : DialogResult.Abort; };
            go = MainForm.Btn(this, L.T("Actualizar"), 250, 124, 190, true); go.Click += delegate { start(); }; AcceptButton = go; ActiveControl = go;
            go.EnabledChanged += delegate { go.BackColor = go.Enabled ? Theme.Accent : Theme.Field; };
        }
        public void Working(string t) { go.Enabled = leave.Enabled = false; go.Text = t; }
        public void Failed(string why)
        {
            failed = true; text.Text = L.T("No se ha podido actualizar: {0}", why);
            go.Text = L.T("Reintentar"); leave.Text = L.T("Continuar sin actualizar"); go.Enabled = leave.Enabled = true;
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Theme.DarkTitle(this); }
    }

    // Pasos del tutorial. Cada version con funciones nuevas anade los suyos con su numero: quien actualiza ve solo esos.
    public static class Tour
    {
        public class Step
        {
            public readonly Version Since; public readonly int Page; public readonly string Target, Title, Text;
            public Step(string since, int page, string target, string title, string text) { Since = Updates.Parse(since); Page = page; Target = target; Title = title; Text = text; }
        }

        public static readonly Step[] Steps =
        {
            new Step("1.5", 0, "", "Introducción a NoBlackZone", "Este tutorial presenta las funciones principales de la aplicación. Puede omitirlo ahora y repetirlo en cualquier momento desde Configuración."),
            new Step("1.5", 0, "list", "Perfiles", "Cada perfil contiene una configuración de color. Haga doble clic para aplicarlo o clic derecho para ver todas sus opciones."),
            new Step("1.5", 0, "keys", "Combinación de teclas y monitor", "La combinación de teclas aplica el perfil en cualquier momento, también durante el juego. Cada perfil puede asignarse a un monitor."),
            new Step("1.5", 0, "bars", "Ajustes de color", "Modifique la imagen con los controles deslizantes. Sombras aclara únicamente las zonas oscuras. La saturación requiere una gráfica NVIDIA."),
            new Step("1.5", 0, "curve", "Curva de color", "Arrastre los puntos de la curva para modificar los mismos ajustes. Un doble clic en un punto restablece su valor neutro."),
            new Step("1.6", 0, "warmth", "Temperatura de color", "Los valores negativos proporcionan una imagen más fría y los positivos, más cálida. El valor 0 no modifica la temperatura."),
            new Step("1.5", 0, "save", "Guardar los cambios", "Los cambios no se guardan automáticamente. Puede guardarlos en el perfil, crear uno nuevo o descartarlos."),
            new Step("1.5", 0, "image", "Imagen de prueba", "Muestra una escena oscura del juego para ajustar el perfil sin necesidad de iniciarlo."),
            new Step("1.5", 1, "games", "Juegos", "Seleccione el perfil que se aplicará al iniciar cada juego y si el HDR debe desactivarse durante su ejecución."),
            new Step("1.6", 2, "shortcuts", "Atajos generales", "Asigne combinaciones para aplicar el perfil siguiente o restablecer el color desde cualquier programa. Inicialmente no hay ninguna asignada."),
            new Step("1.6", 2, "quick", "Ajuste rápido", "Estos atajos modifican las sombras y la gamma del perfil aplicado sin abrir la ventana. Los cambios quedan pendientes de guardar."),
            new Step("1.5", 3, "monitor", "Monitor predeterminado y HDR", "Seleccione el monitor en el que se aplican los perfiles sin monitor asignado. El HDR también se puede activar o desactivar aquí."),
            new Step("1.5", 3, "updates", "Actualizaciones y tutorial", "La aplicación busca actualizaciones al iniciarse. Desde aquí puede buscarlas manualmente y repetir este tutorial."),
            new Step("1.5", 0, "", "Tutorial completado", "Al cerrar la ventana, la aplicación permanece en el área de notificación de la barra de tareas y las combinaciones de teclas siguen disponibles.")
        };

        public static List<Step> Pending(string seen) { var v = Updates.Parse(seen); return new List<Step>(Steps).FindAll(s => v == null || s.Since > v); }
    }

    // Tutorial sobre la ventana: oscurece todo salvo lo que se explica
    public class TourForm : Form
    {
        // Capa sin foco: el oscurecido y el marco
        class Layer : Form
        {
            public Layer(Color c, double opacity) { FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; AutoScaleMode = AutoScaleMode.None; BackColor = c; Opacity = opacity; }
            protected override bool ShowWithoutActivation { get { return true; } }
            protected override CreateParams CreateParams { get { var p = base.CreateParams; p.ExStyle |= 0x08000080; return p; } }   // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
            public void Cut(Rectangle hole, Rectangle keep)
            {
                var r = new Region(keep); r.Exclude(hole); var old = Region; Region = r; if (old != null) old.Dispose();
            }
        }

        readonly Form main; readonly List<Tour.Step> steps; readonly Func<Tour.Step, Control[]> target; readonly float unit;
        readonly Layer shade = new Layer(Color.Black, 0.65), frame = new Layer(Theme.Accent, 1);
        readonly Label count, title, text; readonly Button skip, prev, next; int at;
        int U(int v) { return (int)Math.Round(v * unit); }

        public TourForm(Form main, List<Tour.Step> steps, Func<Tour.Step, Control[]> target, float unit)
        {
            this.main = main; this.steps = steps; this.target = target; this.unit = unit;
            AutoScaleMode = AutoScaleMode.None; FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; KeyPreview = true;
            Text = L.T("Tutorial"); Font = new Font("Segoe UI", 9.5f); BackColor = Theme.Panel; ForeColor = Theme.Text; DoubleBuffered = true;
            count = MainForm.Lbl(this, "", 20, 14, 340, true);
            title = MainForm.Lbl(this, "", 20, 36, 350, false); title.Font = new Font(Theme.Head.FontFamily, 13f); title.Height = 26;
            text = MainForm.Lbl(this, "", 20, 68, 346, false);
            skip = MainForm.Btn(this, L.T("Omitir"), 20, 0, 90, false); skip.DialogResult = DialogResult.Cancel; CancelButton = skip;
            prev = MainForm.Btn(this, L.T("Anterior"), 158, 0, 98, false); prev.Click += delegate { Go(at - 1); };
            next = MainForm.Btn(this, L.T("Siguiente"), 264, 0, 98, true); next.Click += delegate { Go(at + 1); }; AcceptButton = next;
            foreach (Control c in Controls) c.Scale(new SizeF(unit, unit));
            // el mismo alto en todos los pasos: los botones no se mueven
            int high = 0; foreach (var s in steps) high = Math.Max(high, TextRenderer.MeasureText(L.T(s.Text), text.Font, new Size(text.Width - U(6), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height);
            text.Height = high + U(4); skip.Top = prev.Top = next.Top = text.Bottom + U(16); ClientSize = new Size(U(382), next.Bottom + U(20));
            EventHandler moved = delegate { Place(); }; main.LocationChanged += moved; main.SizeChanged += moved;
            Disposed += delegate { main.LocationChanged -= moved; main.SizeChanged -= moved; shade.Dispose(); frame.Dispose(); };
            Go(0); shade.Show(main); frame.Show(main); ActiveControl = next;
        }

        void Go(int n)
        {
            if (n < 0) return;
            if (n >= steps.Count) { DialogResult = DialogResult.OK; return; }
            at = n; var s = steps[n]; bool last = n == steps.Count - 1;
            count.Text = L.T("Paso {0} de {1}", n + 1, steps.Count); title.Text = L.T(s.Title); text.Text = L.T(s.Text);
            AccessibleName = title.Text; AccessibleDescription = text.Text;
            if (last) next.Focus();
            prev.Visible = n > 0; skip.Visible = !last; next.Text = last ? L.T("Finalizar") : L.T("Siguiente");
            Place(); Refresh();
        }

        void Place()
        {
            if (main.WindowState == FormWindowState.Minimized) return;
            var all = main.RectangleToScreen(main.ClientRectangle); var hole = Rectangle.Empty;
            foreach (var c in target(steps[at])) { var r = c.RectangleToScreen(c.ClientRectangle); hole = hole.IsEmpty ? r : Rectangle.Union(hole, r); }
            if (!hole.IsEmpty) { hole.Inflate(U(8), U(8)); hole.Intersect(all); }
            shade.Bounds = all; frame.Bounds = all;
            var local = hole; local.Offset(-all.X, -all.Y); var edge = local; edge.Inflate(U(2), U(2));
            shade.Cut(edge, new Rectangle(Point.Empty, all.Size)); frame.Cut(local, hole.IsEmpty ? Rectangle.Empty : edge);
            Location = Spot(hole, all, Screen.FromControl(main).WorkingArea);
        }

        // Al lado de lo resaltado: primero dentro de la ventana y, si no cabe, dentro de la pantalla
        Point Spot(Rectangle hole, Rectangle all, Rectangle area)
        {
            var centre = new Point(all.X + (all.Width - Width) / 2, all.Y + (all.Height - Height) / 2);
            if (hole.IsEmpty) return centre;
            int g = U(14);
            foreach (var room in new[] { Rectangle.Intersect(all, area), area })
            {
                int x = Math.Max(room.Left, Math.Min(hole.X, room.Right - Width - g)), y = Math.Max(room.Top, Math.Min(hole.Y, room.Bottom - Height - g));
                foreach (var p in new[] { new Point(hole.Right + g, y), new Point(hole.Left - g - Width, y), new Point(x, hole.Bottom + g), new Point(x, hole.Top - g - Height) })
                    if (room.Contains(new Rectangle(p, Size))) return p;
            }
            return centre;
        }

        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            if (k == Keys.Right && at < steps.Count - 1) { Go(at + 1); return true; }
            if (k == Keys.Left) { Go(at - 1); return true; }
            return base.ProcessCmdKey(ref m, k);
        }
        protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); using (var p = new Pen(Theme.Dim)) e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1); }
    }

    public class NewsForm : Form
    {
        public NewsForm(List<Release> news)
        {
            AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
            Text = L.T("Novedades"); Font = new Font("Segoe UI", 9.5f); BackColor = Theme.Panel; ForeColor = Theme.Text;
            ClientSize = new Size(560, 430); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = ShowInTaskbar = ShowIcon = false; StartPosition = FormStartPosition.CenterParent;
            var t = MainForm.Lbl(this, L.T("NoBlackZone se ha actualizado a la versión {0}", Updates.CurrentName), 20, 18, 520, false); t.Font = new Font(Theme.Head.FontFamily, 13f); t.Height = 26;
            var view = MainForm.Add(this, new ChangesView(), 20, 56, 524, 310);
            var all = MainForm.Btn(this, L.T("Ver todas las versiones"), 20, 382, 220, false); all.DialogResult = DialogResult.Yes;
            var ok = MainForm.Btn(this, L.T("Aceptar"), 400, 382, 140, true); ok.DialogResult = DialogResult.OK; AcceptButton = CancelButton = ok; ActiveControl = ok;
            PerformAutoScale(); view.Fill(news, true);
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Theme.DarkTitle(this); }
    }

    // Lista de perfiles de un archivo, para marcar cuales se anaden
    public class ImportDialog : Form
    {
        readonly List<Profile> found; readonly List<Check> boxes = new List<Check>();
        public ImportDialog(List<Profile> profiles)
        {
            found = profiles;
            AutoScaleDimensions = new SizeF(96, 96); AutoScaleMode = AutoScaleMode.Dpi;
            Text = L.T("Importar perfiles"); Font = new Font("Segoe UI", 9.5f); BackColor = Theme.Panel; ForeColor = Theme.Text;
            ClientSize = new Size(400, 340); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = ShowInTaskbar = ShowIcon = false; StartPosition = FormStartPosition.CenterParent;
            MainForm.Lbl(this, L.T("Seleccione los perfiles que desea añadir. Los existentes no se modifican."), 16, 14, 372, true);
            var box = MainForm.Add(this, new Panel(), 16, 42, 368, 236); box.BackColor = Theme.Field; box.AutoScroll = true;
            box.HandleCreated += delegate { Theme.DarkScroll(box); };
            foreach (var p in found)
            {
                var k = MainForm.Add(box, new Check(), 10, 8 + boxes.Count * 28, 330, 26); k.Checked = true; boxes.Add(k);
                k.Text = p.Name + (p.Key == 0 ? "" : "   (" + HotkeyBox.Describe(p.Mods, p.Key) + ")"); k.UseMnemonic = false;
            }
            var ok = MainForm.Btn(this, L.T("Importar"), 144, 294, 116, true); ok.DialogResult = DialogResult.OK; AcceptButton = ok;
            var no = MainForm.Btn(this, L.T("Cancelar"), 268, 294, 116, false); no.DialogResult = DialogResult.Cancel; CancelButton = no;
        }
        public List<Profile> Chosen() { var r = new List<Profile>(); for (int i = 0; i < boxes.Count; i++) if (boxes[i].Checked) r.Add(found[i]); return r; }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Theme.DarkTitle(this); }
    }

    public class MainForm : Form
    {
        // Opcion de una lista de monitores
        class MonitorItem
        {
            public string Spec, Name, Text;
            public override string ToString() { return Text; }
        }
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern int GetWindowTextLength(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsWindowEnabled(IntPtr h);
        delegate bool EnumProc(IntPtr h, IntPtr l);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc f, IntPtr l);

        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        static readonly string[] Sliders = { "Sombras", "Brillo", "Contraste", "Gamma", "Saturación", "Temperatura" };
        static readonly int[] Lo = { 0, -100, -100, 50, 0, -100 }, Hi = { 100, 100, 99, 400, 100, 100 }, Mid = { 0, 0, 0, 100, 50, 0 };
        const int GammaRow = 3, VibranceRow = 4, WarmthRow = 5, RowStep = 33;
        const int KeysPage = 2, SettingsPage = 3, VersionsPage = 4;

        readonly Config cfg; readonly Engine engine;
        readonly HotkeyWindow hot = new HotkeyWindow(); readonly Notice notice = new Notice();
        readonly NotifyIcon tray = new NotifyIcon();
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer(), saveTimer = new System.Windows.Forms.Timer();
        bool loading, reallyExit, allowShow, keysPending, shown;

        Panel[] pages; TabButton[] tabs; int page; Label status;
        ListBox list; TextBox name; HotkeyBox key; CurveView curve; Label hotWarn; Combo profileMonitor; CheckBox live;
        Slider[] bars; NumericUpDown[] nums; Button saveBtn, saveNewBtn, discardBtn;
        readonly Dictionary<Profile, Profile> drafts = new Dictionary<Profile, Profile>();   // perfil -> cambios sin guardar
        ScenePanel scene; Button sceneBtn;
        Profile picked; bool quiet; int menuRow = -1;   // ultimo seleccionado; seleccionar sin aplicar; fila con el menu abierto
        ListBox games; Panel gameEdit; Label gameEmpty; TextBox gameName, gameProcess; Combo gameProfile; CheckBox gameHdr, gameHdrBack;
        Combo monitor, language, noticePlace; CheckBox keep, startup, showNotice; Label hdrText, updateText; Button hdrBtn, updateBtn, checkBtn, tourBtn;
        DateTime nextCheck = DateTime.MinValue; bool checking, starting, mustUpdate; int tries; UpdateForm forced;

        public MainForm(Config c, bool show)
        {
            cfg = c; allowShow = show; L.Language = cfg.Language;
            if (cfg.Monitor == "")
            {
                var prim = Display.List().Find(m => m.Primary);
                if (prim != null) { cfg.Monitor = prim.Id; cfg.MonitorName = prim.Name; }
            }
            // version recien instalada: el aviso guardado es de la anterior
            if (cfg.SeenVersion != Updates.Current.ToString()) cfg.NewVersion = cfg.LastCheck = "";
            engine = new Engine(c);
            Build();
            engine.Changed = RefreshStatus; engine.SaveNeeded = SaveSoon; engine.Announce = Say;
            hot.Pressed = i =>
            {
                if (i >= 0 && i < cfg.Profiles.Count) ApplyAndSay(cfg.Profiles[i]);
                else if (i >= cfg.Profiles.Count && i < cfg.Profiles.Count + Shortcut.All.Length) Run(Shortcut.All[i - cfg.Profiles.Count]);
            };
            FillAll(0, 0); RegisterKeys();
            timer.Interval = 2000; timer.Tick += delegate { Tick(); if (scene != null && page == 0) WarnScene(); }; timer.Start();
            saveTimer.Interval = 400; saveTimer.Tick += delegate { saveTimer.Stop(); SaveNow(); };
            SystemEvents.DisplaySettingsChanged += OnDisplays;
        }

        void Tick()
        {
            engine.Tick();
            FlushQuick();
            if (keysPending && !EditingKeys) RegisterKeys();
            if (Visible && page == SettingsPage) RefreshHdr();
            if (starting && checking) Welcome();   // si GitHub no contesta a tiempo
            string today = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            if ((starting || cfg.LastCheck != today) && !engine.Playing && DateTime.Now >= nextCheck) CheckNow(false);
            if (mustUpdate && !engine.Playing && !updating && forced == null && IsWindowEnabled(Handle)) ForceUpdate();   // sin juegos ni otros dialogos abiertos
        }

        // Al abrir la aplicacion: la consulta de este momento obliga a actualizar; las diarias solo muestran el boton
        public void Begin() { starting = true; welcomeAt = DateTime.Now.AddSeconds(6); Tick(); }
        DateTime welcomeAt; bool Asking { get { return starting && checking && DateTime.Now < welcomeAt; } }   // el tutorial espera un momento a la respuesta

        // ---------- version nueva ----------
        void CheckNow(bool asked)
        {
            if (checking) return;
            checking = true; nextCheck = DateTime.Now.AddHours(1);   // si falla, no insiste hasta dentro de una hora
            if (asked) updateText.Text = L.T("Buscando…");
            Updates.Check(v => { try { BeginInvoke((Action)delegate { Checked(v, asked); }); } catch (InvalidOperationException) { } });
        }

        public void Checked(Version v, bool asked)
        {
            checking = false;
            if (v != null)
            {
                cfg.LastCheck = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                cfg.NewVersion = Updates.IsNew(v.ToString()) ? v.ToString() : ""; SaveSoon();
            }
            ShowUpdate(); BuildTray();
            if (starting)
            {
                if (v != null) { starting = false; mustUpdate = HasUpdate; if (mustUpdate) BeginInvoke((Action)Tick); }
                else if (++tries < 5) nextCheck = DateTime.Now.AddMinutes(1);   // al encender el equipo la red puede tardar
                else starting = false;
                if (!mustUpdate) BeginInvoke((Action)Welcome);
            }
            if (asked && cfg.NewVersion == "") updateText.Text = v == null ? L.T("No se ha podido comprobar. Inténtelo más tarde.") : L.T("La aplicación está actualizada.");
        }

        bool HasUpdate { get { return Updates.IsNew(cfg.NewVersion); } }
        string NewName { get { return HasUpdate ? Updates.Name(Updates.Parse(cfg.NewVersion)) : ""; } }

        void ShowUpdate()
        {
            updateBtn.Visible = HasUpdate || updating; status.Width = updateBtn.Visible ? updateBtn.Left - status.Left - 10 : updateBtn.Right - status.Left;
            if (!updating) updateBtn.Text = L.T("Actualizar a la versión {0}", NewName);
            updateText.Text = HasUpdate ? L.T("Nueva versión disponible: {0}", NewName) : "";
        }

        void OpenLog()
        {
            FlushQuick();
            try { if (!File.Exists(Log.FilePath)) Log.Add("Registro creado"); Process.Start("notepad.exe", "\"" + Log.FilePath + "\""); }
            catch (Exception ex) { MessageBox.Show(this, L.T("No se ha podido abrir el registro: {0}", ex.Message), Text); }
        }

        static void OpenDownload() { try { Process.Start(Updates.Page); } catch (Exception) { } }

        // ---------- actualizar ----------
        bool updating;
        static string UpdateFolder { get { return Path.Combine(Path.GetTempPath(), "NoBlackZone-actualizacion"); } }
        static string Old { get { return Application.ExecutablePath + ".anterior"; } }

        // Restos de la actualizacion anterior
        public static void CleanUpdate()
        {
            try { if (Directory.Exists(UpdateFolder)) Directory.Delete(UpdateFolder, true); } catch (Exception) { }
            try { File.Delete(Old); } catch (Exception) { }
        }

        void ForceUpdate()
        {
            using (forced = new UpdateForm(NewName, StartUpdate))
            {
                Open();
                var r = forced.ShowDialog(this); forced = null;
                if (IsDisposed || reallyExit) return;
                if (r == DialogResult.Abort) Quit(); else { mustUpdate = false; Welcome(); }   // solo se puede continuar si la actualizacion ha fallado
            }
        }

        IWin32Window Front { get { return forced != null ? (IWin32Window)forced : this; } }
        void SayUpdate(string t) { if (!updating) return; updateBtn.Text = t; if (forced != null) forced.Working(t); }

        void StartUpdate()
        {
            if (updating || !HasUpdate) return;
            if (!Visible) Open();
            if (engine.Playing) { MessageBox.Show(Front, L.T("Hay un juego en ejecución. Ciérrelo antes de actualizar."), Text); return; }
            if (drafts.Count > 0 && MessageBox.Show(Front, L.T("Hay perfiles con cambios sin guardar. ¿Desea actualizar sin guardarlos?"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            updating = true; Log.Add("Actualización a la versión {0} iniciada", NewName); updateBtn.Enabled = false; SayUpdate(L.T("Descargando… {0} %", 0));
            bool installed = File.Exists(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "unins000.exe"));
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { if (installed) UpdateInstalled(); else UpdatePortable(); }
                catch (Exception ex) { OnUi(() => UpdateFailed(ex.Message)); }
            });
        }

        void OnUi(Action what) { try { BeginInvoke(what); } catch (InvalidOperationException) { } }
        void Progress(int pct) { OnUi(() => SayUpdate(L.T("Descargando… {0} %", pct))); }

        // El instalador cierra esta copia, instala la nueva y la abre. Si falla antes de cerrarla, se avisa aqui.
        void UpdateInstalled()
        {
            CleanUpdate(); Directory.CreateDirectory(UpdateFolder);
            string setup = Path.Combine(UpdateFolder, "NoBlackZone-Instalador.exe"); Updates.Fetch("NoBlackZone-Instalador.exe", setup, Progress);
            OnUi(() => SayUpdate(L.T("Instalando…")));
            using (var p = Process.Start(new ProcessStartInfo(setup, "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CURRENTUSER /ABRIR=1") { UseShellExecute = false }))
            {
                p.WaitForExit(); int code = p.ExitCode;
                OnUi(() => UpdateFailed(L.T("El instalador ha devuelto el código {0}.", code)));   // si todo va bien, aqui ya no se llega
            }
        }

        // La version portable se cambia por la nueva en la misma carpeta. Windows deja renombrar un programa abierto, pero no sustituirlo.
        void UpdatePortable()
        {
            string exe = Application.ExecutablePath, fresh = exe + ".nuevo";
            try
            {
                Updates.Fetch("NoBlackZone.exe", fresh, Progress);
                File.Delete(Old); File.Move(exe, Old);
                try { File.Move(fresh, exe); Process.Start(new ProcessStartInfo(exe, "--espera " + Process.GetCurrentProcess().Id) { UseShellExecute = false }).Dispose(); }
                catch (Exception) { File.Delete(exe); File.Move(Old, exe); throw; }
            }
            finally { try { File.Delete(fresh); } catch (Exception) { } }
            OnUi(Quit);
        }

        void UpdateFailed(string why)
        {
            Log.Add("No se ha podido actualizar: {0}", why);
            updating = false; updateBtn.Enabled = true; ShowUpdate();
            if (forced != null) { forced.Failed(why); return; }
            if (MessageBox.Show(Front, L.T("No se ha podido actualizar: {0}\n\n¿Desea abrir la página de descarga?", why), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) OpenDownload();
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Theme.DarkTitle(this); }

        protected override void SetVisibleCore(bool v)
        {
            if (!allowShow) { if (!IsHandleCreated) CreateHandle(); v = false; }
            if (v && !shown) { shown = true; if (cfg.Maximized) WindowState = FormWindowState.Maximized; }
            base.SetVisibleCore(v);
        }

        public void Open() { allowShow = true; Show(); if (WindowState == FormWindowState.Minimized) WindowState = cfg.Maximized ? FormWindowState.Maximized : FormWindowState.Normal; Activate(); }

        // Si arranca junto al reloj, espera a que se abra la ventana
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible && built) BeginInvoke((Action)AutoScene);
            if (Visible && cfg != null) BeginInvoke((Action)Welcome);
        }

        // Primero las novedades y despues el tutorial. Si se va al registro de versiones, el tutorial queda para la proxima vez.
        void Welcome()
        {
            if (IsDisposed || !Visible || forced != null || mustUpdate || Asking || !IsWindowEnabled(Handle)) return;
            if (!ShowNews()) ShowTour(false);
        }

        void ShowTour(bool all)
        {
            var steps = Tour.Pending(all ? "" : cfg.SeenTour); if (steps.Count == 0) return;
            cfg.SeenTour = Updates.Current.ToString(); SaveSoon();
            int back = page;
            using (var f = new TourForm(this, steps, s => { ShowTab(s.Page); Update(); return TourTarget(s.Target); }, unit)) f.ShowDialog(this);
            if (!IsDisposed) ShowTab(back);
        }

        // Controles que se resaltan en cada paso
        Control[] TourTarget(string what)
        {
            switch (what)
            {
                case "list": return new Control[] { list };
                case "keys": return new Control[] { nameLabel, name, key, profileMonitor };
                case "bars": return new Control[] { barLabels[0], nums[0], barLabels[WarmthRow], nums[WarmthRow] };
                case "warmth": return new Control[] { barLabels[WarmthRow], nums[WarmthRow] };
                case "shortcuts": return new Control[] { keyBoxes[0], keyBoxes[keyBoxes.Length - 1] };
                case "quick": return new Control[] { keyBoxes[1], keyBoxes[4] };
                case "curve": return new Control[] { curve };
                case "save": return new Control[] { live, saveBtn, saveNewBtn };
                case "image": return new Control[] { sceneBtn };
                case "games": return gameEdit.Visible ? new Control[] { gameProfileLabel, gameProfile, gameHdr, gameHdrBack } : new Control[] { gameEmpty };
                case "monitor": return new Control[] { monitor, hdrText, hdrBtn };
                case "updates": return new Control[] { checkBtn, tourBtn };
                default: return new Control[0];
            }
        }

        // Devuelve si se ha pedido ver el registro de versiones
        bool ShowNews()
        {
            if (cfg.SeenVersion == Updates.Current.ToString()) return false;
            var news = Release.Since(cfg.SeenVersion, Release.All(L.Language));
            cfg.SeenVersion = Updates.Current.ToString(); SaveSoon();
            if (news.Count == 0) return false;   // version anterior a la que ya se vio
            using (var f = new NewsForm(news)) if (f.ShowDialog(this) != DialogResult.Yes) return false;
            ShowTab(VersionsPage); return true;
        }

        void OnDisplays(object s, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)delegate { FillMonitors(); engine.DisplaysChanged(); });
        }

        // ---------- construccion de la ventana ----------
        internal static T Add<T>(Control parent, T c, int x, int y, int w, int h) where T : Control
        { c.SetBounds(x, y, w, h); parent.Controls.Add(c); return c; }
        internal static Label Lbl(Control p, string t, int x, int y, int w, bool dim)
        { var l = Add(p, new Label(), x - 3, y, w, 20); l.Text = t; l.ForeColor = dim ? Theme.Dim : Theme.Text; l.UseMnemonic = false; return l; }
        static void Title(Control p, string t, int x, int y, int w) { Lbl(p, t, x, y, w, false).Font = Theme.Head; }
        internal static Button Btn(Control p, string t, int x, int y, int w, bool main)
        {
            var b = Add(p, new Button(), x, y, w, 32); b.Text = t; b.Font = Theme.Head; b.FlatStyle = FlatStyle.Flat;
            b.BackColor = main ? Theme.Accent : Theme.Field; b.ForeColor = main ? Theme.Back : Theme.Text;
            b.FlatAppearance.BorderSize = 0;
            b.Paint += (s, e) =>   // Windows pinta el texto apagado casi negro
            {
                if (b.Enabled) return;
                e.Graphics.Clear(b.BackColor);
                TextRenderer.DrawText(e.Graphics, b.Text, b.Font, b.ClientRectangle, Color.FromArgb(112, 112, 112), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            };
            b.FlatAppearance.MouseOverBackColor = main ? Color.FromArgb(176, 255, 146) : Theme.Line; b.FlatAppearance.MouseDownBackColor = main ? Theme.Dim : Theme.Back; return b;
        }
        static void Field(Control c) { c.BackColor = Theme.Field; c.ForeColor = Theme.Text; }
        static TextBox Txt(Control p, int x, int y, int w)
        { var t = Add(p, new TextBox(), x, y, w, 26); Field(t); t.BorderStyle = BorderStyle.FixedSingle; return t; }
        static Combo Cmb(Control p, int x, int y, int w) { return Add(p, new Combo(), x, y, w, 28); }
        static Check Chk(Control p, string t, int x, int y, int w) { var c = Add(p, new Check(), x, y, w, 26); c.Text = t; return c; }
        static ListBox Lst(Control p, int h)
        {
            var l = Add(p, new ListBox(), 16, 16, 220, h); Field(l); l.BorderStyle = BorderStyle.None;
            l.DrawMode = DrawMode.OwnerDrawFixed; l.IntegralHeight = false; l.HandleCreated += delegate { Theme.DarkScroll(l); };
            return l;
        }

        const int MinW = 760, MinH = 672, MaxW = 900, SceneW = 560, SceneMin = 320;   // medidas al 100 %
        float unit = 1; bool built; int grown, shift; bool autoScene, noAuto; FormWindowState lastState;
        Header head; Panel[] bodies; Label[] barLabels; Label nameLabel, gameProfileLabel;
        readonly List<KeyValuePair<Control, AnchorStyles>> stretch = new List<KeyValuePair<Control, AnchorStyles>>();
        int U(int v) { return (int)Math.Round(v * unit); }
        T Stretch<T>(T c, AnchorStyles how) where T : Control { stretch.Add(new KeyValuePair<Control, AnchorStyles>(c, how)); return c; }

        // Reparte el espacio. Sin imagen, el contenido se centra y no pasa de MaxW; con imagen, ocupa lo que sobra.
        void Arrange()
        {
            if (!built || WindowState == FormWindowState.Minimized || ClientSize.Width == 0) return;
            int w = scene != null ? ClientSize.Width : Math.Min(ClientSize.Width, U(MaxW)), h = ClientSize.Height, x = (ClientSize.Width - w) / 2;
            int pw = w - U(32), ph = h - U(172);
            head.SetBounds(x, 0, w, head.Height);
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].SetBounds(x + U(16), U(116), pw, ph);
                bodies[i].SetBounds(0, 0, i == 0 && scene != null ? U(728) : Math.Min(pw, U(MaxW - 32)), ph);
            }
            status.Location = new Point(x + U(18), h - U(38)); updateBtn.Location = new Point(x + w - U(16) - updateBtn.Width, h - U(44)); ShowUpdate();

            // en ventanas altas, las barras, la curva y los botones se quedan juntos arriba; la lista crece si hacen falta mas filas
            bool img = scene != null; int rows = cfg.Profiles.Count * list.ItemHeight + U(160);
            int bh = Math.Min(ph, Math.Max(U(img ? 650 : 640), rows)), top = Math.Min(bh, U(img ? 650 : 640));
            bodies[0].Height = bh;
            int gap = Math.Max(0, Math.Min(U(img ? 30 : 20), (top - U(500)) / 7));
            for (int i = 0; i < Sliders.Length; i++)
            {
                int y = U(138) + i * (U(RowStep) + gap);
                barLabels[i].Top = y + U(7); bars[i].Top = y; nums[i].Top = y + U(4);
            }
            int side = Math.Max(U(140), Math.Min(Math.Min(top - U(360) - 6 * gap, bodies[0].Width - U(588)), U(180)));
            curve.SetBounds(U(260), bh - U(16) - side, side, side);
            if (scene != null) scene.SetBounds(U(728), U(16), pw - U(744), ph - U(32));
            Invalidate(true);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e); Arrange();
            if (!built || WindowState == lastState) return;
            lastState = WindowState;
            if (Visible && lastState != FormWindowState.Minimized && cfg.Maximized != (lastState == FormWindowState.Maximized)) { cfg.Maximized = !cfg.Maximized; SaveSoon(); }
            if (IsHandleCreated) BeginInvoke((Action)delegate { AutoScene(); FitScene(); });
        }

        protected override void OnResizeEnd(EventArgs e)
        {
            base.OnResizeEnd(e); WarnScene(); if (WindowState != FormWindowState.Normal) return;
            int w = Math.Max(MinW, (int)((ClientSize.Width - grown) / unit)), h = (int)(ClientSize.Height / unit);
            if (w != cfg.WindowWidth || h != cfg.WindowHeight) { cfg.WindowWidth = w; cfg.WindowHeight = h; SaveSoon(); }
        }

        void Build()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;   // se escala aqui abajo, para poder rehacer los controles sin tocar el tamano de la ventana
            Text = "NoBlackZone"; Font = new Font("Segoe UI", 9.5f); BackColor = Theme.Back; ForeColor = Theme.Text;
            bool first = head == null; built = false;
            if (first)
            {
                using (var g = Graphics.FromHwnd(IntPtr.Zero)) unit = g.DpiX / 96f;
                var area = Screen.PrimaryScreen.WorkingArea; DoubleBuffered = true;
                ClientSize = new Size(U(Math.Max(MinW, cfg.WindowWidth)), U(Math.Max(MinH, cfg.WindowHeight)));
                Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
                MinimumSize = SizeFromClientSize(new Size(U(MinW), U(MinH)));
                StartPosition = FormStartPosition.CenterScreen; Icon = Logo.ToIcon(32);
            }

            head = Add(this, new Header(), 0, 0, 760, 112);
            string[] names = { "Perfiles", "Juegos", "Atajos", "Configuración", "Versiones" }; int[] x = { 116, 208, 292, 390, 514 }, w = { 88, 80, 94, 120, 100 };
            pages = new Panel[5]; bodies = new Panel[5]; tabs = new TabButton[5]; stretch.Clear();
            for (int i = 0; i < pages.Length; i++)
            {
                int k = i;
                tabs[i] = Add(head, new TabButton(), x[i], 64, w[i], 38); tabs[i].Text = L.T(names[i]); tabs[i].Click += delegate { ShowTab(k); };
                pages[i] = Add(this, new Panel(), 16, 116, 728, 500); pages[i].BackColor = Theme.Panel;
                bodies[i] = Add(pages[i], new Panel(), 0, 0, 728, 500); bodies[i].BackColor = Theme.Panel;
            }
            status = Lbl(this, "", 18, 634, 724, false); status.AutoEllipsis = true;
            updateBtn = Btn(this, "", 524, 628, 220, true); updateBtn.Visible = false; updateBtn.EnabledChanged += delegate { updateBtn.BackColor = updateBtn.Enabled ? Theme.Accent : Theme.Field; }; updateBtn.Enabled = !updating; updateBtn.Click += delegate { StartUpdate(); };
            BuildProfiles(bodies[0]); BuildGames(bodies[1]); BuildKeys(bodies[KeysPage]); BuildSettings(bodies[SettingsPage]);
            Lbl(bodies[VersionsPage], L.T("Seleccione una versión para consultar sus cambios."), 20, 16, 600, true);
            var changes = Stretch(Add(bodies[VersionsPage], new ChangesView(), 20, 44, 692, 440), AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
            ShowTab(page);
            var all = new List<Control>(pages) { head, status, updateBtn };
            foreach (var x1 in all) x1.Scale(new SizeF(unit, unit));
            ResumeLayout(false);
            foreach (var s in stretch) s.Key.Anchor = s.Value;   // despues de escalar, para que cuenten las distancias finales
            list.ItemHeight = games.ItemHeight = list.Font.Height * 2 + 10;
            built = true; Arrange();
            changes.Fill(Release.All(L.Language), false);
        }

        void BuildProfiles(Control p)
        {
            list = Stretch(Lst(p, 344), AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom);
            list.DrawItem += DrawProfile; list.SelectedIndexChanged += delegate { LoadProfile(); var p1 = Cur; if (p1 == null || p1 == picked) return; picked = p1; if (scene != null && !quiet) { ShowNow(); WarnScene(); } };
            list.DoubleClick += delegate { ShowNow(); };
            list.MouseUp += (s, e) => { int i = RowAt(e.Location); if (e.Button == MouseButtons.Right && i >= 0) ProfileMenu(i); };   // sin seleccionarlo
            list.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Apps || e.KeyCode == Keys.F10 && e.Shift) ProfileMenu(list.SelectedIndex);
                else if (e.KeyCode == Keys.F2) Rename(Cur);
                else if (e.KeyCode == Keys.Delete) DeleteProfile(Cur);
                else if (e.KeyCode == Keys.Enter) ShowNow();
                else return;
                e.Handled = e.SuppressKeyPress = true;
            };
            Stretch(Btn(p, L.T("Nuevo"), 16, 372, 106, false), AnchorStyles.Left | AnchorStyles.Bottom).Click += delegate { AddProfile(new Profile { Name = L.T("Nuevo perfil") }); };
            Stretch(Btn(p, L.T("Duplicar"), 130, 372, 106, false), AnchorStyles.Left | AnchorStyles.Bottom).Click += delegate { DuplicateProfile(Cur); };
            Stretch(Btn(p, L.T("Importar"), 16, 412, 106, false), AnchorStyles.Left | AnchorStyles.Bottom).Click += delegate { ImportProfiles(); };
            var export = Stretch(Btn(p, L.T("Exportar"), 130, 412, 106, false), AnchorStyles.Left | AnchorStyles.Bottom); export.Click += delegate { ExportMenu(export); };
            Stretch(Btn(p, L.T("Eliminar"), 16, 452, 220, false), AnchorStyles.Left | AnchorStyles.Bottom).Click += delegate { DeleteProfile(Cur); };

            nameLabel = Lbl(p, L.T("Nombre"), 260, 16, 200, true);
            name = Txt(p, 260, 38, 212); name.MaxLength = 30;
            name.TextChanged += delegate { if (!loading) Rename(name.Text); };
            name.Leave += delegate { if (Cur != null) name.Text = Cur.Name; };
            Lbl(p, L.T("Combinación de teclas"), 492, 16, 220, true);
            key = Stretch(Add(p, new HotkeyBox(), 492, 38, 220, 26), AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top); Field(key); key.BorderStyle = BorderStyle.FixedSingle;
            key.Enter += delegate { hot.Clear(); }; key.Leave += delegate { RegisterKeys(); };
            key.HotkeyChanged += delegate { SetKey(); };
            Lbl(p, L.T("Monitor"), 260, 74, 200, true);
            profileMonitor = Cmb(p, 260, 96, 212); profileMonitor.DropDownWidth = 300; profileMonitor.SelectedIndexChanged += delegate { PickProfileMonitor(); };
            hotWarn = Lbl(p, "", 492, 76, 222, false); hotWarn.Height = 52; hotWarn.ForeColor = Theme.Warn;

            barLabels = new Label[Sliders.Length]; bars = new Slider[Sliders.Length]; nums = new NumericUpDown[Sliders.Length];
            for (int i = 0; i < Sliders.Length; i++)
            {
                int k = i, y = 138 + i * RowStep;
                barLabels[i] = Lbl(p, L.T(Sliders[i]), 260, y + 7, 84, false);
                var b = bars[i] = Stretch(Add(p, new Slider(), 340, y, 286, 32), AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top);
                b.Minimum = Lo[i]; b.Maximum = Hi[i]; b.Neutral = Mid[i]; b.AccessibleName = L.T(Sliders[i]); b.LargeChange = i == GammaRow ? 10 : 5;
                var n = nums[i] = Stretch(Add(p, new Num(), 636, y + 4, 76, 26), AnchorStyles.Right | AnchorStyles.Top); Field(n); n.AccessibleName = L.T(Sliders[i]);
                if (i == GammaRow) { n.DecimalPlaces = 2; n.Increment = 0.05m; n.Minimum = 0.5m; n.Maximum = 4m; }
                else { n.Minimum = Lo[i]; n.Maximum = Hi[i]; }
                b.ValueChanged += delegate { if (!loading) { loading = true; nums[k].Value = k == GammaRow ? b.Value / 100m : b.Value; loading = false; Edited(); } };
                n.ValueChanged += delegate { if (!loading) { loading = true; bars[k].Value = (int)(k == GammaRow ? n.Value * 100 : n.Value); loading = false; Edited(); } };
            }
            bars[VibranceRow].Enabled = nums[VibranceRow].Enabled = Vibrance.Available;
            curve = Add(p, new CurveView(), 260, 344, 140, 140); curve.BackColor = Theme.Back;
            curve.AccessibleName = L.T("Curva de color. Sus puntos se pueden arrastrar para ajustar sombras, gamma, brillo y contraste.");
            // de oscuro a claro: cada ajuste, en la zona de la curva donde mas se nota
            int[] gripRow = { 0, GammaRow, 1, 2 }, gripAt = { 30, 90, 153, 216 }; curve.Grips = new CurveView.Grip[4];
            for (int i = 0; i < 4; i++) { int k = gripRow[i]; curve.Grips[i] = new CurveView.Grip { Row = k, At = gripAt[i], Min = Lo[k], Max = Hi[k], Neutral = Mid[k] }; }
            curve.Caption = k => L.T(Sliders[k]) + " " + nums[k].Text;
            curve.Moved += (k, v) => { bars[k].Value = v; };
            curve.Hot += k => { for (int i = 0; i < Sliders.Length; i++) barLabels[i].ForeColor = i == k ? Theme.Accent : Theme.Text; };
            live = Stretch(Chk(p, L.T("Aplicar los cambios en tiempo real"), 422, 340, 296), AnchorStyles.Right | AnchorStyles.Bottom);
            live.CheckedChanged += delegate { if (!loading) { cfg.LivePreview = live.Checked; SaveSoon(); } };
            saveBtn = Stretch(Btn(p, L.T("Guardar cambios"), 422, 372, 128, true), AnchorStyles.Right | AnchorStyles.Bottom); saveBtn.Click += delegate { SaveDraft(Cur); };
            saveNewBtn = Stretch(Btn(p, L.T("Guardar como nuevo"), 556, 372, 156, false), AnchorStyles.Right | AnchorStyles.Bottom); saveNewBtn.Click += delegate { SaveDraftAsNew(); };
            discardBtn = Stretch(Btn(p, L.T("Descartar cambios"), 422, 412, 141, false), AnchorStyles.Right | AnchorStyles.Bottom); discardBtn.Click += delegate { DiscardDraft(Cur); };
            sceneBtn = Stretch(Btn(p, L.T("Imagen de prueba"), 571, 412, 141, false), AnchorStyles.Right | AnchorStyles.Bottom); sceneBtn.Click += delegate { bool open = scene == null; noAuto = !open; if (open) OpenScene(); else CloseScene(); };
            Stretch(Btn(p, L.T("Aplicar perfil"), 422, 452, 141, false), AnchorStyles.Right | AnchorStyles.Bottom).Click += delegate { ShowNow(); };
            Stretch(Btn(p, L.T("Restablecer color"), 571, 452, 141, false), AnchorStyles.Right | AnchorStyles.Bottom).Click += delegate { ResetColor("Color restablecido"); };
        }

        void BuildGames(Control p)
        {
            games = Stretch(Lst(p, 384), AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom); games.DrawItem += DrawGame; games.SelectedIndexChanged += delegate { LoadGame(); };
            var add = Stretch(Btn(p, L.T("Añadir juego"), 16, 412, 220, false), AnchorStyles.Left | AnchorStyles.Bottom); add.Click += delegate { PickProgram(add, AddGame); };
            Stretch(Btn(p, L.T("Eliminar"), 16, 452, 220, false), AnchorStyles.Left | AnchorStyles.Bottom).Click += delegate { DeleteGame(); };
            gameEmpty = Lbl(p, L.T("No hay juegos configurados. Inicie el juego y seleccione \"Añadir juego\"."), 260, 16, 452, true); gameEmpty.Height = 44;

            var g = gameEdit = Stretch(Add(p, new Panel(), 250, 0, 478, 500), AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top);
            Lbl(g, L.T("Nombre"), 10, 16, 300, true);
            gameName = Stretch(Txt(g, 10, 38, 452), AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top); gameName.MaxLength = 60;
            gameName.TextChanged += delegate { if (!loading && CurGame != null) { CurGame.Name = gameName.Text.Trim(); games.Invalidate(); SaveSoon(); } };
            Lbl(g, L.T("Nombre del proceso"), 10, 78, 300, true);
            gameProcess = Stretch(Txt(g, 10, 100, 324), AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top);
            gameProcess.TextChanged += delegate { if (!loading && CurGame != null) { CurGame.Process = gameProcess.Text.Trim(); games.Invalidate(); SaveSoon(); } };
            var change = Stretch(Btn(g, L.T("Cambiar…"), 346, 97, 116, false), AnchorStyles.Right | AnchorStyles.Top);
            change.Click += delegate { PickProgram(change, (title, process) => { gameProcess.Text = process; }); };
            gameProfileLabel = Lbl(g, L.T("Perfil durante la ejecución del juego"), 10, 144, 452, true);
            gameProfile = Stretch(Cmb(g, 10, 166, 452), AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top);
            gameProfile.SelectedIndexChanged += delegate
            { if (!loading && CurGame != null) { CurGame.Profile = gameProfile.SelectedIndex <= 0 ? "" : gameProfile.SelectedItem.ToString(); engine.Restart(CurGame); SaveSoon(); } };
            gameHdr = Chk(g, L.T("Desactivar el HDR al iniciar el juego"), 10, 214, 452);
            gameHdr.CheckedChanged += delegate
            { gameHdrBack.Enabled = gameHdr.Checked; if (!loading && CurGame != null) { CurGame.HdrOff = gameHdr.Checked; engine.Restart(CurGame); SaveSoon(); } };
            gameHdrBack = Chk(g, L.T("Restaurar el estado del HDR al cerrar el juego"), 32, 242, 430);
            gameHdrBack.CheckedChanged += delegate { if (!loading && CurGame != null) { CurGame.HdrRestore = gameHdrBack.Checked; SaveSoon(); } };
            Lbl(g, L.T("El HDR se modifica en el monitor del perfil seleccionado o, si no hay perfil, en el monitor predeterminado."), 10, 278, 452, true).Height = 44;
        }

        void BuildSettings(Control p)
        {
            Title(p, L.T("Monitor predeterminado"), 20, 18, 400);
            monitor = Cmb(p, 20, 44, 400); monitor.SelectedIndexChanged += delegate { PickMonitor(); };
            hdrText = Lbl(p, "", 450, 18, 260, false);
            hdrBtn = Btn(p, "", 450, 42, 250, false); hdrBtn.Click += delegate { engine.ToggleHdr(); };

            Title(p, L.T("Idioma"), 20, 98, 400);
            language = Cmb(p, 20, 124, 200); language.Items.AddRange(new object[] { "Español", "English" });
            language.SelectedIndexChanged += delegate
            { if (!loading) { cfg.Language = language.SelectedIndex == 1 ? "en" : "es"; SaveSoon(); BeginInvoke((Action)Rebuild); } };

            Title(p, L.T("General"), 20, 178, 400);
            keep = Chk(p, L.T("Restaurar el perfil si el juego o Windows lo modifican"), 20, 204, 690);
            keep.CheckedChanged += delegate { if (!loading) { cfg.KeepApplied = keep.Checked; SaveSoon(); } };
            startup = Chk(p, L.T("Iniciar con Windows, minimizado en la barra de tareas"), 20, 234, 690);
            startup.CheckedChanged += delegate { if (!loading) SetStartup(startup.Checked); };
            showNotice = Chk(p, L.T("Mostrar una notificación al cambiar el perfil o el HDR"), 20, 264, 470);
            noticePlace = Cmb(p, 500, 263, 200); noticePlace.AccessibleName = L.T("Posición de la notificación");
            foreach (var s in Notice.Places) noticePlace.Items.Add(L.T(s));
            showNotice.CheckedChanged += delegate { noticePlace.Enabled = showNotice.Checked; if (!loading) { cfg.ShowNotice = showNotice.Checked; SaveSoon(); Sample(); } };
            noticePlace.SelectedIndexChanged += delegate { if (!loading) { cfg.NoticePlace = noticePlace.SelectedIndex; SaveSoon(); Sample(); } };
            Lbl(p, L.T("Al cerrar la ventana, la aplicación permanece en el área de notificación de la barra de tareas. Para finalizarla, haga clic derecho en su icono y seleccione Salir."), 20, 302, 690, true).Height = 42;
            Title(p, L.T("Versión {0}", Updates.CurrentName), 20, 358, 400);
            checkBtn = Btn(p, L.T("Buscar actualizaciones"), 20, 386, 200, false); checkBtn.Click += delegate { CheckNow(true); };
            Btn(p, L.T("Abrir registro"), 436, 386, 200, false).Click += delegate { OpenLog(); };
            tourBtn = Btn(p, L.T("Ver tutorial"), 228, 386, 200, false); tourBtn.Click += delegate { ShowTour(true); };
            updateText = Lbl(p, "", 20, 428, 690, false);
        }

        // Cambio de idioma: se vuelve a construir la ventana; lo aplicado en pantalla no se toca
        void Rebuild()
        {
            L.Language = cfg.Language;
            CloseScene();
            int p = list.SelectedIndex, g = games.SelectedIndex;
            var old = new List<Control>(); foreach (Control c in Controls) old.Add(c);
            Build(); foreach (var c in old) c.Dispose();
            FillAll(p, g); RegisterKeys(); AutoScene();
        }

        public void ShowTab(int n)
        {
            page = n;
            for (int i = 0; i < pages.Length; i++) { pages[i].Visible = i == n; tabs[i].On = i == n; }
        }

        void FillAll(int profile, int game)
        {
            FillMonitors(); FillGameProfiles(); FillList(profile); FillGames(game);
            loading = true;
            keep.Checked = cfg.KeepApplied; live.Checked = cfg.LivePreview; language.SelectedIndex = cfg.Language == "en" ? 1 : 0;
            showNotice.Checked = noticePlace.Enabled = cfg.ShowNotice;
            noticePlace.SelectedIndex = Math.Max(0, Math.Min(Notice.Places.Length - 1, cfg.NoticePlace));
            using (var k = Registry.CurrentUser.OpenSubKey(RunKey)) startup.Checked = k != null && k.GetValue("NoBlackZone") != null;
            loading = false;
            BuildTray(); RefreshStatus(); ShowUpdate();
        }

        // ---------- perfiles ----------
        Profile Cur { get { return list.SelectedIndex >= 0 && list.SelectedIndex < cfg.Profiles.Count ? cfg.Profiles[list.SelectedIndex] : null; } }

        // Fila de dos lineas, comun a perfiles y juegos
        void DrawRow(DrawItemEventArgs e, string title, string sub, string tag)
        {
            bool sel = (e.State & DrawItemState.Selected) != 0; var r = e.Bounds; int half = r.Height / 2;
            using (var b = new SolidBrush(sel ? Theme.Line : Theme.Field)) e.Graphics.FillRectangle(b, r);
            if (sel) using (var b = new SolidBrush(Theme.Accent)) e.Graphics.FillRectangle(b, r.X, r.Y, 4, r.Height);
            var f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            int w = tag == null ? 0 : TextRenderer.MeasureText(tag, Font).Width + 4;
            TextRenderer.DrawText(e.Graphics, title, Font, new Rectangle(r.X + 12, r.Y + 4, r.Width - 16 - w, half), sel ? Theme.Accent : Theme.Text, f);
            if (tag != null) TextRenderer.DrawText(e.Graphics, tag, Font, new Rectangle(r.X, r.Y + 4, r.Width - 8, half), Theme.Accent, f | TextFormatFlags.Right);
            TextRenderer.DrawText(e.Graphics, sub, Font, new Rectangle(r.X + 12, r.Y + half, r.Width - 16, half), Theme.Dim, f);
        }

        void DrawProfile(object s, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= cfg.Profiles.Count) return;
            var p = cfg.Profiles[e.Index]; string sub = HotkeyBox.Describe(p.Mods, p.Key);
            if (p.Monitor == "*") sub += " · " + L.T("Todos los monitores"); else if (p.Monitor != "") sub += " · " + p.MonitorName;
            DrawRow(e, p.Name, sub, drafts.ContainsKey(p) ? L.T("Sin guardar") : engine.IsActive(p) ? L.T("Activo") : null);
            if (e.Index == menuRow) using (var pen = new Pen(Theme.Dim)) e.Graphics.DrawRectangle(pen, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
        }

        void FillList(int sel)
        {
            list.Items.Clear();
            foreach (var p in cfg.Profiles) list.Items.Add(p);
            list.SelectedIndex = Math.Max(0, Math.Min(sel, cfg.Profiles.Count - 1)); Arrange();
        }

        void LoadProfile()
        {
            var p = Cur; if (p == null) return;
            loading = true;
            name.Text = p.Name; key.SetHotkey(p.Mods, p.Key);
            var q = Draft(p);
            int[] v = { q.Shadows, q.Brightness, q.Contrast, (int)Math.Round(q.Gamma * 100), q.Vibrance, q.Warmth };
            for (int i = 0; i < Sliders.Length; i++) { bars[i].Value = v[i]; nums[i].Value = i == GammaRow ? v[i] / 100m : v[i]; }
            FillMonitorCombo(profileMonitor, p.Monitor, p.MonitorName, true);
            loading = false;
            ShowDraft();
        }

        // ---------- cambios sin guardar ----------
        // Las barras nunca tocan el perfil: crean un borrador que se guarda solo con los botones.
        Profile Draft(Profile p) { Profile d; return drafts.TryGetValue(p, out d) ? d : p; }

        void ShowDraft()
        {
            var p = Cur; if (p == null) return; bool dirty = drafts.ContainsKey(p);
            saveBtn.Enabled = saveNewBtn.Enabled = discardBtn.Enabled = dirty;
            saveBtn.BackColor = dirty ? Theme.Accent : Theme.Field;
            curve.P = Draft(p); curve.Invalidate(); list.Invalidate();
        }

        void Edited()
        {
            var p = Cur; if (p == null) return;
            var d = p.Clone(); d.Base = p;
            d.Shadows = bars[0].Value; d.Brightness = bars[1].Value; d.Contrast = bars[2].Value; d.Gamma = bars[GammaRow].Value / 100.0; d.Vibrance = bars[VibranceRow].Value; d.Warmth = bars[WarmthRow].Value;
            if (d.SameColor(p)) drafts.Remove(p); else drafts[p] = d;
            ShowDraft();
            if (cfg.LivePreview || scene != null) ShowNow();   // con la imagen abierta se ajusta mirando
        }

        // Pone en pantalla lo que marcan las barras, este guardado o no
        void ShowNow() { ShowNow(Cur); }
        void ShowNow(Profile p) { if (p != null && engine.Apply(Draft(p))) pendingLog = L.T("Perfil aplicado: {0}", p.Name); }
        void ResetColor(string why) { FlushQuick(); engine.Reset(); Log.Add(why); }

        // Al lado de esta ventana si cabe; si el perfil va a otro monitor, en ese
        // Maximizada sobra sitio: la imagen sale sola, sin tocar el color de la pantalla. Al restaurar se va.
        void AutoScene()
        {
            if (IsDisposed || !Visible) return;
            if (WindowState == FormWindowState.Maximized) { if (scene == null && !noAuto && ClientSize.Width >= U(MinW + 16 + SceneW)) { AddScene(); autoScene = scene != null; } }
            else if (WindowState == FormWindowState.Normal && autoScene) CloseScene();
        }

        public void OpenScene() { if (Cur == null) return; autoScene = false; ShowNow(); AddScene(); }

        void AddScene()
        {
            if (Cur == null || scene != null) return;
            scene = new ScenePanel(cfg, SaveSoon, engine.Compare, MoveToProfile); scene.Scale(new SizeF(unit, unit)); pages[0].Controls.Add(scene);
            sceneBtn.Text = L.T("Cerrar imagen"); FitScene(); Arrange();
        }

        public void CloseScene()
        {
            if (scene == null) return;
            autoScene = false; scene.Hold(false); var old = scene; scene = null; old.Dispose();
            sceneBtn.Text = L.T("Imagen de prueba"); FitScene(); Arrange();
        }

        // Ensancha la ventana para que quepa la imagen y la devuelve a su tamano al cerrarla
        void FitScene()
        {
            if (IsDisposed || WindowState == FormWindowState.Minimized) return;
            var area = Screen.FromControl(this).WorkingArea; bool open = scene != null;
            var min = SizeFromClientSize(new Size(U(open ? MinW + 16 + SceneMin : MinW), U(MinH)));
            if (WindowState == FormWindowState.Normal)
            {
                int want = SizeFromClientSize(new Size(U(MinW + 16 + SceneW), 0)).Width;
                if (open && grown == 0 && Width < want)
                {
                    int w = Math.Max(Width, Math.Min(want, area.Width)), x = Math.Max(area.Left, Math.Min(Left, area.Right - w));
                    grown = w - Width; shift = Left - x; SetBounds(x, Top, w, Height);
                }
                else if (!open && grown > 0) { MinimumSize = min; SetBounds(Left + shift, Top, Math.Max(min.Width, Width - grown), Height); grown = shift = 0; }
            }
            // maximizada no se toca: al restaurar cambiaria el tamano antes de apuntarlo
            if (WindowState == FormWindowState.Normal) MinimumSize = new Size(Math.Min(min.Width, area.Width), min.Height);
            WarnScene();
        }

        // Si el perfil se aplica en un monitor y la ventana esta en otro, la imagen no lo ensena
        void WarnScene()
        {
            if (scene == null || Cur == null) return;
            string spec = engine.Spec(Cur); var ms = Display.Resolve(spec, Display.List()); bool here = ms.Count == 0 || spec == "*";
            foreach (var m in ms) if (m.Gdi == Screen.FromControl(this).DeviceName) here = true;
            scene.Warn(here ? null : ms[0].Name);
        }

        void MoveToProfile()
        {
            if (Cur == null) return;
            var area = Screen.FromRectangle(NoticeArea(engine.Spec(Cur))).WorkingArea; bool max = WindowState == FormWindowState.Maximized;
            if (max) WindowState = FormWindowState.Normal;
            int w = Math.Min(Width, area.Width), h = Math.Min(Height, area.Height);
            SetBounds(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h); shift = 0;
            if (max) WindowState = FormWindowState.Maximized;
            WarnScene();
        }

        protected override void OnDeactivate(EventArgs e) { base.OnDeactivate(e); if (scene != null) scene.Hold(false); }
        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            var combo = ActiveControl as ComboBox;
            if (k == Keys.Escape && scene != null && page == 0 && (combo == null || !combo.DroppedDown)) { CloseScene(); return true; }
            return base.ProcessCmdKey(ref m, k);
        }

        void SaveDraft(Profile p)
        {
            if (p == null || !drafts.ContainsKey(p)) return;
            p.CopyColor(drafts[p]); drafts.Remove(p);
            if (engine.IsActive(p)) engine.Apply(p);
            ShowDraft(); SaveSoon();
        }

        void SaveDraftAsNew()
        {
            var p = Cur; if (p == null || !drafts.ContainsKey(p)) return;
            var n = drafts[p].Clone(); n.Base = null; n.Name = p.Name; n.Monitor = p.Monitor; n.MonitorName = p.MonitorName; n.Key = n.Mods = 0;
            var shown = engine.Shown(p); drafts.Remove(p);
            AddProfile(n);
            if (shown != null && shown != p) engine.Apply(n);   // se estaba viendo el borrador: sigue en pantalla con su nuevo nombre
        }

        void DiscardDraft(Profile p)
        {
            if (p == null) return;
            var shown = engine.Shown(p); drafts.Remove(p); LoadProfile();
            if (shown != null && shown != p) engine.Apply(p);
        }

        void PickProfileMonitor()
        {
            var p = Cur; var m = profileMonitor.SelectedItem as MonitorItem; if (loading || p == null || m == null) return;
            p.Monitor = m.Spec; p.MonitorName = m.Name;
            var shown = engine.Shown(p); if (shown != null) engine.Apply(shown);
            list.Invalidate(); SaveSoon();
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
            string before = p.Name; p.Name = Unique(n, p);
            foreach (var g in cfg.Games) if (g.Profile == before) g.Profile = p.Name;
            list.Invalidate(); ProfilesChanged();
        }

        public void AddProfile(Profile p)
        {
            p.Name = Unique(p.Name, p); cfg.Profiles.Add(p);
            FillList(cfg.Profiles.Count - 1); ProfilesChanged(); RegisterKeys(); name.Focus(); name.SelectAll();
        }

        void DuplicateProfile(Profile p)
        {
            if (p == null) return; var c = p.Clone(); c.Key = c.Mods = 0;
            if (p == Cur) { AddProfile(c); return; }
            var keep = Cur; c.Name = Unique(c.Name, c); cfg.Profiles.Add(c); FillList(cfg.Profiles.IndexOf(keep)); ProfilesChanged(); RegisterKeys();
        }

        // Para editar un perfil hay que mostrarlo en el panel; se hace sin aplicarlo en el monitor
        void Edit(Profile p, Control where) { quiet = true; try { list.SelectedIndex = cfg.Profiles.IndexOf(p); } finally { quiet = false; } where.Focus(); }
        void Rename(Profile p) { if (p != null) { Edit(p, name); name.SelectAll(); } }

        public void MoveProfile(int by) { MoveProfile(Cur, by); }
        void MoveProfile(Profile p, int by)
        {
            var keep = Cur; int i = cfg.Profiles.IndexOf(p), to = i + by; if (i < 0 || to < 0 || to >= cfg.Profiles.Count) return;
            cfg.Profiles.RemoveAt(i); cfg.Profiles.Insert(to, p);
            FillList(cfg.Profiles.IndexOf(keep)); ProfilesChanged(); RegisterKeys();   // las teclas van por posicion
        }

        // ---------- menu de un perfil ----------
        int RowAt(Point at)
        {
            int i = list.IndexFromPoint(at);
            return i >= 0 && i < cfg.Profiles.Count && list.GetItemRectangle(i).Contains(at) ? i : -1;
        }

        void ProfileMenu(int row)
        {
            if (row < 0) return;
            var m = MakeProfileMenu(row); menuRow = row; list.Invalidate();
            m.Closed += delegate { menuRow = -1; list.Invalidate(); BeginInvoke((Action)m.Dispose); };
            m.Show(list, new Point(list.Width, list.GetItemRectangle(row).Top));   // al lado, para no tapar los demas perfiles
        }

        public ContextMenuStrip MakeProfileMenu(int row)
        {
            var p = cfg.Profiles[row]; var m = DarkMenu();
            Func<string, string, Action, ToolStripMenuItem> add = (text, keys, act) =>
            { var it = new ToolStripMenuItem(text) { ShortcutKeyDisplayString = keys }; it.Click += delegate { act(); }; m.Items.Add(it); return it; };
            Action line = () => m.Items.Add(new ToolStripSeparator());

            add(L.T("Aplicar perfil"), L.T("Intro"), () => ShowNow(p));
            if (drafts.ContainsKey(p)) { add(L.T("Guardar cambios"), "", () => SaveDraft(p)); add(L.T("Descartar cambios"), "", () => DiscardDraft(p)); }
            line();
            add(L.T("Renombrar"), "F2", () => Rename(p));
            add(L.T("Cambiar combinación de teclas"), "", () => Edit(p, key));
            if (cfg.Games.Count > 0)
            {
                var use = add(L.T("Asignar a un juego"), "", () => { });
                foreach (var g in cfg.Games)
                {
                    var q = g; var it = new ToolStripMenuItem((g.Name.Length > 0 ? g.Name : g.Process).Replace("&", "&&")) { Checked = g.Profile == p.Name, ForeColor = Theme.Text };
                    it.Click += delegate { q.Profile = q.Profile == p.Name ? "" : p.Name; engine.Restart(q); LoadGame(); SaveSoon(); };
                    use.DropDownItems.Add(it);
                }
            }
            line();
            add(L.T("Duplicar"), "", () => DuplicateProfile(p));
            add(L.T("Exportar"), "", () => Export(new[] { p }, p.Name));
            add(L.T("Subir"), "", () => MoveProfile(p, -1)).Enabled = row > 0;
            add(L.T("Bajar"), "", () => MoveProfile(p, 1)).Enabled = row < cfg.Profiles.Count - 1;
            line();
            add(L.T("Eliminar"), L.T("Supr"), () => DeleteProfile(p)).Enabled = cfg.Profiles.Count > 1;
            return m;
        }

        // ---------- compartir perfiles ----------
        static string Filter(string patterns) { return L.T("Perfiles de NoBlackZone") + "|" + patterns; }

        void ExportMenu(Control under)
        {
            var p = Cur; if (p == null) return; var m = DarkMenu();
            m.Items.Add(L.T("Solo {0}", p.Name).Replace("&", "&&"), null, delegate { Export(new[] { p }, p.Name); });
            m.Items.Add(L.T("Todos los perfiles"), null, delegate { Export(cfg.Profiles.ToArray(), "NoBlackZone - " + L.T("perfiles")); });
            m.Closed += delegate { BeginInvoke((Action)m.Dispose); };
            m.Show(under, new Point(0, under.Height));
        }

        void Export(Profile[] which, string fileName)
        {
            foreach (char ch in Path.GetInvalidFileNameChars()) fileName = fileName.Replace(ch, '_');
            using (var d = new SaveFileDialog { Filter = Filter("*" + Share.Extension), FileName = fileName + Share.Extension, AddExtension = true })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Files.Write(d.FileName, Share.Text(which));
                    status.Text = which.Length == 1 ? L.T("Perfil {0} exportado", which[0].Name) : L.T("{0} perfiles exportados", which.Length);
                }
                catch (Exception ex) { MessageBox.Show(this, L.T("No se ha podido exportar: {0}", ex.Message), Text); }
            }
        }

        void ImportProfiles()
        {
            using (var d = new OpenFileDialog { Filter = Filter("*" + Share.Extension + ";*.json") })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (new FileInfo(d.FileName).Length > 1 << 20) throw new InvalidDataException(L.T("El archivo no contiene perfiles de NoBlackZone."));
                    var found = Share.Read(File.ReadAllText(d.FileName, Encoding.UTF8));
                    using (var pick = new ImportDialog(found)) if (pick.ShowDialog(this) == DialogResult.OK) AddImported(pick.Chosen());
                }
                catch (Exception ex) { MessageBox.Show(this, L.T("No se ha podido importar: {0}", ex.Message), Text); }
            }
        }

        // Nunca sustituye: si el nombre existe se numera, y si la tecla esta usada entra sin tecla
        public void AddImported(List<Profile> found)
        {
            if (found.Count == 0) return;
            foreach (var p in found)
            {
                p.Name = Unique(p.Name, p);
                if (UsedBy(p.Mods, p.Key, p, null) != null) p.Key = p.Mods = 0;
                cfg.Profiles.Add(p);
            }
            FillList(cfg.Profiles.Count - found.Count); ProfilesChanged(); RegisterKeys();
            status.Text = L.T("Perfiles importados: {0}", found.Count);
        }

        void DeleteProfile(Profile p)
        {
            if (p == null) return; var keep = Cur;
            if (cfg.Profiles.Count == 1) { MessageBox.Show(this, L.T("Debe existir al menos un perfil."), Text); return; }
            if (MessageBox.Show(this, L.T("¿Desea eliminar el perfil \"{0}\"?", p.Name), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int i = list.SelectedIndex; cfg.Profiles.Remove(p); drafts.Remove(p);
            if (engine.IsActive(p)) engine.Remove(p);
            foreach (var g in cfg.Games) if (g.Profile == p.Name) g.Profile = "";
            FillList(keep == p ? i : cfg.Profiles.IndexOf(keep)); ProfilesChanged(); RegisterKeys();
        }

        void ProfilesChanged() { FillGameProfiles(); BuildTray(); SaveSoon(); }

        void SetKey()
        {
            var p = Cur; if (p == null) return;
            string other = UsedBy(key.Mods, key.KeyCode2, p, null);
            if (other != null) { hotWarn.Text = L.T("La combinación ya está asignada a {0}.", other); key.SetHotkey(p.Mods, p.Key); return; }
            p.Mods = key.Mods; p.Key = key.KeyCode2;
            list.Invalidate(); BuildTray(); SaveSoon(); list.Focus();   // al salir del campo se registran las teclas
        }

        void RegisterKeys()
        {
            var all = new List<Shortcut>(); foreach (var p in cfg.Profiles) all.Add(new Shortcut { Title = p.Name, Mods = p.Mods, Key = p.Key });
            foreach (var s in Shortcut.All) all.Add(s.With(cfg));
            var bad = hot.Register(all); keysPending = bad.Count > 0;
            var one = new List<string>(); var two = new List<string>(); foreach (int i in bad) if (i < cfg.Profiles.Count) one.Add(all[i].Title); else two.Add(L.T(all[i].Title));
            hotWarn.Text = InUse(one); keysWarn.Text = InUse(two);
        }
        static string InUse(List<string> names) { return names.Count == 0 ? "" : L.T("Combinaciones en uso por otro programa: {0}", string.Join(", ", names.ToArray())); }

        // Quien usa ya una combinacion, o null
        string UsedBy(int mods, int code, Profile self, string id)
        {
            if (code == 0) return null;
            var p = cfg.Profiles.Find(x => x != self && x.Key == code && x.Mods == mods); if (p != null) return p.Name;
            foreach (var s in Shortcut.All) { var q = s.With(cfg); if (s.Id != id && q.Key == code && q.Mods == mods) return L.T(s.Title); }
            return null;
        }

        // ---------- atajos generales ----------
        HotkeyBox[] keyBoxes; Label keysWarn; string pendingLog;
        bool EditingKeys { get { return key.Focused || Array.Exists(keyBoxes, b => b.Focused); } }

        void BuildKeys(Control p)
        {
            Title(p, L.T("Atajos generales"), 20, 18, 400);
            Lbl(p, L.T("Funcionan también durante el juego. Para quitar una combinación, selecciónela y presione Supr."), 20, 44, 690, true);
            keyBoxes = new HotkeyBox[Shortcut.All.Length];
            for (int i = 0; i < keyBoxes.Length; i++)
            {
                var s = Shortcut.All[i]; int y = 80 + i * 38;
                Lbl(p, L.T(s.Title), 20, y + 3, 250, false);
                var b = keyBoxes[i] = Add(p, new HotkeyBox(), 280, y, 240, 26); Field(b); b.BorderStyle = BorderStyle.FixedSingle; b.AccessibleName = L.T(s.Title);
                var q = s.With(cfg); b.SetHotkey(q.Mods, q.Key);
                b.Enter += delegate { hot.Clear(); }; b.Leave += delegate { RegisterKeys(); };
                b.HotkeyChanged += delegate { SetShortcut(s, b); };
            }
            keysWarn = Lbl(p, "", 20, 312, 690, false); keysWarn.Height = 40; keysWarn.ForeColor = Theme.Warn;
            Title(p, L.T("Ajuste rápido"), 20, 360, 400);
            Lbl(p, L.T("Los atajos de sombras y gamma modifican el perfil aplicado. Los cambios no se guardan automáticamente: puede guardarlos o descartarlos en Perfiles."), 20, 386, 690, true).Height = 42;
        }

        void SetShortcut(Shortcut s, HotkeyBox b)
        {
            string other = UsedBy(b.Mods, b.KeyCode2, null, s.Id);
            if (other != null) { var q = s.With(cfg); b.SetHotkey(q.Mods, q.Key); keysWarn.Text = L.T("La combinación ya está asignada a {0}.", other); return; }
            cfg.Shortcuts[s.Id] = Shortcut.Pack(b.Mods, b.KeyCode2); SaveSoon(); tabs[KeysPage].Focus();   // al salir del campo se registran las teclas
        }

        public void Run(Shortcut s)
        {
            if (s.Row >= 0) Quick(s.Row, s.Step);
            else if (s.Id == "Next") { int i = cfg.Profiles.IndexOf(engine.Main()); ApplyAndSay(cfg.Profiles[(i + 1) % cfg.Profiles.Count]); }
            else { ResetColor("Color restablecido con el atajo general"); Say(L.T("Color restablecido"), "NoBlackZone", false, cfg.Monitor); }
        }

        // Cambia un ajuste del perfil aplicado. Queda como cambio sin guardar, igual que al mover su barra.
        void Quick(int row, int step)
        {
            var p = engine.Main();
            if (p == null) { Say(L.T("Ningún perfil aplicado"), L.T("Aplique un perfil para ajustarlo"), false, cfg.Monitor); return; }
            var d = Draft(p).Clone(); d.Base = p; int v = Math.Max(Lo[row], Math.Min(Hi[row], (row == GammaRow ? (int)Math.Round(d.Gamma * 100) : d.Shadows) + step));
            if (row == GammaRow) d.Gamma = v / 100.0; else d.Shadows = v;
            if (d.SameColor(p)) drafts.Remove(p); else drafts[p] = d;
            if (p == Cur) LoadProfile(); else list.Invalidate();
            engine.Apply(Draft(p));
            string text = L.T(Sliders[row]) + " " + (row == GammaRow ? d.Gamma.ToString("0.00") : v.ToString());
            pendingLog = L.T("Ajuste rápido de {0}: {1}", p.Name, text); Say(text, p.Name, false, engine.Spec(p));
        }

        // Al mantener una tecla o arrastrar una barra llegan muchos cambios: en el registro basta el ultimo
        void FlushQuick() { if (pendingLog != null && pendingLog != Log.Last) Log.Add(pendingLog); pendingLog = null; }

        // ---------- juegos ----------
        Game CurGame { get { return games.SelectedIndex >= 0 && games.SelectedIndex < cfg.Games.Count ? cfg.Games[games.SelectedIndex] : null; } }

        void DrawGame(object s, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= cfg.Games.Count) return;
            var g = cfg.Games[e.Index];
            DrawRow(e, g.Name.Length > 0 ? g.Name : g.Process, g.Process, null);
        }

        void FillGames(int sel)
        {
            games.Items.Clear();
            foreach (var g in cfg.Games) games.Items.Add(g);
            if (cfg.Games.Count > 0) games.SelectedIndex = Math.Max(0, Math.Min(sel, cfg.Games.Count - 1));
            LoadGame();
        }

        void LoadGame()
        {
            var g = CurGame; gameEdit.Visible = g != null; gameEmpty.Visible = g == null; if (g == null) return;
            loading = true;
            gameName.Text = g.Name; gameProcess.Text = g.Process; gameHdr.Checked = g.HdrOff; gameHdrBack.Checked = g.HdrRestore; gameHdrBack.Enabled = g.HdrOff;
            gameProfile.SelectedIndex = Math.Max(0, string.IsNullOrEmpty(g.Profile) ? 0 : gameProfile.Items.IndexOf(g.Profile));
            loading = false;
        }

        void FillGameProfiles()
        {
            bool old = loading; loading = true;
            gameProfile.Items.Clear(); gameProfile.Items.Add(L.T("Ninguno (cambio manual)"));
            foreach (var p in cfg.Profiles) gameProfile.Items.Add(p.Name);
            loading = old; LoadGame();
        }

        public void AddGame(string title, string process)
        {
            int i = cfg.Games.FindIndex(g => string.Equals(g.Process, process, StringComparison.OrdinalIgnoreCase));
            if (i < 0) { cfg.Games.Add(new Game { Name = title, Process = process }); i = cfg.Games.Count - 1; SaveSoon(); }
            FillGames(i);
        }

        void DeleteGame()
        {
            var g = CurGame; if (g == null) return;
            if (MessageBox.Show(this, L.T("¿Desea eliminar \"{0}\" de la lista?", g.Name), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int i = games.SelectedIndex; cfg.Games.Remove(g); FillGames(i); SaveSoon();
        }

        // Programas con ventana. Solo se lee la lista de ventanas y procesos; no se abre ninguno.
        static List<string> OpenPrograms()
        {
            var pids = new HashSet<int>(); int own = Process.GetCurrentProcess().Id;
            EnumWindows((h, l) =>
            {
                uint pid; if (IsWindowVisible(h) && GetWindowTextLength(h) > 0) { GetWindowThreadProcessId(h, out pid); pids.Add((int)pid); }
                return true;
            }, IntPtr.Zero);
            var r = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in Process.GetProcesses()) { if (pids.Contains(p.Id) && p.Id != own) r.Add(p.ProcessName); p.Dispose(); }
            return new List<string>(r);
        }

        void PickProgram(Control under, Action<string, string> done)
        {
            var m = DarkMenu();
            m.Items.Add(L.T("Seleccionar archivo .exe…"), null, delegate
            {
                using (var d = new OpenFileDialog { Filter = L.T("Programas") + " (*.exe)|*.exe" })
                    if (d.ShowDialog(this) == DialogResult.OK) { string n = Path.GetFileNameWithoutExtension(d.FileName); done(n, n); }
            });
            m.Items.Add(new ToolStripSeparator());
            foreach (var n in OpenPrograms()) { string q = n; m.Items.Add(n.Replace("&", "&&"), null, delegate { done(q, q); }); }
            m.Closed += delegate { BeginInvoke((Action)m.Dispose); };
            m.Show(under, new Point(0, under.Height));
        }

        // ---------- monitores y configuracion ----------
        void FillMonitorCombo(Combo c, string spec, string savedName, bool withDefault)
        {
            c.Items.Clear(); var all = Display.List(); int sel = -1;
            Action<string, string, string> add = (s, n, t) => { c.Items.Add(new MonitorItem { Spec = s, Name = n, Text = t }); };
            if (withDefault) { add("", "", L.T("Predeterminado")); if (string.IsNullOrEmpty(spec)) sel = 0; }
            var now = string.IsNullOrEmpty(spec) || spec == "*" ? new List<MonitorInfo>() : Display.Resolve(spec, all);
            foreach (var m in all)
            {
                add(m.Id, m.Name, m.Name + (m.Primary ? "  (" + L.T("principal") + ")" : ""));
                if (now.Contains(m)) sel = c.Items.Count - 1;
            }
            add("*", "*", L.T("Todos los monitores")); if (spec == "*") sel = c.Items.Count - 1;
            if (sel < 0) { add(spec, savedName, savedName + " (" + L.T("no conectado") + ")"); sel = c.Items.Count - 1; }
            c.SelectedIndex = sel;
        }

        void FillMonitors()
        {
            loading = true;
            FillMonitorCombo(monitor, cfg.Monitor, cfg.MonitorName, false);
            if (Cur != null) FillMonitorCombo(profileMonitor, Cur.Monitor, Cur.MonitorName, true);
            loading = false; RefreshHdr();
        }

        void PickMonitor()
        {
            var m = monitor.SelectedItem as MonitorItem; if (loading || m == null) return;
            cfg.Monitor = m.Spec; cfg.MonitorName = m.Name;
            RefreshHdr(); engine.DefaultMonitorChanged(); SaveSoon();
        }

        void RefreshHdr()
        {
            var h = engine.HdrState();
            string t = h == null ? L.T("HDR: no disponible") : h == true ? L.T("HDR: activado") : L.T("HDR: desactivado");
            if (hdrText.Text == t) return;
            hdrText.Text = t; hdrBtn.Enabled = h != null; hdrBtn.Text = h == false ? L.T("Activar HDR") : L.T("Desactivar HDR");
        }

        void SetStartup(bool on)
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                    if (on) k.SetValue("NoBlackZone", "\"" + Application.ExecutablePath + "\" --bandeja"); else k.DeleteValue("NoBlackZone", false);
            }
            catch (Exception ex) { MessageBox.Show(this, L.T("No se ha podido configurar el inicio con Windows: {0}", ex.Message), Text); }
        }

        // ---------- aviso en pantalla ----------
        void ApplyAndSay(Profile p)
        {
            FlushQuick(); bool ok = engine.Apply(p); if (ok) Log.Add("Perfil aplicado: {0}", p.Name);
            Say(ok ? p.Name : L.T("No se ha podido aplicar {0}", p.Name), ok ? L.T("Perfil aplicado") : L.T("Consulte el motivo en la aplicación"), false, engine.Spec(p));
        }

        void Say(string title, string sub, bool afterHdr, string spec)
        {
            if (cfg.ShowNotice) notice.Say(title, sub, () => NoticeArea(spec), cfg.NoticePlace, afterHdr);
        }

        void Sample() { Say(L.T("Notificación de ejemplo"), L.T("Vista previa"), false, cfg.Monitor); }

        // El monitor al que se aplica el color; si son varios, el principal
        static Rectangle NoticeArea(string spec)
        {
            var ms = Display.Resolve(spec, Display.List());
            var m = ms.Find(x => x.Primary) ?? (ms.Count > 0 ? ms[0] : null);
            if (m != null) foreach (var s in Screen.AllScreens) if (s.DeviceName == m.Gdi) return s.Bounds;
            return Screen.PrimaryScreen.Bounds;
        }

        // ---------- bandeja, estado, guardado ----------
        static ContextMenuStrip DarkMenu()
        { var m = new ContextMenuStrip(); m.Renderer = new MenuRenderer(); m.ForeColor = Theme.Text; return m; }

        void BuildTray()
        {
            var old = tray.ContextMenuStrip; var m = DarkMenu();
            foreach (var p in cfg.Profiles)
            {
                var q = p; var it = new ToolStripMenuItem(p.Name.Replace("&", "&&"));
                it.ShortcutKeyDisplayString = p.Key == 0 ? "" : HotkeyBox.Describe(p.Mods, p.Key);
                it.Click += delegate { ApplyAndSay(q); }; m.Items.Add(it);
            }
            int count = cfg.Profiles.Count;
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(L.T("Restablecer color"), null, delegate { ResetColor("Color restablecido"); Say(L.T("Color restablecido"), "NoBlackZone", false, cfg.Monitor); });
            var hd = m.Items.Add("HDR", null, delegate { engine.ToggleHdr(); });
            m.Opening += delegate
            {
                for (int i = 0; i < count && i < cfg.Profiles.Count; i++) ((ToolStripMenuItem)m.Items[i]).Checked = engine.IsActive(cfg.Profiles[i]);
                var h = engine.HdrState(); hd.Enabled = h != null;
                hd.Text = h == null ? L.T("HDR no disponible") : h == true ? L.T("Desactivar HDR") : L.T("Activar HDR");
            };
            if (HasUpdate) m.Items.Add(L.T("Actualizar a la versión {0}", NewName), null, delegate { StartUpdate(); });
            m.Items.Add(L.T("Abrir"), null, delegate { Open(); });
            m.Items.Add(L.T("Salir"), null, delegate { Quit(); });
            tray.ContextMenuStrip = m; if (old != null) old.Dispose();
            if (tray.Icon == null) { tray.Icon = Logo.ToIcon(SystemInformation.SmallIconSize.Width); tray.Visible = true; tray.DoubleClick += delegate { Open(); }; }
        }

        void RefreshStatus()
        {
            status.Text = engine.Status; list.Invalidate(); RefreshHdr();
            string t = "NoBlackZone: " + (engine.AnyActive ? engine.ActiveNames() : L.T("sin perfil"));
            tray.Text = t.Length > 63 ? t.Substring(0, 63) : t;
        }

        void SaveSoon() { saveTimer.Stop(); saveTimer.Start(); }
        void SaveNow()
        {
            try { cfg.Save(); } catch (Exception ex) { status.Text = L.T("No se ha podido guardar: {0}", ex.Message); }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !reallyExit) { e.Cancel = true; CloseScene(); Hide(); return; }
            base.OnFormClosing(e);
            saveTimer.Stop(); SaveNow(); timer.Stop();
            SystemEvents.DisplaySettingsChanged -= OnDisplays;
            FlushQuick(); engine.Reset(); Log.Add("Aplicación cerrada ({0})", e.CloseReason); hot.Dispose(); notice.Dispose(); tray.Visible = false; tray.Dispose();
        }
        protected override void OnFormClosed(FormClosedEventArgs e) { base.OnFormClosed(e); Application.ExitThread(); }
        public void Quit()
        {
            if (!updating && drafts.Count > 0 && MessageBox.Show(this, L.T("Hay perfiles con cambios sin guardar. ¿Desea salir sin guardarlos?"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            reallyExit = true; foreach (var o in OwnedForms) if (o.Modal) o.Close();
            Close();
        }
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
            // tras actualizar la version portable: deja que la anterior guarde y se cierre
            int wait = Array.IndexOf(args, "--espera"), id;
            if (wait >= 0 && wait + 1 < args.Length && int.TryParse(args[wait + 1], out id))
                try { using (var old = Process.GetProcessById(id)) old.WaitForExit(15000); } catch (Exception) { }
            bool first;
            using (var mutex = new Mutex(true, "NoBlackZone_instancia", out first))
            using (var ev = new EventWaitHandle(false, EventResetMode.AutoReset, "NoBlackZone_abrir"))
            using (var quit = new EventWaitHandle(false, EventResetMode.AutoReset, "NoBlackZone_cerrar"))   // lo usa el instalador
            {
                if (!first) { ev.Set(); return; }
                AppDomain.CurrentDomain.UnhandledException += (s, e) => Log.Add("Error: {0}", e.ExceptionObject);
                var cfg = Config.Load(); Log.Start(cfg);
                var f = new MainForm(cfg, Array.IndexOf(args, "--bandeja") < 0);
                var h = f.Handle; MainForm.CleanUpdate(); f.Begin();
                ThreadPool.RegisterWaitForSingleObject(ev, delegate { try { f.BeginInvoke((Action)f.Open); } catch (InvalidOperationException) { } }, null, -1, false);
                ThreadPool.RegisterWaitForSingleObject(quit, delegate { try { f.BeginInvoke((Action)f.Quit); } catch (InvalidOperationException) { } }, null, -1, false);
                Application.Run(f);
                GC.KeepAlive(mutex);
            }
#endif
        }
    }
}
