// Killzone - Operation Vekta — prefs utente + merge da killzone.ini.
using System;
using System.IO;
using System.Text;

namespace Killzone1Remastered
{
    static class PrefsStore
    {
        public static void Load(Settings s, string prefsFile)
        {
            try
            {
                if (!File.Exists(prefsFile)) return;
                foreach (string line in File.ReadAllLines(prefsFile))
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

        public static void MergeIniIntoSettings(string iniPath, Settings s)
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

        public static void Save(Settings s, string prefsFile)
        {
            try
            {
                string prefsDir = Path.GetDirectoryName(prefsFile);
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
                sb.AppendLine("glow=" + Util.B(s.Glow));
                sb.AppendLine("lensblur=" + Util.B(s.LensBlur));
                sb.AppendLine("vsync=" + Util.B(s.VSync));
                sb.AppendLine("fpslimit=" + s.FpsLimit);
                sb.AppendLine("volume=" + s.MasterVolume);
                sb.AppendLine("upscalersharpening=" + s.UpscalerSharpening);
                sb.AppendLine("sharpen=" + s.Sharpen);
                sb.AppendLine("showfps=" + Util.B(s.ShowFps));
                sb.AppendLine("motionblur=" + Util.B(s.MotionBlur));
                sb.AppendLine("noisefilter=" + Util.B(s.NoiseFilter));
                sb.AppendLine("upscale=" + s.Upscale);
                sb.AppendLine("anisotropy=" + s.Anisotropy);
                sb.AppendLine("sharpscaling=" + Util.B(s.SharpScaling));
                sb.AppendLine("bilinear=" + Util.B(s.Bilinear));
                sb.AppendLine("fxaa=" + Util.B(s.Fxaa));
                sb.AppendLine("smaa=" + Util.B(s.Smaa));
                sb.AppendLine("texturereplacement=" + Util.B(s.TextureReplacement));
                sb.AppendLine("framepacing=" + Util.B(s.FramePacing));
                sb.AppendLine("threadedgraphics=" + s.ThreadedGraphics);
                sb.AppendLine("renderdistance=" + Util.Fmt(s.RenderDistance));
                sb.AppendLine("lodscale=" + Util.Fmt(s.LodScale));
                sb.AppendLine("fov=" + Util.Fmt(s.Fov));
                sb.AppendLine("weaponfov=" + Util.Fmt(s.WeaponFov));
                sb.AppendLine("mousesensitivity=" + Util.Fmt(s.MouseSensitivity));
                sb.AppendLine("mouseyawscale=" + Util.Fmt(s.MouseYawScale));
                sb.AppendLine("mousepitchscale=" + Util.Fmt(s.MousePitchScale));
                sb.AppendLine("rawmouse=" + Util.B(s.RawMouse));
                sb.AppendLine("inverty=" + Util.B(s.InvertY));
                sb.AppendLine("stickdeadzone=" + Util.Fmt(s.StickDeadzone));
                sb.AppendLine("stickrange=" + Util.Fmt(s.StickRange));
                sb.AppendLine("skipintro=" + Util.B(s.SkipIntro));
                sb.AppendLine("skiplogos=" + Util.B(s.SkipLogos));
                sb.AppendLine("fsr3inputmode=" + s.Fsr3InputMode);
                sb.AppendLine("clearvulkancache=" + Util.B(s.ClearVulkanCache));
                sb.AppendLine("showlauncher=0");
                File.WriteAllText(prefsFile, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }

        public static void ApplyPref(Settings s, string k, string v)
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
                case "glow": s.Glow = Util.IsTrue(v); break;
                case "lensblur": s.LensBlur = Util.IsTrue(v); break;
                case "vsync": s.VSync = Util.IsTrue(v); break;
                case "fpslimit": if (int.TryParse(v, out i)) s.FpsLimit = Util.Clamp(i, 0, 360); break;
                case "volume": if (int.TryParse(v, out i)) s.MasterVolume = Util.Clamp(i, 0, 100); break;
                case "upscalersharpening": case "sharpening":
                    if (int.TryParse(v, out i)) s.UpscalerSharpening = Util.Clamp(i, 0, 100); break;
                case "sharpen": if (int.TryParse(v, out i)) s.Sharpen = Util.Clamp(i, 0, 100); break;
                case "showfps": s.ShowFps = Util.IsTrue(v); break;
                case "motionblur": s.MotionBlur = Util.IsTrue(v); break;
                case "noisefilter": s.NoiseFilter = Util.IsTrue(v); break;
                case "upscale": if (int.TryParse(v, out i)) s.Upscale = Util.Clamp(i, 0, 8); break;
                case "anisotropy": if (int.TryParse(v, out i)) s.Anisotropy = Util.ClampAniso(i); break;
                case "sharpscaling": s.SharpScaling = Util.IsTrue(v); break;
                case "bilinear": s.Bilinear = Util.IsTrue(v); break;
                case "fxaa": s.Fxaa = Util.IsTrue(v); break;
                case "smaa": s.Smaa = Util.IsTrue(v); break;
                case "texturereplacement": s.TextureReplacement = Util.IsTrue(v); break;
                case "framepacing": s.FramePacing = Util.IsTrue(v); break;
                case "threadedgraphics": if (int.TryParse(v, out i)) s.ThreadedGraphics = Util.Clamp(i, -1, 1); break;
                case "renderdistance": if (Util.TryFloat(v, out f)) s.RenderDistance = Util.ClampF(f, 1f, 2f); break;
                case "lodscale": if (Util.TryFloat(v, out f)) s.LodScale = Util.ClampF(f, 1f, 4f); break;
                case "fov": case "fieldofview": if (Util.TryFloat(v, out f)) s.Fov = (f <= 0) ? 0 : Util.ClampF(f, 60f, 130f); break;
                case "weaponfov": case "weaponfieldofview": if (Util.TryFloat(v, out f)) s.WeaponFov = (f <= 0) ? 0 : Util.ClampF(f, 50f, 120f); break;
                case "mousesensitivity": case "mousesens": if (Util.TryFloat(v, out f)) s.MouseSensitivity = Util.ClampF(f, 0.05f, 20f); break;
                case "mouseyawscale": case "yawscale": if (Util.TryFloat(v, out f)) s.MouseYawScale = Util.ClampF(f, 0.05f, 5f); break;
                case "mousepitchscale": case "pitchscale": if (Util.TryFloat(v, out f)) s.MousePitchScale = Util.ClampF(f, 0.05f, 5f); break;
                case "rawmouse": s.RawMouse = Util.IsTrue(v); break;
                case "inverty": s.InvertY = Util.IsTrue(v); break;
                case "stickdeadzone": if (Util.TryFloat(v, out f)) s.StickDeadzone = Util.ClampF(f, 0f, 0.5f); break;
                case "stickrange": if (Util.TryFloat(v, out f)) s.StickRange = Util.ClampF(f, 0.5f, 2f); break;
                case "skipintro": s.SkipIntro = Util.IsTrue(v); break;
                case "skiplogos": s.SkipLogos = Util.IsTrue(v); break;
                case "width": if (int.TryParse(v, out i) && i >= 640) s.Width = i; break;
                case "height": if (int.TryParse(v, out i) && i >= 480) s.Height = i; break;
                case "clearvulkancache": s.ClearVulkanCache = Util.IsTrue(v); break;
                case "fsr3inputmode": s.Fsr3InputMode = (v == "experimental") ? "experimental" : "strict"; break;
            }
        }
    }
}
