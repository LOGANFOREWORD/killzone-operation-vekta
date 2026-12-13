// Killzone - Operation Vekta — launcher wide (nav + pannelli). Nessun PCSX2.
// Rebuild: launcher\build.bat  (pubblicato in killzone-pc-native-for-fun)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Killzone1Remastered
{
    /// <summary>Stringhe UI IT/EN da locales\it.txt / en.txt (accanto all'exe o in ..\locales).</summary>
    static class Loc
    {
        static readonly Dictionary<string, string> Map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public static string Lang { get; private set; }

        public static void Init()
        {
            string want = (Environment.GetEnvironmentVariable("KILLZONE_LAUNCHER_LANG") ?? "").Trim().ToLowerInvariant();
            if (want != "en" && want != "it")
            {
                string ui = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                want = (ui == "it") ? "it" : "en";
            }
            Lang = want;
            Map.Clear();
            foreach (string path in CandidateLocaleFiles(want))
            {
                if (!File.Exists(path)) continue;
                try
                {
                    foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                    {
                        string line = raw.Trim();
                        if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        string k = line.Substring(0, eq).Trim();
                        string v = line.Substring(eq + 1).Trim().Replace("\\n", "\n");
                        Map[k] = v;
                    }
                    break;
                }
                catch { }
            }
        }

        static IEnumerable<string> CandidateLocaleFiles(string lang)
        {
            string name = lang + ".txt";
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            yield return Path.Combine(baseDir, "locales", name);
            yield return Path.Combine(baseDir, name);
            yield return Path.Combine(baseDir, "..", "locales", name);
            yield return Path.Combine(baseDir, "..", "..", "locales", name);
            // Dev tree: repo\launcher → repo\locales
            yield return Path.Combine(baseDir, "..", "..", "..", "locales", name);
        }

        public static string T(string key, string fallback)
        {
            string v;
            if (Map.TryGetValue(key, out v) && !string.IsNullOrEmpty(v)) return v;
            return fallback;
        }
    }

    static class Program
    {
        public static string GameRoot { get; private set; }
        public static string ExtendedDir { get; private set; }
        public static string ClassicDir { get; private set; }
        public static string IsoUsa { get; private set; }
        const string ExeName = "killzone.exe";
        const string IniName = "killzone.ini";
        static string PrefsFile;

        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        static void ResolvePaths()
        {
            string envRoot = Environment.GetEnvironmentVariable("KILLZONE_ROOT");
            string root = null;
            if (!string.IsNullOrWhiteSpace(envRoot) && Directory.Exists(envRoot.Trim()))
                root = Path.GetFullPath(envRoot.Trim());

            if (root == null)
            {
                string probe = AppDomain.CurrentDomain.BaseDirectory;
                for (int i = 0; i < 6 && !string.IsNullOrEmpty(probe); i++)
                {
                    if (Directory.Exists(Path.Combine(probe, "PC-Extended")))
                    {
                        root = probe;
                        break;
                    }
                    DirectoryInfo parent = Directory.GetParent(probe);
                    probe = parent != null ? parent.FullName : null;
                }
            }

            // No machine-specific fallbacks (e.g. G:\…) in the public tree.
            if (root == null)
                root = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".."));

            GameRoot = root;
            ExtendedDir = Path.Combine(GameRoot, "PC-Extended");
            ClassicDir = Path.Combine(GameRoot, "PC");

            string appData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Killzone1Remastered");
            PrefsFile = Path.Combine(appData, "remastered-prefs.txt");

            string envIso = Environment.GetEnvironmentVariable("KILLZONE_ISO");
            if (!string.IsNullOrWhiteSpace(envIso) && File.Exists(envIso.Trim()))
            {
                IsoUsa = Path.GetFullPath(envIso.Trim());
            }
            else
            {
                string iniIso = TryReadIsoFromIni(Path.Combine(ExtendedDir, IniName));
                if (!string.IsNullOrEmpty(iniIso) && File.Exists(iniIso))
                    IsoUsa = iniIso;
                else
                    IsoUsa = FindUsaIso(GameRoot) ?? Path.Combine(GameRoot, "ISO", "Killzone (USA) SCUS-97402.iso");
            }
        }

        static string TryReadIsoFromIni(string iniPath)
        {
            try
            {
                if (!File.Exists(iniPath)) return null;
                string section = "";
                foreach (string raw in File.ReadAllLines(iniPath))
                {
                    string t = raw.Trim();
                    if (t.Length == 0 || t.StartsWith(";")) continue;
                    if (t.StartsWith("[") && t.EndsWith("]"))
                    {
                        section = t.Substring(1, t.Length - 2).Trim().ToLowerInvariant();
                        continue;
                    }
                    if (section != "paths") continue;
                    int eq = t.IndexOf('=');
                    if (eq <= 0) continue;
                    if (string.Equals(t.Substring(0, eq).Trim(), "ISO", StringComparison.OrdinalIgnoreCase))
                    {
                        string v = t.Substring(eq + 1).Trim().Trim('"');
                        return string.IsNullOrEmpty(v) ? null : v;
                    }
                }
            }
            catch { }
            return null;
        }

        static string FindUsaIso(string root)
        {
            string isoDir = Path.Combine(root, "ISO");
            if (!Directory.Exists(isoDir)) return null;
            string[] preferred = {
                "Killzone (USA) SCUS-97402.iso",
                "SCUS-97402.iso",
                "Killzone USA.iso"
            };
            foreach (string name in preferred)
            {
                string p = Path.Combine(isoDir, name);
                if (File.Exists(p)) return p;
            }
            foreach (string p in Directory.GetFiles(isoDir, "*.iso"))
            {
                string n = Path.GetFileName(p).ToUpperInvariant();
                if (n.Contains("SCUS-97402") || n.Contains("USA") || n.Contains("NTSC"))
                    return p;
            }
            return null;
        }

        [STAThread]
        static int Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Loc.Init();
            ResolvePaths();

            try
            {
                if (!Directory.Exists(ExtendedDir))
                    return Fail(Loc.T("err_no_extended", "Cartella PC-Extended mancante:\n") + ExtendedDir);

                string exePath = Path.Combine(ExtendedDir, ExeName);
                if (!File.Exists(exePath))
                    return Fail(Loc.T("err_no_exe", "Manca killzone.exe in PC-Extended.\n") + exePath);

                if (!File.Exists(IsoUsa))
                    return Fail(Loc.T("err_no_iso",
                        "ISO USA (SCUS-97402) mancante.\nUsa la tua copia legale.\nImposta KILLZONE_ISO, Paths.ISO nell'ini, oppure metti l'ISO in GameRoot\\ISO\\.\nAtteso:\n") + IsoUsa);

                Settings s = Settings.LoadDefaults();
                LoadPrefs(s);
                MergeIniIntoSettings(Path.Combine(ExtendedDir, IniName), s);

                bool direct = HasArg(args, "play", "--play", "--direct");
                bool applyOnly = HasArg(args, "--apply-only", "apply-only");
                if (HasArg(args, "fsr3", "--fsr3")) s.Upscaler = "fsr3";
                if (HasArg(args, "fsr1", "--fsr1")) s.Upscaler = "fsr1";
                if (HasArg(args, "--ui-sharp", "ui-sharp")) s.ApplyUiSharpProfile();
                if (HasArg(args, "--effects-full", "effects-full", "--balanced", "balanced", "--locked120", "locked120"))
                    s.ApplyEffectsFullProfile();
                if (HasArg(args, "--effects-on", "effects-on"))
                {
                    // Solo toggle effetti: non forza MotionBlur (rovina feel aim a 120).
                    s.Glow = true; s.LensBlur = true; s.NoiseFilter = true; s.MotionBlur = false;
                }
                if (HasArg(args, "--mouse-linear", "mouse-linear"))
                    s.ApplyMouseLinearDefaults();

                if (applyOnly)
                {
                    SavePrefs(s);
                    ApplyAll(Path.Combine(ExtendedDir, IniName), exePath, s);
                    VerifyIniWrote(Path.Combine(ExtendedDir, IniName), s);
                    Console.WriteLine("OK ini: Glow=" + (s.Glow ? 1 : 0) +
                        " FpsLimit=" + s.FpsLimit +
                        " MouseSens=" + Fmt(s.MouseSensitivity) +
                        " RawMouse=" + (s.RawMouse ? 1 : 0) +
                        " Upscale=" + s.Upscale + " Upscaler=" + s.Upscaler +
                        " Renderer=" + s.Renderer);
                    return 0;
                }

                if (!direct)
                {
                    using (var dlg = new MainForm(s))
                    {
                        DialogResult r = dlg.ShowDialog();
                        if (r == DialogResult.Cancel)
                            return 0;
                        s = dlg.Current;
                        SavePrefs(s);
                        if (r == DialogResult.Ignore)
                        {
                            ApplyAll(Path.Combine(ExtendedDir, IniName), exePath, s);
                            VerifyIniWrote(Path.Combine(ExtendedDir, IniName), s);
                            MessageBox.Show(
                                "Profilo scritto su PC-Extended\\killzone.ini.\n" +
                                "Display: " + s.Width + "x" + s.Height + " " + s.WindowMode + "\n" +
                                "FpsLimit=" + s.FpsLimit + " VSync=" + (s.VSync ? 1 : 0) + "\n" +
                                "Glow=" + (s.Glow ? 1 : 0) + " Upscale=" + s.Upscale + " Upscaler=" + s.Upscaler + "\n" +
                                "MouseSens=" + Fmt(s.MouseSensitivity) + " RawMouse=" + (s.RawMouse ? 1 : 0),
                                "Killzone - Operation Vekta",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return 0;
                        }
                    }
                }
                else
                {
                    SavePrefs(s);
                }

                ApplyAll(Path.Combine(ExtendedDir, IniName), exePath, s);
                VerifyIniWrote(Path.Combine(ExtendedDir, IniName), s);
                LaunchDirect(exePath);
                return 0;
            }
            catch (Exception ex)
            {
                return Fail("Errore launcher:\n" + ex.Message);
            }
        }

        static void ApplyAll(string iniPath, string exePath, Settings s)
        {
            EnsureProfile(iniPath, s);
            PreferHighPerformanceGpu(exePath);
            if (s.ClearVulkanCache)
                ClearVulkanCache();
        }

        static void ClearVulkanCache()
        {
            try
            {
                string cache = Path.Combine(ExtendedDir, "cache");
                foreach (string name in new[] { "vulkan_pipelines.bin", "vulkan_shaders.bin", "vulkan_shaders.idx" })
                {
                    string p = Path.Combine(cache, name);
                    if (File.Exists(p)) File.Delete(p);
                }
            }
            catch { }
        }

        static void VerifyIniWrote(string iniPath, Settings s)
        {
            if (!File.Exists(iniPath))
                throw new Exception("killzone.ini non creato: " + iniPath);
            string t = File.ReadAllText(iniPath, Encoding.UTF8);
            if (!ContainsKeyValue(t, "Show", "0"))
                throw new Exception("Launcher.Show non è 0 — rischio doppia UI.");
            if (!ContainsKeyValue(t, "Glow", s.Glow ? "1" : "0"))
                throw new Exception("Glow non scritto correttamente nell'ini.");
            if (!ContainsKeyValue(t, "NoiseFilter", s.NoiseFilter ? "1" : "0"))
                throw new Exception("NoiseFilter non scritto correttamente.");
            if (!ContainsKeyValue(t, "MotionBlur", s.MotionBlur ? "1" : "0"))
                throw new Exception("MotionBlur non scritto correttamente.");
            if (!ContainsKeyValue(t, "Upscale", s.Upscale.ToString()))
                throw new Exception("Upscale non scritto correttamente.");
            if (!ContainsKeyValue(t, "Upscaler", s.Upscaler))
                throw new Exception("Upscaler non scritto correttamente.");
            if (!ContainsKeyValue(t, "Sharpen", s.Sharpen.ToString()))
                throw new Exception("Sharpen non scritto correttamente.");
            if (!ContainsKeyValue(t, "MouseSensitivity", Fmt(s.MouseSensitivity)))
                throw new Exception("MouseSensitivity non scritto correttamente.");
            if (!ContainsKeyValue(t, "MouseYawScale", Fmt(s.MouseYawScale)))
                throw new Exception("MouseYawScale non scritto correttamente.");
            if (!ContainsKeyValue(t, "MousePitchScale", Fmt(s.MousePitchScale)))
                throw new Exception("MousePitchScale non scritto correttamente.");
            if (!ContainsKeyValue(t, "RawMouse", s.RawMouse ? "1" : "0"))
                throw new Exception("RawMouse non scritto correttamente.");
            if (!ContainsKeyValue(t, "FpsLimit", s.FpsLimit.ToString()))
                throw new Exception("FpsLimit non scritto correttamente.");
            if (!ContainsKeyValue(t, "Width", s.Width.ToString()) || !ContainsKeyValue(t, "Height", s.Height.ToString()))
                throw new Exception("Risoluzione Display non scritta correttamente.");
            if (!ContainsKeyValue(t, "ThreadedGraphics", s.ThreadedGraphics.ToString()))
                throw new Exception("ThreadedGraphics non scritto correttamente.");
        }

        static bool ContainsKeyValue(string text, string key, string value)
        {
            using (var sr = new StringReader(text))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string t = line.Trim();
                    if (t.StartsWith(";")) continue;
                    int eq = t.IndexOf('=');
                    if (eq <= 0) continue;
                    if (string.Equals(t.Substring(0, eq).Trim(), key, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(t.Substring(eq + 1).Trim(), value, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }

        static bool HasArg(string[] args, params string[] names)
        {
            if (args == null) return false;
            foreach (string a in args)
                foreach (string n in names)
                    if (string.Equals(a, n, StringComparison.OrdinalIgnoreCase))
                        return true;
            return false;
        }

        static void LoadPrefs(Settings s)
        {
            try
            {
                if (!File.Exists(PrefsFile)) return;
                foreach (string line in File.ReadAllLines(PrefsFile))
                {
                    string t = line.Trim();
                    int eq = t.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = t.Substring(0, eq).Trim().ToLowerInvariant();
                    string v = t.Substring(eq + 1).Trim();
                    ApplyPref(s, k, v);
                }
            }
            catch { }
        }

        static void ApplyPref(Settings s, string k, string v)
        {
            int i; float f;
            switch (k)
            {
                case "playmode": case "mode":
                    break;
                case "upscaler":
                    v = v.ToLowerInvariant();
                    if (v == "fsr3" || v == "fsr1" || v == "off") s.Upscaler = v;
                    break;
                case "renderer":
                    v = v.ToLowerInvariant();
                    if (v == "vulkan" || v == "d3d12" || v == "d3d11") s.Renderer = v;
                    break;
                case "windowmode":
                    v = v.ToLowerInvariant();
                    if (v == "borderless" || v == "fullscreen" || v == "windowed") s.WindowMode = v;
                    break;
                case "renderscalepolicy":
                    s.RenderScalePolicy = (v == "balanced") ? "balanced" : "quality"; break;
                case "mipmapping":
                    s.Mipmapping = (v == "ps2") ? "ps2" : "highest"; break;
                case "glow": s.Glow = IsTrue(v); break;
                case "lensblur": s.LensBlur = IsTrue(v); break;
                case "vsync": s.VSync = IsTrue(v); break;
                case "fpslimit": if (int.TryParse(v, out i)) s.FpsLimit = Clamp(i, 0, 360); break;
                case "volume": if (int.TryParse(v, out i)) s.MasterVolume = Clamp(i, 0, 100); break;
                case "upscalersharpening": case "sharpening":
                    if (int.TryParse(v, out i)) s.UpscalerSharpening = Clamp(i, 0, 100); break;
                case "sharpen": if (int.TryParse(v, out i)) s.Sharpen = Clamp(i, 0, 100); break;
                case "showfps": s.ShowFps = IsTrue(v); break;
                case "motionblur": s.MotionBlur = IsTrue(v); break;
                case "noisefilter": s.NoiseFilter = IsTrue(v); break;
                case "upscale": if (int.TryParse(v, out i)) s.Upscale = Clamp(i, 0, 8); break;
                case "anisotropy": if (int.TryParse(v, out i)) s.Anisotropy = ClampAniso(i); break;
                case "sharpscaling": s.SharpScaling = IsTrue(v); break;
                case "bilinear": s.Bilinear = IsTrue(v); break;
                case "fxaa": s.Fxaa = IsTrue(v); break;
                case "smaa": s.Smaa = IsTrue(v); break;
                case "texturereplacement": s.TextureReplacement = IsTrue(v); break;
                case "framepacing": s.FramePacing = IsTrue(v); break;
                case "threadedgraphics": if (int.TryParse(v, out i)) s.ThreadedGraphics = Clamp(i, -1, 1); break;
                case "renderdistance": if (TryFloat(v, out f)) s.RenderDistance = ClampF(f, 1f, 2f); break;
                case "lodscale": if (TryFloat(v, out f)) s.LodScale = ClampF(f, 1f, 4f); break;
                case "fov": case "fieldofview": if (TryFloat(v, out f)) s.Fov = (f <= 0) ? 0 : ClampF(f, 60f, 130f); break;
                case "weaponfov": case "weaponfieldofview": if (TryFloat(v, out f)) s.WeaponFov = (f <= 0) ? 0 : ClampF(f, 50f, 120f); break;
                case "mousesensitivity": case "mousesens": if (TryFloat(v, out f)) s.MouseSensitivity = ClampF(f, 0.05f, 20f); break;
                case "mouseyawscale": case "yawscale": if (TryFloat(v, out f)) s.MouseYawScale = ClampF(f, 0.05f, 5f); break;
                case "mousepitchscale": case "pitchscale": if (TryFloat(v, out f)) s.MousePitchScale = ClampF(f, 0.05f, 5f); break;
                case "rawmouse": s.RawMouse = IsTrue(v); break;
                case "inverty": s.InvertY = IsTrue(v); break;
                case "stickdeadzone": if (TryFloat(v, out f)) s.StickDeadzone = ClampF(f, 0f, 0.5f); break;
                case "stickrange": if (TryFloat(v, out f)) s.StickRange = ClampF(f, 0.5f, 2f); break;
                case "skipintro": s.SkipIntro = IsTrue(v); break;
                case "skiplogos": s.SkipLogos = IsTrue(v); break;
                case "width": if (int.TryParse(v, out i) && i >= 640) s.Width = i; break;
                case "height": if (int.TryParse(v, out i) && i >= 480) s.Height = i; break;
                case "clearvulkancache": s.ClearVulkanCache = IsTrue(v); break;
                case "fsr3inputmode": s.Fsr3InputMode = (v == "experimental") ? "experimental" : "strict"; break;
            }
        }

        static void MergeIniIntoSettings(string iniPath, Settings s)
        {
            try
            {
                if (!File.Exists(iniPath)) return;
                string section = "";
                foreach (string raw in File.ReadAllLines(iniPath))
                {
                    string t = raw.Trim();
                    if (t.Length == 0 || t.StartsWith(";")) continue;
                    if (t.StartsWith("[") && t.EndsWith("]"))
                    {
                        section = t.Substring(1, t.Length - 2).Trim().ToLowerInvariant();
                        continue;
                    }
                    int eq = t.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = t.Substring(0, eq).Trim().ToLowerInvariant();
                    string v = t.Substring(eq + 1).Trim();
                    if (section == "display" || section == "graphics" || section == "input" ||
                        section == "audio" || section == "game")
                        ApplyPref(s, k, v);
                }
            }
            catch { }
        }

        static void SavePrefs(Settings s)
        {
            try
            {
                string prefsDir = Path.GetDirectoryName(PrefsFile);
                if (!string.IsNullOrEmpty(prefsDir))
                    Directory.CreateDirectory(prefsDir);
                var sb = new StringBuilder();
                sb.AppendLine("playmode=remastered_en");
                sb.AppendLine("renderer=" + s.Renderer);
                sb.AppendLine("windowmode=" + s.WindowMode);
                sb.AppendLine("width=" + s.Width);
                sb.AppendLine("height=" + s.Height);
                sb.AppendLine("upscaler=" + s.Upscaler);
                sb.AppendLine("renderscalepolicy=" + s.RenderScalePolicy);
                sb.AppendLine("mipmapping=" + s.Mipmapping);
                sb.AppendLine("glow=" + B(s.Glow));
                sb.AppendLine("lensblur=" + B(s.LensBlur));
                sb.AppendLine("vsync=" + B(s.VSync));
                sb.AppendLine("fpslimit=" + s.FpsLimit);
                sb.AppendLine("volume=" + s.MasterVolume);
                sb.AppendLine("upscalersharpening=" + s.UpscalerSharpening);
                sb.AppendLine("sharpen=" + s.Sharpen);
                sb.AppendLine("showfps=" + B(s.ShowFps));
                sb.AppendLine("motionblur=" + B(s.MotionBlur));
                sb.AppendLine("noisefilter=" + B(s.NoiseFilter));
                sb.AppendLine("upscale=" + s.Upscale);
                sb.AppendLine("anisotropy=" + s.Anisotropy);
                sb.AppendLine("sharpscaling=" + B(s.SharpScaling));
                sb.AppendLine("bilinear=" + B(s.Bilinear));
                sb.AppendLine("fxaa=" + B(s.Fxaa));
                sb.AppendLine("smaa=" + B(s.Smaa));
                sb.AppendLine("texturereplacement=" + B(s.TextureReplacement));
                sb.AppendLine("framepacing=" + B(s.FramePacing));
                sb.AppendLine("threadedgraphics=" + s.ThreadedGraphics);
                sb.AppendLine("renderdistance=" + Fmt(s.RenderDistance));
                sb.AppendLine("lodscale=" + Fmt(s.LodScale));
                sb.AppendLine("fov=" + Fmt(s.Fov));
                sb.AppendLine("weaponfov=" + Fmt(s.WeaponFov));
                sb.AppendLine("mousesensitivity=" + Fmt(s.MouseSensitivity));
                sb.AppendLine("mouseyawscale=" + Fmt(s.MouseYawScale));
                sb.AppendLine("mousepitchscale=" + Fmt(s.MousePitchScale));
                sb.AppendLine("rawmouse=" + B(s.RawMouse));
                sb.AppendLine("inverty=" + B(s.InvertY));
                sb.AppendLine("stickdeadzone=" + Fmt(s.StickDeadzone));
                sb.AppendLine("stickrange=" + Fmt(s.StickRange));
                sb.AppendLine("skipintro=" + B(s.SkipIntro));
                sb.AppendLine("skiplogos=" + B(s.SkipLogos));
                sb.AppendLine("fsr3inputmode=" + s.Fsr3InputMode);
                sb.AppendLine("clearvulkancache=" + B(s.ClearVulkanCache));
                sb.AppendLine("showlauncher=0");
                File.WriteAllText(PrefsFile, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }

        static string B(bool v) { return v ? "1" : "0"; }
        public static string Fmt(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }

        static void EnsureProfile(string iniPath, Settings s)
        {
            string renderer = s.Renderer;
            string upscaler = s.Upscaler;
            if ((upscaler == "fsr1" || upscaler == "fsr3") && renderer != "vulkan")
                renderer = "vulkan";

            var keys = new[]
            {
                new KeyVal("Config", "Version", "3"),
                new KeyVal("Display", "WindowMode", s.WindowMode),
                new KeyVal("Display", "Width", s.Width.ToString()),
                new KeyVal("Display", "Height", s.Height.ToString()),
                new KeyVal("Display", "VSync", B(s.VSync)),
                new KeyVal("Display", "FpsLimit", s.FpsLimit.ToString()),
                new KeyVal("Display", "ShowFps", B(s.ShowFps)),
                new KeyVal("Display", "FramePacing", B(s.FramePacing)),
                new KeyVal("Display", "ThreadedGraphics", s.ThreadedGraphics.ToString()),
                new KeyVal("Graphics", "Renderer", renderer),
                new KeyVal("Graphics", "RenderScalePolicy", s.RenderScalePolicy),
                new KeyVal("Graphics", "Upscale", s.Upscale.ToString()),
                new KeyVal("Graphics", "Upscaler", upscaler),
                new KeyVal("Graphics", "UpscalerSharpening", s.UpscalerSharpening.ToString()),
                new KeyVal("Graphics", "FSR3InputMode", s.Fsr3InputMode),
                new KeyVal("Graphics", "Aspect", "16:9"),
                new KeyVal("Graphics", "Anisotropy", s.Anisotropy.ToString()),
                new KeyVal("Graphics", "Mipmapping", s.Mipmapping),
                new KeyVal("Graphics", "FXAA", B(s.Fxaa)),
                new KeyVal("Graphics", "SMAA", B(s.Smaa)),
                new KeyVal("Graphics", "SmaaThreshold", "0.2"),
                new KeyVal("Graphics", "TextureReplacement", B(s.TextureReplacement)),
                new KeyVal("Graphics", "Bilinear", B(s.Bilinear)),
                new KeyVal("Graphics", "SharpScaling", B(s.SharpScaling)),
                new KeyVal("Graphics", "Sharpen", s.Sharpen.ToString()),
                new KeyVal("Graphics", "NoiseFilter", B(s.NoiseFilter)),
                new KeyVal("Graphics", "MotionBlur", B(s.MotionBlur)),
                new KeyVal("Graphics", "Glow", B(s.Glow)),
                new KeyVal("Graphics", "LensBlur", B(s.LensBlur)),
                new KeyVal("Graphics", "RenderDistance", Fmt(s.RenderDistance)),
                new KeyVal("Graphics", "LodScale", Fmt(s.LodScale)),
                new KeyVal("Graphics", "FieldOfView", Fmt(s.Fov)),
                new KeyVal("Graphics", "WeaponFieldOfView", Fmt(s.WeaponFov)),
                new KeyVal("Input", "MouseSensitivity", Fmt(s.MouseSensitivity)),
                new KeyVal("Input", "MouseYawScale", Fmt(s.MouseYawScale)),
                new KeyVal("Input", "MousePitchScale", Fmt(s.MousePitchScale)),
                new KeyVal("Input", "InvertY", B(s.InvertY)),
                new KeyVal("Input", "RawMouse", B(s.RawMouse)),
                new KeyVal("Input", "AimMode", "Hold"),
                new KeyVal("Input", "SprintMode", "Hold"),
                new KeyVal("Input", "StickDeadzone", Fmt(s.StickDeadzone)),
                new KeyVal("Input", "StickRange", Fmt(s.StickRange)),
                new KeyVal("Audio", "MasterVolume", s.MasterVolume.ToString()),
                new KeyVal("Game", "SkipIntro", B(s.SkipIntro)),
                new KeyVal("Game", "SkipLogos", B(s.SkipLogos)),
                new KeyVal("Paths", "ISO", IsoUsa),
                new KeyVal("Launcher", "Show", "0"),
                new KeyVal("Testing", "UnlockAllLevels", "0"),
                new KeyVal("Testing", "SkipIntro", "0"),
                new KeyVal("Testing", "StartLevel", "0"),
                new KeyVal("Testing", "StartDifficulty", "0"),
                new KeyVal("Testing", "TestMemoryCard", "0"),
            };

            string text;
            if (!File.Exists(iniPath) || new FileInfo(iniPath).Length == 0)
                text = BuildDefaultIni();
            else
            {
                text = File.ReadAllText(iniPath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(text))
                    text = BuildDefaultIni();
            }

            text = StripKey(text, "Game", "PreferredLanguage");

            string headerTag = "profilo REMASTERED locked 120";
            if (!text.Contains(headerTag))
            {
                string header =
                    "; Killzone - Operation Vekta / KillzoneRecomp-Extended — locked 120 @1440p\r\n" +
                    "; UI unica = Killzone1-Remastered.exe (Launcher.Show=0, --no-launcher).\r\n" +
                    "; Default = UI nitida (D3D12+CAS, VSync on, audio-safe). Effetti full = Vulkan+FSR1 opt-in.\r\n" +
                    "; Hitch: KZ_VU_CACHE_MB=256 + KZ_AUDIO_BUFFER_MS=360 / KZ_AUDIO_HIGH_MS=560 (bat o env launcher).\r\n" +
                    "; Mira: lineare KBM (delta × sens × scale). Yaw=0.85 Pitch=1.70 RawMouse=1. MotionBlur=0.\r\n" +
                    "; Nessun PCSX2 da questo EXE. Boot English SCUS-97402.\r\n\r\n";
                while (text.StartsWith(";") || text.StartsWith("\r") || text.StartsWith("\n"))
                {
                    int nl = text.IndexOf('\n');
                    if (nl < 0) break;
                    string line = text.Substring(0, nl + 1);
                    if (line.TrimStart().StartsWith(";") || string.IsNullOrWhiteSpace(line))
                        text = text.Substring(nl + 1);
                    else
                        break;
                }
                text = header + text;
            }

            foreach (var kv in keys)
                text = UpsertKey(text, kv.Section, kv.Key, kv.Value);

            File.WriteAllText(iniPath, text, new UTF8Encoding(false));
        }

        static string StripKey(string text, string section, string key)
        {
            int secIdx = IndexOfSection(text, section);
            if (secIdx < 0) return text;
            string sectionHeader = "[" + section + "]";
            int secStart = text.IndexOf(sectionHeader, secIdx, StringComparison.OrdinalIgnoreCase);
            int contentStart = secStart + sectionHeader.Length;
            while (contentStart < text.Length && (text[contentStart] == '\r' || text[contentStart] == '\n'))
                contentStart++;
            int nextSec = FindNextSection(text, contentStart);
            int secEnd = nextSec < 0 ? text.Length : nextSec;
            string block = text.Substring(contentStart, secEnd - contentStart);
            var lines = block.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            var keep = new StringBuilder();
            foreach (string line in lines)
            {
                string trimmed = line.TrimStart();
                int eq = trimmed.IndexOf('=');
                if (eq > 0)
                {
                    string k = trimmed.Substring(0, eq).Trim();
                    if (string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
                        continue;
                }
                if (keep.Length > 0) keep.Append("\r\n");
                keep.Append(line);
            }
            string newBlock = keep.ToString();
            if (!newBlock.EndsWith("\r\n") && (block.EndsWith("\n") || block.EndsWith("\r")))
                newBlock += "\r\n";
            return text.Substring(0, contentStart) + newBlock + text.Substring(secEnd);
        }

        static string BuildDefaultIni()
        {
            return
                "[Config]\r\nVersion=3\r\n\r\n" +
                "[Display]\r\nWindowMode=borderless\r\nWidth=2560\r\nHeight=1440\r\n" +
                "VSync=1\r\nFpsLimit=120\r\nShowFps=0\r\nFramePacing=0\r\nThreadedGraphics=0\r\n\r\n" +
                "[Graphics]\r\nRenderer=d3d12\r\nRenderScalePolicy=quality\r\nUpscale=4\r\n" +
                "Upscaler=off\r\nUpscalerSharpening=0\r\nFSR3InputMode=strict\r\n" +
                "Aspect=16:9\r\nAnisotropy=16\r\nMipmapping=highest\r\nFXAA=0\r\nSMAA=0\r\n" +
                "SmaaThreshold=0.2\r\nTextureReplacement=1\r\nBilinear=1\r\nSharpScaling=1\r\nSharpen=40\r\n" +
                "NoiseFilter=0\r\nMotionBlur=0\r\nGlow=0\r\nLensBlur=0\r\n" +
                "RenderDistance=2\r\nLodScale=2\r\nFieldOfView=98\r\nWeaponFieldOfView=92\r\n\r\n" +
                "[Input]\r\nMouseSensitivity=3.0\r\nMouseYawScale=0.85\r\nMousePitchScale=1.70\r\n" +
                "InvertY=0\r\nRawMouse=1\r\n" +
                "AimMode=Hold\r\nSprintMode=Hold\r\nButtonPrompts=1\r\n" +
                "StickDeadzone=0.18\r\nStickRange=1.33\r\n\r\n" +
                "[Audio]\r\nMasterVolume=100\r\n\r\n" +
                "[Game]\r\nSkipIntro=1\r\nSkipLogos=1\r\n\r\n" +
                "[Paths]\r\nISO=" + IsoUsa + "\r\n\r\n" +
                "[Testing]\r\nUnlockAllLevels=0\r\nSkipIntro=0\r\nStartLevel=0\r\n" +
                "StartDifficulty=0\r\nTestMemoryCard=0\r\n\r\n" +
                "[Launcher]\r\nShow=0\r\n";
        }

        public static string UpsertKey(string text, string section, string key, string value)
        {
            string sectionHeader = "[" + section + "]";
            int secIdx = IndexOfSection(text, section);
            if (secIdx < 0)
            {
                if (!text.EndsWith("\n") && text.Length > 0)
                    text += "\r\n";
                text += "\r\n" + sectionHeader + "\r\n" + key + "=" + value + "\r\n";
                return text;
            }

            int secStart = text.IndexOf(sectionHeader, secIdx, StringComparison.OrdinalIgnoreCase);
            int contentStart = secStart + sectionHeader.Length;
            while (contentStart < text.Length && (text[contentStart] == '\r' || text[contentStart] == '\n'))
                contentStart++;

            int nextSec = FindNextSection(text, contentStart);
            int secEnd = nextSec < 0 ? text.Length : nextSec;
            string block = text.Substring(contentStart, secEnd - contentStart);

            var lines = block.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            bool found = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string trimmed = lines[i].TrimStart();
                if (trimmed.StartsWith(";") || trimmed.Length == 0)
                    continue;
                int eq = trimmed.IndexOf('=');
                if (eq <= 0) continue;
                string k = trimmed.Substring(0, eq).Trim();
                if (string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
                {
                    lines[i] = key + "=" + value;
                    found = true;
                    break;
                }
            }

            string newBlock;
            if (found)
            {
                newBlock = string.Join("\r\n", lines);
                if ((block.EndsWith("\n") || block.EndsWith("\r")) && !newBlock.EndsWith("\r\n") && block.Length > 0)
                    newBlock += "\r\n";
            }
            else
            {
                newBlock = key + "=" + value + "\r\n" + string.Join("\r\n", lines);
                if (!newBlock.EndsWith("\r\n") && (block.EndsWith("\n") || block.Length == 0))
                    newBlock += "\r\n";
            }

            return text.Substring(0, contentStart) + newBlock + text.Substring(secEnd);
        }

        static int IndexOfSection(string text, string section)
        {
            string header = "[" + section + "]";
            int idx = 0;
            while (idx < text.Length)
            {
                int found = text.IndexOf(header, idx, StringComparison.OrdinalIgnoreCase);
                if (found < 0) return -1;
                if (found == 0 || text[found - 1] == '\n' || text[found - 1] == '\r')
                    return found;
                idx = found + 1;
            }
            return -1;
        }

        static int FindNextSection(string text, int from)
        {
            for (int i = from; i < text.Length; i++)
            {
                if (text[i] == '[' && (i == 0 || text[i - 1] == '\n' || text[i - 1] == '\r'))
                {
                    int end = text.IndexOf(']', i);
                    if (end > i) return i;
                }
            }
            return -1;
        }

        static void PreferHighPerformanceGpu(string exePath)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(
                    @"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (key != null)
                        key.SetValue(exePath, "GpuPreference=2;", RegistryValueKind.String);
                }
            }
            catch { }
        }

        static void LaunchDirect(string exePath)
        {
            var psi = new ProcessStartInfo();
            psi.FileName = exePath;
            psi.WorkingDirectory = ExtendedDir;
            psi.UseShellExecute = false;
            psi.Arguments = "--no-launcher";
            psi.EnvironmentVariables["__NV_PRIME_RENDER_OFFLOAD"] = "1";
            psi.EnvironmentVariables["__GLX_VENDOR_LIBRARY_NAME"] = "nvidia";
            psi.EnvironmentVariables["CUDA_VISIBLE_DEVICES"] = "0";
            psi.EnvironmentVariables["SHIM_MCCOMPAT"] = "0x800000001";
            // P0 stabilità: VU cache 256 MB + buffer audio (bat/User env vincono se già impostati).
            EnsureChildEnv(psi, "KZ_VU_CACHE_MB", "256");
            EnsureChildEnv(psi, "KZ_AUDIO_BUFFER_MS", "360");
            EnsureChildEnv(psi, "KZ_AUDIO_HIGH_MS", "560");
            Process.Start(psi);
        }

        static void EnsureChildEnv(ProcessStartInfo psi, string key, string defaultValue)
        {
            string existing = Environment.GetEnvironmentVariable(key);
            psi.EnvironmentVariables[key] = string.IsNullOrWhiteSpace(existing) ? defaultValue : existing;
        }

        static bool IsTrue(string v)
        {
            return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        static bool TryFloat(string v, out float f)
        {
            return float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out f) ||
                   float.TryParse(v, NumberStyles.Float, CultureInfo.CurrentCulture, out f);
        }

        static int Fail(string message)
        {
            try
            {
                MessageBox.Show(message, "Killzone - Operation Vekta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
                Console.Error.WriteLine(message);
            }
            return 1;
        }

        static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        static float ClampF(float v, float min, float max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        static int ClampAniso(int v)
        {
            if (v <= 0) return 0;
            if (v <= 2) return 2;
            if (v <= 4) return 4;
            if (v <= 8) return 8;
            return 16;
        }

        struct KeyVal
        {
            public string Section;
            public string Key;
            public string Value;
            public KeyVal(string s, string k, string v) { Section = s; Key = k; Value = v; }
        }
    }

    sealed class Settings
    {
        public string Renderer = "d3d12";
        public string WindowMode = "borderless";
        public int Width = 2560;
        public int Height = 1440;
        public string Upscaler = "off";
        public string RenderScalePolicy = "quality";
        public string Mipmapping = "highest";
        public string Fsr3InputMode = "strict";
        public bool Glow = false;
        public bool LensBlur = false;
        public bool VSync = true;
        public int FpsLimit = 120;
        public int MasterVolume = 100;
        public int UpscalerSharpening = 0;
        public int Sharpen = 40;
        public int Upscale = 4;
        public int Anisotropy = 16;
        public bool ShowFps = false;
        public bool MotionBlur = false;
        public bool NoiseFilter = false;
        public bool SharpScaling = true;
        public bool Bilinear = true;
        public bool Fxaa = false;
        public bool Smaa = false;
        public bool TextureReplacement = true;
        public bool FramePacing = false;
        public int ThreadedGraphics = 0;
        public float RenderDistance = 2.0f;
        public float LodScale = 2.0f;
        // FOV ~98: sweep meno “stretto” del nativo ~87; WeaponFOV allineato.
        public float Fov = 98f;
        public float WeaponFov = 92f;
        // 1.0 = 0.05°/count lineare (kz_aim). Sens base ~3.0 con yaw calmo / pitch più alto.
        public float MouseSensitivity = 3.0f;
        // Yaw < 1 calma i flick al centro; pitch ~1.65–1.75 rende su/giù meno “molle”.
        public float MouseYawScale = 0.85f;
        public float MousePitchScale = 1.70f;
        public bool RawMouse = true;
        public bool InvertY = false;
        public float StickDeadzone = 0.18f;
        public float StickRange = 1.33f;
        public bool SkipIntro = true;
        public bool SkipLogos = true;
        public bool ClearVulkanCache = false;

        public static Settings LoadDefaults()
        {
            var s = new Settings();
            s.ApplyLocked120();
            return s;
        }

        public Settings Clone()
        {
            return (Settings)MemberwiseClone();
        }

        /// <summary>Base locked 120 + mouse lineare. Default stabile = UI nitida (D3D12), non Vulkan+FSR.</summary>
        public void ApplyLocked120()
        {
            // Default sicuro: D3D12. «Effetti full» (Vulkan+FSR1) resta opt-in — sotto carico GPU
            // starveva il callback SDL audio (crackling / audio rovinato).
            ApplyUiSharpProfile();
        }

        /// <summary>Effetti full: Vulkan+FSR1, Glow/Lens/Noise ON, MotionBlur OFF, mouse lineare. Opt-in (può stressare audio).</summary>
        public void ApplyEffectsFullProfile()
        {
            WindowMode = "borderless";
            Width = 2560; Height = 1440;
            Renderer = "vulkan";
            RenderScalePolicy = "quality";
            Upscale = 3;
            Upscaler = "fsr1";
            UpscalerSharpening = 20;
            Sharpen = 20;
            SharpScaling = true;
            Bilinear = true;
            Fxaa = false; Smaa = false;
            Glow = true;
            LensBlur = true;
            MotionBlur = false; // MotionBlur a 120 = feel “melassa” sugli sguardi ampi
            NoiseFilter = true;
            Anisotropy = 16; Mipmapping = "highest";
            TextureReplacement = true;
            VSync = true; FpsLimit = 120; FramePacing = false;
            ThreadedGraphics = 0;
            RenderDistance = 2f; LodScale = 2f;
            Fov = 98f; WeaponFov = 92f;
            ApplyMouseLinearDefaults();
            StickDeadzone = 0.18f; StickRange = 1.33f;
            SkipIntro = true; SkipLogos = true;
            ClearVulkanCache = false;
            Fsr3InputMode = "strict";
        }

        /// <summary>UI nitida: D3D12 nativo + CAS, effetti post bassi/off, senza FSR sull'HUD. Default audio-safe.</summary>
        public void ApplyUiSharpProfile()
        {
            WindowMode = "borderless";
            Width = 2560; Height = 1440;
            Renderer = "d3d12";
            RenderScalePolicy = "quality";
            Upscale = 4;
            Upscaler = "off";
            UpscalerSharpening = 0;
            Sharpen = 40;
            SharpScaling = true;
            Bilinear = true;
            Fxaa = false; Smaa = false;
            Glow = false;
            LensBlur = false;
            MotionBlur = false;
            NoiseFilter = false;
            Anisotropy = 16; Mipmapping = "highest";
            TextureReplacement = true;
            VSync = true; FpsLimit = 120; FramePacing = false;
            ThreadedGraphics = 0;
            RenderDistance = 2f; LodScale = 2f;
            Fov = 98f; WeaponFov = 92f;
            ApplyMouseLinearDefaults();
            StickDeadzone = 0.18f; StickRange = 1.33f;
            SkipIntro = true; SkipLogos = true;
            ClearVulkanCache = false;
            Fsr3InputMode = "strict";
        }

        /// <summary>
        /// Mira lineare costante: path raw KBM 1:1 (kz_aim), niente accel/boost al centro.
        /// Sens 3.0 · Yaw 0.85 · Pitch 1.70 · RawMouse=1.
        /// </summary>
        public void ApplyMouseLinearDefaults()
        {
            MouseSensitivity = 3.0f;
            MouseYawScale = 0.85f;
            MousePitchScale = 1.70f;
            RawMouse = true;
            InvertY = false;
        }

        public void ApplyBalanced5070()
        {
            ApplyEffectsFullProfile();
        }
    }

    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(12, 13, 15);
        public static readonly Color BgRaised = Color.FromArgb(18, 20, 24);
        public static readonly Color Card = Color.FromArgb(24, 26, 31);
        public static readonly Color CardBorder = Color.FromArgb(42, 46, 54);
        public static readonly Color Nav = Color.FromArgb(16, 18, 22);
        public static readonly Color Accent = Color.FromArgb(232, 93, 14);
        public static readonly Color AccentHot = Color.FromArgb(255, 120, 36);
        public static readonly Color AccentDim = Color.FromArgb(140, 55, 10);
        public static readonly Color Text = Color.FromArgb(236, 238, 242);
        public static readonly Color TextMuted = Color.FromArgb(140, 148, 160);
        public static readonly Color TextSoft = Color.FromArgb(190, 196, 206);
        public static readonly Color Ok = Color.FromArgb(90, 180, 110);
        public static readonly Color Warn = Color.FromArgb(220, 170, 70);
    }

    class BuffPanel : Panel
    {
        public BuffPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            UpdateStyles();
        }
    }

    sealed class CardPanel : BuffPanel
    {
        public string Title = "";
        public const int TitleBand = 44;
        public CardPanel()
        {
            BackColor = Theme.Card;
            Padding = new Padding(18, TitleBand, 18, 14);
            SetStyle(ControlStyles.Opaque, true);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Card);
            using (var path = RoundRect(0, 0, Width - 1, Height - 1, 8))
            using (var brush = new SolidBrush(Theme.Card))
            using (var pen = new Pen(Theme.CardBorder))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            if (!string.IsNullOrEmpty(Title))
            {
                using (var font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold))
                using (var brush = new SolidBrush(Theme.Accent))
                    g.DrawString(Title.ToUpperInvariant(), font, brush, 18, 12);
                using (var pen = new Pen(Color.FromArgb(55, Theme.Accent)))
                    g.DrawLine(pen, 18, 34, Math.Min(Width - 18, 280), 34);
            }
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class AccentButton : Button
    {
        public enum StyleKind { Primary, Secondary, Ghost, Nav }
        public StyleKind Kind = StyleKind.Secondary;
        public bool NavActive;
        bool _hover, _press;
        public AccentButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            FlatAppearance.CheckedBackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            ForeColor = Theme.Text;
            // Mai Transparent: lascia pittura stale / asset di altri controlli nel buffer.
            BackColor = Theme.BgRaised;
            UseVisualStyleBackColor = false;
            Image = null;
            AutoSize = false;
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Opaque | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, false);
            UpdateStyles();
        }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _press = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _press = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _press = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Tutto in OnPaint: evita erase Windows + compositing trasparente sbagliato.
        }
        Color EraseColor()
        {
            if (Kind == StyleKind.Nav) return Theme.Nav;
            if (Parent != null) return Parent.BackColor;
            return Theme.BgRaised;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            // Cancella SEMPRE l'intero client rect (niente overlay residui / icone scambiate).
            using (var erase = new SolidBrush(EraseColor()))
                g.FillRectangle(erase, ClientRectangle);

            Color fill, border, text = Theme.Text;
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

            if (Kind == StyleKind.Nav)
            {
                fill = NavActive ? Color.FromArgb(48, 28, 14) : (_hover ? Color.FromArgb(28, 31, 38) : Theme.Nav);
                text = NavActive ? Theme.AccentHot : (_hover ? Theme.Text : Theme.TextMuted);
                using (var brush = new SolidBrush(fill))
                    g.FillRectangle(brush, ClientRectangle);
                if (NavActive)
                    using (var accent = new SolidBrush(Theme.Accent))
                        g.FillRectangle(accent, 0, 6, 3, Height - 12);
                flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
                TextRenderer.DrawText(g, Text ?? "", Font, new Rectangle(16, 0, Math.Max(0, Width - 20), Height), text, flags);
                return;
            }

            if (Kind == StyleKind.Primary)
            {
                fill = _press ? Theme.AccentDim : (_hover ? Theme.AccentHot : Theme.Accent);
                border = fill; text = Color.FromArgb(20, 12, 6);
            }
            else if (Kind == StyleKind.Ghost)
            {
                fill = _hover ? Color.FromArgb(35, 38, 44) : EraseColor();
                border = Color.Transparent;
                text = _hover ? Theme.TextSoft : Theme.TextMuted;
            }
            else
            {
                fill = _press
                    ? Color.FromArgb(44, 48, 56)
                    : (_hover ? Color.FromArgb(38, 42, 50) : Color.FromArgb(30, 33, 40));
                border = _hover || _press ? Color.FromArgb(70, 76, 88) : Theme.CardBorder;
            }
            using (var path = RoundRect(0, 0, Width - 1, Height - 1, 6))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border))
            {
                g.FillPath(brush, path);
                if (Kind != StyleKind.Ghost) g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text ?? "", Font, ClientRectangle, text, flags);
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class ChoiceChip : BuffPanel
    {
        public string Caption = "";
        public string Hint = "";
        public bool Selected;
        public event EventHandler SelectedChanged;
        bool _hover;
        public ChoiceChip()
        {
            Cursor = Cursors.Hand;
            Size = new Size(280, 58);
            BackColor = Theme.Card;
            SetStyle(ControlStyles.Opaque, true);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e)
        {
            Selected = true; Invalidate();
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
            base.OnClick(e);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Color erase = Parent != null ? Parent.BackColor : Theme.Card;
            using (var eb = new SolidBrush(erase))
                g.FillRectangle(eb, ClientRectangle);
            Color fill = Selected ? Color.FromArgb(48, 28, 14) : (_hover ? Color.FromArgb(34, 37, 44) : Color.FromArgb(28, 31, 37));
            Color border = Selected ? Theme.Accent : (_hover ? Color.FromArgb(70, 76, 88) : Theme.CardBorder);
            using (var path = RoundRect(0, 0, Width - 1, Height - 1, 6))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border, Selected ? 1.5f : 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            int cx = 16, cy = Height / 2, r = 6;
            using (var pen = new Pen(Selected ? Theme.Accent : Theme.TextMuted, 1.5f))
                g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
            if (Selected)
                using (var brush = new SolidBrush(Theme.Accent))
                    g.FillEllipse(brush, cx - 3, cy - 3, 6, 6);
            using (var fTitle = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold))
            using (var fHint = new Font("Segoe UI", 8f))
            using (var bTitle = new SolidBrush(Theme.Text))
            using (var bHint = new SolidBrush(Theme.TextMuted))
            {
                g.DrawString(Caption, fTitle, bTitle, 32, 10);
                g.DrawString(Hint, fHint, bHint, 32, 32);
            }
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class DarkCheck : CheckBox
    {
        public DarkCheck()
        {
            AutoSize = false; Height = 28;
            ForeColor = Theme.TextSoft;
            Font = new Font("Segoe UI", 9.25f);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, false);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (var erase = new SolidBrush(Parent != null ? Parent.BackColor : Theme.Card))
                g.FillRectangle(erase, ClientRectangle);
            int box = 15; int y = (Height - box) / 2;
            using (var path = RoundRect(0, y, box, box, 3))
            using (var fill = new SolidBrush(Checked ? Theme.Accent : Color.FromArgb(32, 35, 42)))
            using (var pen = new Pen(Checked ? Theme.AccentHot : Theme.CardBorder))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            if (Checked)
                using (var pen = new Pen(Color.FromArgb(20, 12, 6), 2f))
                    g.DrawLines(pen, new[] { new Point(3, y + 7), new Point(6, y + 11), new Point(12, y + 3) });
            TextRenderer.DrawText(g, Text, Font, new Rectangle(22, 0, Width - 22, Height),
                Theme.TextSoft, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class MainForm : Form
    {
        enum Page { Display, Graphics, Effects, Quality, World, Mouse, Audio }

        const int FormW = 1200;
        const int FormH = 780;
        const int CardW = 940;
        const int NavW = 220;
        const int ContentPad = 20;

        AccentButton[] _navBtns;
        Panel[] _pages;
        ChoiceChip _fsrOff, _fsr1, _fsr3;
        DarkCheck _glow, _lens, _noise, _motion, _vsync, _showFps, _framePace;
        DarkCheck _sharpScale, _bilinear, _fxaa, _smaa, _texRep, _skipIntro, _skipLogos;
        DarkCheck _rawMouse, _invertY, _clearCache;
        IntStepper _fps, _upscale, _volume, _upSharp, _cas, _aniso, _tg, _fov, _wfov, _width, _height;
        FloatStepper _mouse, _yawScale, _pitchScale, _rd, _lod, _stickDz, _stickRange;
        ComboBox _renderer, _policy, _mip, _winMode;

        public Settings Current { get; private set; }

        public MainForm(Settings initial)
        {
            Current = initial.Clone();
            Text = Loc.T("app_title", "Killzone - Operation Vekta");
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false; MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(FormW, FormH);
            Font = new Font("Segoe UI", 9.25f);
            BackColor = Theme.Bg; ForeColor = Theme.Text;
            DoubleBuffered = true; ShowIcon = false;

            var header = BuildHeader();
            var bottom = BuildBottom();
            Controls.Add(bottom);
            Controls.Add(header);

            var body = new BuffPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Bg,
                Padding = new Padding(0)
            };
            Controls.Add(body);
            body.BringToFront();
            bottom.BringToFront();
            header.SendToBack();

            var nav = new BuffPanel
            {
                Dock = DockStyle.Left,
                Width = NavW,
                BackColor = Theme.Nav,
                Padding = new Padding(0)
            };
            nav.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.CardBorder))
                    e.Graphics.DrawLine(pen, nav.Width - 1, 0, nav.Width - 1, nav.Height);
            };

            var contentHost = new BuffPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Bg,
                Padding = new Padding(ContentPad, 16, ContentPad, 12)
            };
            body.Controls.Add(contentHost);
            body.Controls.Add(nav);

            // Colonna assoluta (no FlowLayout): evita paint multiplo nella stessa cella al primo layout
            // che lasciava scritte nav sovrapposte finché un hover non Invalidava il bottone.
            var navStack = new BuffPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Nav,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            nav.Controls.Add(navStack);

            string[] navLabels = {
                Loc.T("nav_display", "Display"),
                Loc.T("nav_graphics", "Graphics"),
                Loc.T("nav_effects", "Effetti"),
                Loc.T("nav_quality", "Qualità"),
                Loc.T("nav_fov", "FOV"),
                Loc.T("nav_mouse", "Mouse / Mira"),
                Loc.T("nav_audio", "Audio / Altro")
            };
            const int navBtnH = 44;
            const int navGap = 8;
            const int navPadX = 10;
            const int navPadY = 14;
            int navBtnW = NavW - (navPadX * 2);
            _navBtns = new AccentButton[navLabels.Length];
            for (int i = 0; i < navLabels.Length; i++)
            {
                int idx = i;
                var btn = new AccentButton
                {
                    Text = navLabels[i],
                    Kind = AccentButton.StyleKind.Nav,
                    AutoSize = false,
                    Margin = new Padding(0),
                    Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold),
                    BackColor = Theme.Nav,
                    Image = null,
                    NavActive = i == 0,
                    TabStop = true
                };
                btn.SetBounds(navPadX, navPadY + i * (navBtnH + navGap), navBtnW, navBtnH);
                btn.Click += (s, e) => ShowPage((Page)idx);
                _navBtns[i] = btn;
                navStack.Controls.Add(btn);
            }

            int noteY = navPadY + navLabels.Length * (navBtnH + navGap) + 4;
            var note = new Label
            {
                Text = Loc.T("nav_note", "English only\nPC-Extended\n--no-launcher"),
                AutoSize = false,
                Location = new Point(navPadX + 2, noteY),
                Size = new Size(navBtnW, 64),
                ForeColor = Theme.TextMuted,
                Font = new Font("Segoe UI", 8.25f),
                BackColor = Theme.Nav
            };
            navStack.Controls.Add(note);

            _pages = new Panel[7];
            _pages[0] = BuildPageDisplay();
            _pages[1] = BuildPageGraphics();
            _pages[2] = BuildPageEffects();
            _pages[3] = BuildPageQuality();
            _pages[4] = BuildPageWorld();
            _pages[5] = BuildPageMouse();
            _pages[6] = BuildPageAudio();

            foreach (var p in _pages)
            {
                p.Dock = DockStyle.Fill;
                p.Visible = false;
                contentHost.Controls.Add(p);
            }
            _pages[0].Visible = true;


            Shown += (s, e) =>
            {
                LayoutNavColumn();
                PurgeStartupPaintArtifacts();
            };
            Load += (s, e) => BeginInvoke(new Action(() =>
            {
                LayoutNavColumn();
                PurgeStartupPaintArtifacts();
            }));
        }

        /// <summary>
        /// Riposiziona sempre la nav in colonna fissa (niente FlowLayout / overlap al primo frame).
        /// </summary>
        void LayoutNavColumn()
        {
            if (_navBtns == null || _navBtns.Length == 0) return;
            Control stack = _navBtns[0].Parent;
            if (stack == null) return;
            const int btnH = 44, gap = 8, x = 10, startY = 14;
            int w = Math.Max(120, stack.ClientSize.Width - 20);
            for (int i = 0; i < _navBtns.Length; i++)
            {
                AccentButton btn = _navBtns[i];
                btn.AutoSize = false;
                btn.Margin = new Padding(0);
                btn.BackColor = Theme.Nav;
                btn.Image = null;
                btn.SetBounds(x, startY + i * (btnH + gap), w, btnH);
            }
            foreach (Control c in stack.Controls)
            {
                Label noteLbl = c as Label;
                if (noteLbl == null) continue;
                noteLbl.Location = new Point(x + 2, startY + _navBtns.Length * (btnH + gap) + 4);
                noteLbl.Size = new Size(w, 64);
                noteLbl.BackColor = Theme.Nav;
            }
        }

        /// <summary>
        /// Dopo layout: ripittura opaca di nav così non restano overlay/scritte stale del primo frame.
        /// </summary>
        void PurgeStartupPaintArtifacts()
        {
            if (_navBtns != null)
            {
                Control stack = _navBtns[0] != null ? _navBtns[0].Parent : null;
                if (stack != null)
                {
                    stack.Invalidate(true);
                    stack.Update();
                }
                for (int i = 0; i < _navBtns.Length; i++)
                {
                    AccentButton b = _navBtns[i];
                    if (b == null) continue;
                    b.BackColor = Theme.Nav;
                    b.Image = null;
                    b.Invalidate(true);
                    b.Update();
                }
            }
            Invalidate(true);
            Update();
            Refresh();
        }

        void ShowPage(Page page)
        {
            int idx = (int)page;
            for (int i = 0; i < _pages.Length; i++)
            {
                _pages[i].Visible = i == idx;
                _navBtns[i].NavActive = i == idx;
                _navBtns[i].BackColor = Theme.Nav;
                _navBtns[i].Image = null;
                _navBtns[i].Invalidate();
            }
        }

        Panel BuildPageDisplay()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard("Display / finestra", CardW, 360);
            card.Location = new Point(0, 0);

            _winMode = MakeCombo(20, 68, 170, new[] { "borderless", "fullscreen", "windowed" }, Current.WindowMode);
            _width = new IntStepper(Current.Width, 640, 7680) { Location = new Point(220, 66) };
            _height = new IntStepper(Current.Height, 480, 4320) { Location = new Point(380, 66) };
            var btn1440 = new AccentButton { Text = "1440p", Kind = AccentButton.StyleKind.Secondary, Location = new Point(540, 66), Size = new Size(80, 32) };
            var btn1080 = new AccentButton { Text = "1080p", Kind = AccentButton.StyleKind.Secondary, Location = new Point(630, 66), Size = new Size(80, 32) };
            var btn4k = new AccentButton { Text = "4K", Kind = AccentButton.StyleKind.Secondary, Location = new Point(720, 66), Size = new Size(70, 32) };
            btn1440.Click += (s, e) => { _width.SetValue(2560); _height.SetValue(1440); };
            btn1080.Click += (s, e) => { _width.SetValue(1920); _height.SetValue(1080); };
            btn4k.Click += (s, e) => { _width.SetValue(3840); _height.SetValue(2160); };

            _vsync = MkCheck("VSync", Current.VSync, 20, 140, 100);
            _fps = new IntStepper(Current.FpsLimit, 0, 360) { Location = new Point(150, 138) };
            _showFps = MkCheck("ShowFPS", Current.ShowFps, 320, 140, 110);
            _framePace = MkCheck("FramePacing", Current.FramePacing, 460, 140, 140);

            _tg = new IntStepper(Current.ThreadedGraphics, -1, 1) { Location = new Point(20, 210) };
            _clearCache = MkCheck("Clear Vulkan cache al Play", Current.ClearVulkanCache, 200, 212, 300);

            // P0: UI nitida = percorso consigliato (Primary); Effetti full resta opt-in (Secondary).
            var btnUi = new AccentButton
            {
                Text = Loc.T("btn_ui_sharp", "UI nitida (D3D12+CAS)"), Kind = AccentButton.StyleKind.Primary,
                Location = new Point(20, 280), Size = new Size(220, 40)
            };
            var btnEffects = new AccentButton
            {
                Text = Loc.T("btn_effects_full", "Effetti full (FSR1)"), Kind = AccentButton.StyleKind.Secondary,
                Location = new Point(256, 280), Size = new Size(220, 40)
            };
            btnUi.Click += (s, e) => { Current.ApplyUiSharpProfile(); ReloadFromCurrent(); };
            btnEffects.Click += (s, e) => { Current.ApplyEffectsFullProfile(); ReloadFromCurrent(); };

            card.Controls.Add(MakeMuted("WindowMode", 20, 50));
            card.Controls.Add(_winMode);
            card.Controls.Add(MakeMuted("Width", 220, 50));
            card.Controls.Add(_width);
            card.Controls.Add(MakeMuted("Height", 380, 50));
            card.Controls.Add(_height);
            card.Controls.Add(btn1440); card.Controls.Add(btn1080); card.Controls.Add(btn4k);
            card.Controls.Add(_vsync);
            card.Controls.Add(MakeMuted("FpsLimit", 150, 120));
            card.Controls.Add(_fps);
            card.Controls.Add(_showFps); card.Controls.Add(_framePace);
            card.Controls.Add(MakeMuted("ThreadedGraphics (-1 / 0 / 1)", 20, 192));
            card.Controls.Add(_tg); card.Controls.Add(_clearCache);
            card.Controls.Add(btnUi); card.Controls.Add(btnEffects);

            var hint = new Label
            {
                Text = Loc.T("tip_display_default",
                    "Default = «UI nitida» (D3D12+CAS, VSync on, audio-safe). «Effetti full» = Vulkan+FSR1 opt-in."),
                Location = new Point(0, 380), Size = new Size(CardW, 28),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.5f), BackColor = Theme.Bg
            };
            var hitch = new Label
            {
                Text = Loc.T("tip_hitch",
                    "Se stutter/hitch: VSync on + UI nitida + KZ_VU_CACHE_MB=256 (bat) + buffer audio 360/560. ISO meglio su SSD/NVMe."),
                Location = new Point(0, 406), Size = new Size(CardW, 28),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.5f), BackColor = Theme.Bg
            };
            page.Controls.Add(card);
            page.Controls.Add(hint);
            page.Controls.Add(hitch);
            return page;
        }

        Panel BuildPageGraphics()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard("Renderer / Upscaler", CardW, 360);
            card.Location = new Point(0, 0);

            _fsrOff = new ChoiceChip { Caption = "Off (nativo)", Hint = "CAS / UI nitida", Selected = Current.Upscaler == "off", Location = new Point(20, 54), Size = new Size(280, 58) };
            _fsr1 = new ChoiceChip { Caption = "FSR1", Hint = "Vulkan · stabile 120", Selected = Current.Upscaler == "fsr1", Location = new Point(316, 54), Size = new Size(280, 58) };
            _fsr3 = new ChoiceChip { Caption = "FSR3 SR", Hint = "Ghost HUD possibile", Selected = Current.Upscaler == "fsr3", Location = new Point(612, 54), Size = new Size(280, 58) };
            WireTriple(_fsrOff, _fsr1, _fsr3);

            _renderer = MakeCombo(20, 168, 150, new[] { "vulkan", "d3d12", "d3d11" }, Current.Renderer);
            _policy = MakeCombo(200, 168, 130, new[] { "quality", "balanced" }, Current.RenderScalePolicy);
            _upscale = new IntStepper(Current.Upscale, 0, 8) { Location = new Point(360, 166) };
            _upSharp = new IntStepper(Current.UpscalerSharpening, 0, 100) { Location = new Point(540, 166) };

            card.Controls.Add(_fsrOff); card.Controls.Add(_fsr1); card.Controls.Add(_fsr3);
            card.Controls.Add(MakeMuted("Renderer", 20, 148)); card.Controls.Add(_renderer);
            card.Controls.Add(MakeMuted("Policy", 200, 148)); card.Controls.Add(_policy);
            card.Controls.Add(MakeMuted("Upscale", 360, 148)); card.Controls.Add(_upscale);
            card.Controls.Add(MakeMuted("FSR sharp %", 540, 148)); card.Controls.Add(_upSharp);

            var tip = new Label
            {
                Text = "Profilo locked 120 @1440p 5070 Ti: Vulkan + FSR1 + Upscale=3 + SharpScaling.\n" +
                       "Alternativa UI nitida: D3D12 + Upscaler=off + CAS Sharpen alto (pagina Qualità).\n" +
                       "FSR1/FSR3 forzano Renderer=vulkan in scrittura ini.",
                Location = new Point(20, 230), Size = new Size(CardW - 60, 90),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageEffects()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard("Effetti post (bloom / grain / blur)", CardW, 300);
            card.Location = new Point(0, 0);

            _glow = MkCheck("Glow (bloom)", Current.Glow, 20, 58, 160);
            _lens = MkCheck("LensBlur", Current.LensBlur, 210, 58, 130);
            _noise = MkCheck("NoiseFilter", Current.NoiseFilter, 370, 58, 140);
            _motion = MkCheck("MotionBlur", Current.MotionBlur, 540, 58, 140);

            var btnFx = new AccentButton
            {
                Text = "Effetti PS2 ON", Kind = AccentButton.StyleKind.Secondary,
                Location = new Point(20, 120), Size = new Size(180, 38)
            };
            btnFx.Click += (s, e) =>
            {
                _glow.Checked = true; _lens.Checked = true; _noise.Checked = true; _motion.Checked = true;
            };
            var btnFluid = new AccentButton
            {
                Text = "Fluidità 120 (Glow+Lens, no Motion)", Kind = AccentButton.StyleKind.Secondary,
                Location = new Point(216, 120), Size = new Size(320, 38)
            };
            btnFluid.Click += (s, e) =>
            {
                _glow.Checked = true; _lens.Checked = true; _noise.Checked = true; _motion.Checked = false;
            };

            var tip = new Label
            {
                Text = "Glow = alone emissivo reale. Noise = film grain (on/off). LensBlur = blur lente.\n" +
                       "MotionBlur spesso toglie fluidità a 120 FPS — default Remastered = OFF.\n" +
                       "Nessuna chiave Smoke/Fog: la nebbia scala con RenderDistance.",
                Location = new Point(20, 190), Size = new Size(CardW - 60, 80),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };

            card.Controls.Add(_glow); card.Controls.Add(_lens); card.Controls.Add(_noise); card.Controls.Add(_motion);
            card.Controls.Add(btnFx); card.Controls.Add(btnFluid); card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageQuality()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard("Qualità / AA / texture", CardW, 300);
            card.Location = new Point(0, 0);

            _sharpScale = MkCheck("SharpScaling", Current.SharpScaling, 20, 58, 150);
            _bilinear = MkCheck("Bilinear", Current.Bilinear, 190, 58, 120);
            _fxaa = MkCheck("FXAA", Current.Fxaa, 330, 58, 100);
            _smaa = MkCheck("SMAA", Current.Smaa, 450, 58, 100);
            _texRep = MkCheck("TextureReplacement", Current.TextureReplacement, 570, 58, 200);

            _cas = new IntStepper(Current.Sharpen, 0, 100) { Location = new Point(20, 140) };
            _mip = MakeCombo(220, 142, 140, new[] { "highest", "ps2" }, Current.Mipmapping);
            _aniso = new IntStepper(Current.Anisotropy, 0, 16) { Location = new Point(400, 140) };

            card.Controls.Add(_sharpScale); card.Controls.Add(_bilinear); card.Controls.Add(_fxaa);
            card.Controls.Add(_smaa); card.Controls.Add(_texRep);
            card.Controls.Add(MakeMuted("CAS Sharpen %", 20, 120)); card.Controls.Add(_cas);
            card.Controls.Add(MakeMuted("Mipmapping", 220, 120)); card.Controls.Add(_mip);
            card.Controls.Add(MakeMuted("Anisotropy", 400, 120)); card.Controls.Add(_aniso);

            var tip = new Label
            {
                Text = "SMAA solo D3D11 (su Vulkan/D3D12 ignorato). SharpScaling+CAS aiutano UI e scale.\nTextureReplacement = HD pack se presente in PC-Extended.",
                Location = new Point(20, 200), Size = new Size(CardW - 60, 60),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageWorld()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard("Distanza / LOD / FOV", CardW, 290);
            card.Location = new Point(0, 0);

            _rd = new FloatStepper(Current.RenderDistance, 1f, 2f, 0.1f) { Location = new Point(20, 70) };
            _lod = new FloatStepper(Current.LodScale, 1f, 4f, 0.25f) { Location = new Point(240, 70) };
            _fov = new IntStepper((int)Current.Fov, 0, 130) { Location = new Point(20, 150) };
            _wfov = new IntStepper((int)Current.WeaponFov, 0, 120) { Location = new Point(240, 150) };

            card.Controls.Add(MakeMuted("RenderDistance", 20, 52)); card.Controls.Add(_rd);
            card.Controls.Add(MakeMuted("LodScale", 240, 52)); card.Controls.Add(_lod);
            card.Controls.Add(MakeMuted("FOV (0=default)", 20, 132)); card.Controls.Add(_fov);
            card.Controls.Add(MakeMuted("WeaponFOV", 240, 132)); card.Controls.Add(_wfov);

            var tip = new Label
            {
                Text = "FOV 98 / WeaponFOV 92: sweep meno stretto del nativo (~87). Se troppo fish-eye, scendi a 95/90.\n" +
                       "RenderDistance alza anche fog. LodScale = mesh dettagliate più lontano.",
                Location = new Point(20, 210), Size = new Size(CardW - 60, 55),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageMouse()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard("Mouse / Mira", CardW, 360);
            card.Location = new Point(0, 0);

            // UI semplificata: jargon (YawScale / linear / hot) nascosto; mappato dietro label chiare.
            _mouse = new FloatStepper(Current.MouseSensitivity, 0.05f, 10f, 0.1f) { Location = new Point(20, 72) };
            _pitchScale = new FloatStepper(Current.MousePitchScale, 0.05f, 5f, 0.05f) { Location = new Point(20, 148) };
            _yawScale = new FloatStepper(Current.MouseYawScale, 0.05f, 5f, 0.05f) { Location = new Point(0, 0), Visible = false, Size = new Size(1, 1) };
            _rawMouse = MkCheck("Raw mouse (consigliato)", Current.RawMouse, 220, 74, 240);
            _invertY = MkCheck("Inverti asse Y", Current.InvertY, 480, 74, 160);
            _stickDz = new FloatStepper(Current.StickDeadzone, 0f, 0.5f, 0.02f) { Location = new Point(20, 250) };
            _stickRange = new FloatStepper(Current.StickRange, 0.5f, 2f, 0.05f) { Location = new Point(240, 250) };

            var btnReset = new AccentButton
            {
                Text = "Predefinito", Kind = AccentButton.StyleKind.Primary,
                Location = new Point(700, 70), Size = new Size(140, 34)
            };
            btnReset.Click += (s, e) =>
            {
                Current.ApplyMouseLinearDefaults();
                _mouse.SetValue(Current.MouseSensitivity);
                _yawScale.SetValue(Current.MouseYawScale);
                _pitchScale.SetValue(Current.MousePitchScale);
                _rawMouse.Checked = true;
                _invertY.Checked = false;
            };

            card.Controls.Add(MakeMuted("Sensibilità (orizzontale)", 20, 52));
            card.Controls.Add(_mouse);
            card.Controls.Add(_rawMouse);
            card.Controls.Add(_invertY);
            card.Controls.Add(btnReset);
            card.Controls.Add(MakeMuted("Sensibilità verticale", 20, 128));
            card.Controls.Add(_pitchScale);
            card.Controls.Add(MakeMuted("Pad · deadzone (opz.)", 20, 230));
            card.Controls.Add(_stickDz);
            card.Controls.Add(MakeMuted("Pad · range (opz.)", 240, 230));
            card.Controls.Add(_stickRange);

            var tip = new Label
            {
                Text = "Movimenti larghi = stessa risposta del mouse, non curva joypad.\n" +
                       "Flick ampi restano lineari (delta × sens), mai clamp stick ±1 / accel pad. Predefinito: 3.0 · vert. 1.70 · raw on.",
                Location = new Point(20, 300), Size = new Size(CardW - 60, 48),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageAudio()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard("Audio / boot", CardW, 260);
            card.Location = new Point(0, 0);

            _volume = new IntStepper(Current.MasterVolume, 0, 100) { Location = new Point(20, 70) };
            _skipIntro = MkCheck("SkipIntro", Current.SkipIntro, 220, 72, 130);
            _skipLogos = MkCheck("SkipLogos", Current.SkipLogos, 380, 72, 130);

            card.Controls.Add(MakeMuted("Volume %", 20, 52)); card.Controls.Add(_volume);
            card.Controls.Add(_skipIntro); card.Controls.Add(_skipLogos);

            var tip = new Label
            {
                Text = Loc.T("tip_audio_lang",
                    "Gioco: English (boot USA SCUS-97402). Nessuno switch lingua → emulatore.\n" +
                    "IT reale solo fuori da questo EXE (PCSX2 + SCES-52004 via bat separato).\n" +
                    "Audio: KZ_AUDIO_BUFFER_MS=360 / KZ_AUDIO_HIGH_MS=560 (già nel bat Remastered)."),
                Location = new Point(20, 130), Size = new Size(CardW - 60, 90),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        void ReloadFromCurrent()
        {
            SetCombo(_winMode, Current.WindowMode);
            _width.SetValue(Current.Width); _height.SetValue(Current.Height);
            _vsync.Checked = Current.VSync; _fps.SetValue(Current.FpsLimit);
            _showFps.Checked = Current.ShowFps; _framePace.Checked = Current.FramePacing;
            _fsrOff.Selected = Current.Upscaler == "off";
            _fsr1.Selected = Current.Upscaler == "fsr1";
            _fsr3.Selected = Current.Upscaler == "fsr3";
            _fsrOff.Invalidate(); _fsr1.Invalidate(); _fsr3.Invalidate();
            SetCombo(_renderer, Current.Renderer); SetCombo(_policy, Current.RenderScalePolicy);
            _upscale.SetValue(Current.Upscale); _upSharp.SetValue(Current.UpscalerSharpening);
            _glow.Checked = Current.Glow; _lens.Checked = Current.LensBlur;
            _noise.Checked = Current.NoiseFilter; _motion.Checked = Current.MotionBlur;
            _sharpScale.Checked = Current.SharpScaling; _bilinear.Checked = Current.Bilinear;
            _fxaa.Checked = Current.Fxaa; _smaa.Checked = Current.Smaa; _texRep.Checked = Current.TextureReplacement;
            _cas.SetValue(Current.Sharpen); SetCombo(_mip, Current.Mipmapping); _aniso.SetValue(Current.Anisotropy);
            _rd.SetValue(Current.RenderDistance); _lod.SetValue(Current.LodScale);
            _tg.SetValue(Current.ThreadedGraphics); _clearCache.Checked = Current.ClearVulkanCache;
            _fov.SetValue((int)Current.Fov); _wfov.SetValue((int)Current.WeaponFov);
            _mouse.SetValue(Current.MouseSensitivity); _rawMouse.Checked = Current.RawMouse; _invertY.Checked = Current.InvertY;
            _yawScale.SetValue(Current.MouseYawScale); _pitchScale.SetValue(Current.MousePitchScale);
            _stickDz.SetValue(Current.StickDeadzone); _stickRange.SetValue(Current.StickRange);
            _volume.SetValue(Current.MasterVolume); _skipIntro.Checked = Current.SkipIntro; _skipLogos.Checked = Current.SkipLogos;
        }

        static void WireTriple(ChoiceChip a, ChoiceChip b, ChoiceChip c)
        {
            a.SelectedChanged += (s, e) => { b.Selected = false; c.Selected = false; b.Invalidate(); c.Invalidate(); };
            b.SelectedChanged += (s, e) => { a.Selected = false; c.Selected = false; a.Invalidate(); c.Invalidate(); };
            c.SelectedChanged += (s, e) => { a.Selected = false; b.Selected = false; a.Invalidate(); b.Invalidate(); };
        }

        static void SetCombo(ComboBox cb, string v)
        {
            for (int i = 0; i < cb.Items.Count; i++)
                if (string.Equals(cb.Items[i].ToString(), v, StringComparison.OrdinalIgnoreCase))
                { cb.SelectedIndex = i; return; }
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
        }

        ComboBox MakeCombo(int x, int y, int w, string[] items, string selected)
        {
            var cb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(x, y), Width = w, Height = 28,
                BackColor = Color.FromArgb(32, 35, 42), ForeColor = Theme.Text, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.25f)
            };
            foreach (string it in items) cb.Items.Add(it);
            SetCombo(cb, selected);
            return cb;
        }

        DarkCheck MkCheck(string text, bool on, int x, int y, int w)
        {
            return new DarkCheck { Text = text, Checked = on, Location = new Point(x, y), Width = w };
        }

        Panel BuildBottom()
        {
            var wrap = new BuffPanel { Dock = DockStyle.Bottom, Height = 96, BackColor = Theme.BgRaised };
            wrap.Paint += (s, e) => { using (var pen = new Pen(Theme.CardBorder)) e.Graphics.DrawLine(pen, 0, 0, wrap.Width, 0); };
            var play = new AccentButton
            {
                Text = Loc.T("btn_play", "▶  PLAY"), Kind = AccentButton.StyleKind.Primary,
                Location = new Point(20, 16), Size = new Size(180, 46),
                Font = new Font("Segoe UI Semibold", 12.5f, FontStyle.Bold)
            };
            play.Click += (s, e) => { CaptureSettings(); DialogResult = DialogResult.OK; Close(); };
            var apply = new AccentButton { Text = Loc.T("btn_apply", "Applica"), Kind = AccentButton.StyleKind.Secondary, Location = new Point(216, 20), Size = new Size(110, 38) };
            apply.Click += (s, e) => { CaptureSettings(); DialogResult = DialogResult.Ignore; Close(); };
            var folder = new AccentButton { Text = Loc.T("btn_folder", "Apri cartella"), Kind = AccentButton.StyleKind.Secondary, Location = new Point(340, 20), Size = new Size(140, 38) };
            folder.Click += (s, e) => { try { Process.Start("explorer.exe", Program.ExtendedDir); } catch (Exception ex) { MessageBox.Show(ex.Message); } };
            var cancel = new AccentButton { Text = Loc.T("btn_close", "Chiudi"), Kind = AccentButton.StyleKind.Secondary, Location = new Point(494, 20), Size = new Size(110, 38) };
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            bool isoOk = File.Exists(Program.IsoUsa);
            var statusIso = new Label
            {
                Text = isoOk
                    ? Loc.T("status_iso_ok", "●  ISO USA OK  ·  Play → killzone.exe --no-launcher  ·  locked 120 ·  Show=0")
                    : Loc.T("status_iso_missing", "●  ISO USA mancante"),
                Location = new Point(640, 22), Size = new Size(540, 22),
                ForeColor = isoOk ? Theme.Ok : Theme.Accent,
                Font = new Font("Segoe UI Semibold", 8.5f), BackColor = Theme.BgRaised
            };
            var statusPath = new Label
            {
                Text = Program.GameRoot, Location = new Point(640, 48), Size = new Size(540, 20),
                ForeColor = Theme.TextMuted, Font = new Font("Consolas", 8.25f), BackColor = Theme.BgRaised
            };
            wrap.Controls.Add(play); wrap.Controls.Add(apply); wrap.Controls.Add(folder); wrap.Controls.Add(cancel);
            wrap.Controls.Add(statusIso); wrap.Controls.Add(statusPath);
            AcceptButton = play; CancelButton = cancel;
            return wrap;
        }

        BuffPanel BuildHeader()
        {
            var header = new BuffPanel { Dock = DockStyle.Top, Height = 72, BackColor = Theme.BgRaised };
            header.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, header.Width, header.Height),
                    Theme.BgRaised, Color.FromArgb(22, 18, 14), LinearGradientMode.ForwardDiagonal))
                    g.FillRectangle(brush, header.ClientRectangle);
                using (var accent = new SolidBrush(Theme.Accent))
                    g.FillRectangle(accent, 0, 0, 5, header.Height);
                using (var fTitle = new Font("Segoe UI Semibold", 16f, FontStyle.Bold))
                using (var fSub = new Font("Segoe UI", 8.5f))
                using (var bTitle = new SolidBrush(Theme.Text))
                using (var bSub = new SolidBrush(Theme.TextMuted))
                {
                    g.DrawString(Loc.T("app_hero", "KILLZONE - OPERATION VEKTA"), fTitle, bTitle, 22, 12);
                    g.DrawString(Loc.T("app_subtitle", "1200×780 · locked 120 · UI nitida · PC-Extended · English · --no-launcher"), fSub, bSub, 24, 44);
                }
                using (var pen = new Pen(Theme.CardBorder))
                    g.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };
            return header;
        }

        void CaptureSettings()
        {
            Current.WindowMode = _winMode.SelectedItem != null ? _winMode.SelectedItem.ToString() : "borderless";
            Current.Width = _width.Value;
            Current.Height = _height.Value;
            Current.VSync = _vsync.Checked;
            Current.FpsLimit = _fps.Value;
            Current.ShowFps = _showFps.Checked;
            Current.FramePacing = _framePace.Checked;
            Current.Upscaler = _fsr3.Selected ? "fsr3" : (_fsr1.Selected ? "fsr1" : "off");
            Current.Fsr3InputMode = Current.Upscaler == "fsr3" ? "experimental" : "strict";
            Current.Renderer = _renderer.SelectedItem != null ? _renderer.SelectedItem.ToString() : "vulkan";
            Current.RenderScalePolicy = _policy.SelectedItem != null ? _policy.SelectedItem.ToString() : "quality";
            Current.Upscale = _upscale.Value;
            Current.UpscalerSharpening = _upSharp.Value;
            Current.Glow = _glow.Checked;
            Current.LensBlur = _lens.Checked;
            Current.NoiseFilter = _noise.Checked;
            Current.MotionBlur = _motion.Checked;
            Current.SharpScaling = _sharpScale.Checked;
            Current.Bilinear = _bilinear.Checked;
            Current.Fxaa = _fxaa.Checked;
            Current.Smaa = _smaa.Checked;
            Current.TextureReplacement = _texRep.Checked;
            Current.Sharpen = _cas.Value;
            Current.Mipmapping = _mip.SelectedItem != null ? _mip.SelectedItem.ToString() : "highest";
            Current.Anisotropy = _aniso.Value <= 0 ? 0 : (_aniso.Value <= 2 ? 2 : (_aniso.Value <= 4 ? 4 : (_aniso.Value <= 8 ? 8 : 16)));
            Current.RenderDistance = _rd.Value;
            Current.LodScale = _lod.Value;
            Current.ThreadedGraphics = _tg.Value;
            Current.ClearVulkanCache = _clearCache.Checked;
            Current.Fov = _fov.Value;
            Current.WeaponFov = _wfov.Value;
            Current.MouseSensitivity = _mouse.Value;
            Current.MouseYawScale = _yawScale.Value;
            Current.MousePitchScale = _pitchScale.Value;
            Current.RawMouse = _rawMouse.Checked;
            Current.InvertY = _invertY.Checked;
            Current.StickDeadzone = _stickDz.Value;
            Current.StickRange = _stickRange.Value;
            Current.MasterVolume = _volume.Value;
            Current.SkipIntro = _skipIntro.Checked;
            Current.SkipLogos = _skipLogos.Checked;
        }

        CardPanel MakeCard(string title, int w, int h)
        {
            return new CardPanel { Title = title, Size = new Size(w, h), Anchor = AnchorStyles.Top | AnchorStyles.Left };
        }

        Label MakeMuted(string text, int x, int y)
        {
            int tw = TextRenderer.MeasureText(text, new Font("Segoe UI", 8.5f)).Width + 8;
            return new Label
            {
                Text = text, AutoSize = false, Location = new Point(x, y),
                Size = new Size(Math.Max(160, tw), 16),
                ForeColor = Theme.TextSoft, BackColor = Theme.Card, Font = new Font("Segoe UI", 8.5f)
            };
        }
    }

    sealed class IntStepper : BuffPanel
    {
        readonly int _min, _max;
        readonly Label _value;
        public int Value { get; private set; }
        public IntStepper(int value, int min, int max)
        {
            _min = min; _max = max;
            Value = value < min ? min : (value > max ? max : value);
            Size = new Size(120, 30); BackColor = Theme.Card;
            var minus = TinyBtn("−", 0); minus.Click += (s, e) => SetValue(Value - Step());
            _value = new Label
            {
                Text = Value.ToString(), Location = new Point(30, 4), Size = new Size(58, 22),
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.Accent,
                BackColor = Color.FromArgb(32, 35, 42), Font = new Font("Consolas", 10.5f, FontStyle.Bold)
            };
            var plus = TinyBtn("+", 92); plus.Click += (s, e) => SetValue(Value + Step());
            Controls.Add(minus); Controls.Add(_value); Controls.Add(plus);
        }
        int Step()
        {
            if (_max - _min > 1000) return 80;
            if (_max - _min > 100) return 5;
            return 1;
        }
        public void SetValue(int v)
        {
            if (v < _min) v = _min; if (v > _max) v = _max;
            Value = v; _value.Text = Value.ToString();
        }
        static Button TinyBtn(string t, int x)
        {
            var b = new Button
            {
                Text = t, Location = new Point(x, 2), Size = new Size(26, 24), FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(38, 42, 50), ForeColor = Theme.Text,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Theme.CardBorder;
            return b;
        }
    }

    sealed class FloatStepper : BuffPanel
    {
        readonly float _min, _max, _step;
        readonly Label _value;
        public float Value { get; private set; }
        public FloatStepper(float value, float min, float max, float step)
        {
            _min = min; _max = max; _step = step;
            Value = value < min ? min : (value > max ? max : value);
            Size = new Size(130, 30); BackColor = Theme.Card;
            var minus = TinyBtn("−", 0); minus.Click += (s, e) => SetValue(Value - _step);
            _value = new Label
            {
                Text = Program.Fmt(Value), Location = new Point(30, 4), Size = new Size(68, 22),
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.Accent,
                BackColor = Color.FromArgb(32, 35, 42), Font = new Font("Consolas", 10f, FontStyle.Bold)
            };
            var plus = TinyBtn("+", 102); plus.Click += (s, e) => SetValue(Value + _step);
            Controls.Add(minus); Controls.Add(_value); Controls.Add(plus);
        }
        public void SetValue(float v)
        {
            if (v < _min) v = _min; if (v > _max) v = _max;
            Value = (float)Math.Round(v, 3);
            _value.Text = Program.Fmt(Value);
        }
        static Button TinyBtn(string t, int x)
        {
            var b = new Button
            {
                Text = t, Location = new Point(x, 2), Size = new Size(26, 24), FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(38, 42, 50), ForeColor = Theme.Text,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Theme.CardBorder;
            return b;
        }
    }
}
