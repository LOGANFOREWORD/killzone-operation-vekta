// Killzone - Operation Vekta — entry point. Nessun PCSX2.
// Rebuild: launcher\build.bat
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Killzone1Remastered
{
    static class Program
    {
        // Alias stabili per UI / bat legacy (puntano a GamePaths dopo Resolve).
        public static string GameRoot { get { return GamePaths.GameRoot; } }
        public static string ExtendedDir { get { return GamePaths.ExtendedDir; } }
        public static string ClassicDir { get { return GamePaths.ClassicDir; } }
        public static string IsoUsa { get { return GamePaths.IsoUsa; } }

        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [STAThread]
        static int Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Loc.Init();
            GamePaths.Resolve();

            try
            {
                if (!Directory.Exists(GamePaths.ExtendedDir))
                    return Fail(Loc.T("err_no_extended", "Cartella PC-Extended mancante:\n") + GamePaths.ExtendedDir);

                string exePath = Path.Combine(GamePaths.ExtendedDir, GamePaths.ExeName);
                if (!File.Exists(exePath))
                    return Fail(Loc.T("err_no_exe", "Manca killzone.exe in PC-Extended.\n") + exePath);

                if (!File.Exists(GamePaths.IsoUsa))
                    return Fail(Loc.T("err_no_iso",
                        "ISO USA (SCUS-97402) mancante.\nUsa la tua copia legale.\nImposta KILLZONE_ISO, Paths.ISO nell'ini, oppure metti l'ISO in GameRoot\\ISO\\.\nAtteso:\n") + GamePaths.IsoUsa);

                Settings s = Settings.LoadDefaults();
                PrefsStore.Load(s, GamePaths.PrefsFile);
                PrefsStore.MergeIniIntoSettings(Path.Combine(GamePaths.ExtendedDir, GamePaths.IniName), s);

                bool direct = Util.HasArg(args, "play", "--play", "--direct");
                bool applyOnly = Util.HasArg(args, "--apply-only", "apply-only");
                if (Util.HasArg(args, "fsr3", "--fsr3")) s.Upscaler = "fsr3";
                if (Util.HasArg(args, "fsr1", "--fsr1")) s.Upscaler = "fsr1";
                if (Util.HasArg(args, "--ui-sharp", "ui-sharp")) s.ApplyUiSharpProfile();
                if (Util.HasArg(args, "--effects-full", "effects-full", "--balanced", "balanced", "--locked120", "locked120"))
                    s.ApplyEffectsFullProfile();
                if (Util.HasArg(args, "--effects-on", "effects-on"))
                {
                    s.Glow = true; s.LensBlur = true; s.NoiseFilter = true; s.MotionBlur = false;
                }
                if (Util.HasArg(args, "--mouse-linear", "mouse-linear"))
                    s.ApplyMouseLinearDefaults();

                string iniPath = Path.Combine(GamePaths.ExtendedDir, GamePaths.IniName);

                if (applyOnly)
                {
                    PrefsStore.Save(s, GamePaths.PrefsFile);
                    ApplyAll(iniPath, exePath, s);
                    IniWriter.VerifyWrote(iniPath, s);
                    Console.WriteLine("OK ini: Glow=" + (s.Glow ? 1 : 0) +
                        " FpsLimit=" + s.FpsLimit +
                        " MouseSens=" + Util.Fmt(s.MouseSensitivity) +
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
                        PrefsStore.Save(s, GamePaths.PrefsFile);
                        if (r == DialogResult.Ignore)
                        {
                            ApplyAll(iniPath, exePath, s);
                            IniWriter.VerifyWrote(iniPath, s);
                            MessageBox.Show(
                                Loc.T("msg_applied",
                                    "Profilo scritto su PC-Extended\\killzone.ini.\n") +
                                "Display: " + s.Width + "x" + s.Height + " " + s.WindowMode + "\n" +
                                "FpsLimit=" + s.FpsLimit + " VSync=" + (s.VSync ? 1 : 0) + "\n" +
                                "Glow=" + (s.Glow ? 1 : 0) + " Upscale=" + s.Upscale + " Upscaler=" + s.Upscaler + "\n" +
                                "MouseSens=" + Util.Fmt(s.MouseSensitivity) + " RawMouse=" + (s.RawMouse ? 1 : 0),
                                Loc.T("app_title", "Killzone - Operation Vekta"),
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return 0;
                        }
                    }
                }
                else
                {
                    PrefsStore.Save(s, GamePaths.PrefsFile);
                }

                ApplyAll(iniPath, exePath, s);
                IniWriter.VerifyWrote(iniPath, s);
                LaunchDirect(exePath);
                return 0;
            }
            catch (Exception ex)
            {
                return Fail(Loc.T("err_launcher", "Errore launcher:\n") + ex.Message);
            }
        }

        static void ApplyAll(string iniPath, string exePath, Settings s)
        {
            IniWriter.EnsureProfile(iniPath, s, GamePaths.IsoUsa);
            PreferHighPerformanceGpu(exePath);
            if (s.ClearVulkanCache)
                ClearVulkanCache();
        }

        static void ClearVulkanCache()
        {
            try
            {
                string cache = Path.Combine(GamePaths.ExtendedDir, "cache");
                foreach (string name in new[] { "vulkan_pipelines.bin", "vulkan_shaders.bin", "vulkan_shaders.idx" })
                {
                    string p = Path.Combine(cache, name);
                    if (File.Exists(p)) File.Delete(p);
                }
            }
            catch { }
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
            psi.WorkingDirectory = GamePaths.ExtendedDir;
            psi.UseShellExecute = false;
            psi.Arguments = "--no-launcher";
            psi.EnvironmentVariables["__NV_PRIME_RENDER_OFFLOAD"] = "1";
            psi.EnvironmentVariables["__GLX_VENDOR_LIBRARY_NAME"] = "nvidia";
            psi.EnvironmentVariables["CUDA_VISIBLE_DEVICES"] = "0";
            psi.EnvironmentVariables["SHIM_MCCOMPAT"] = "0x800000001";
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

        static int Fail(string message)
        {
            try
            {
                MessageBox.Show(message, Loc.T("app_title", "Killzone - Operation Vekta"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
                Console.Error.WriteLine(message);
            }
            return 1;
        }
    }
}
