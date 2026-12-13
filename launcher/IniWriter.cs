// Killzone - Operation Vekta — scrittura / verifica killzone.ini.
using System;
using System.IO;
using System.Text;

namespace Killzone1Remastered
{
    static class IniWriter
    {
        public static void EnsureProfile(string iniPath, Settings s, string isoPath)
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
                new KeyVal("Display", "VSync", Util.B(s.VSync)),
                new KeyVal("Display", "FpsLimit", s.FpsLimit.ToString()),
                new KeyVal("Display", "ShowFps", Util.B(s.ShowFps)),
                new KeyVal("Display", "FramePacing", Util.B(s.FramePacing)),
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
                new KeyVal("Graphics", "FXAA", Util.B(s.Fxaa)),
                new KeyVal("Graphics", "SMAA", Util.B(s.Smaa)),
                new KeyVal("Graphics", "SmaaThreshold", "0.2"),
                new KeyVal("Graphics", "TextureReplacement", Util.B(s.TextureReplacement)),
                new KeyVal("Graphics", "Bilinear", Util.B(s.Bilinear)),
                new KeyVal("Graphics", "SharpScaling", Util.B(s.SharpScaling)),
                new KeyVal("Graphics", "Sharpen", s.Sharpen.ToString()),
                new KeyVal("Graphics", "NoiseFilter", Util.B(s.NoiseFilter)),
                new KeyVal("Graphics", "MotionBlur", Util.B(s.MotionBlur)),
                new KeyVal("Graphics", "Glow", Util.B(s.Glow)),
                new KeyVal("Graphics", "LensBlur", Util.B(s.LensBlur)),
                new KeyVal("Graphics", "RenderDistance", Util.Fmt(s.RenderDistance)),
                new KeyVal("Graphics", "LodScale", Util.Fmt(s.LodScale)),
                new KeyVal("Graphics", "FieldOfView", Util.Fmt(s.Fov)),
                new KeyVal("Graphics", "WeaponFieldOfView", Util.Fmt(s.WeaponFov)),
                new KeyVal("Input", "MouseSensitivity", Util.Fmt(s.MouseSensitivity)),
                new KeyVal("Input", "MouseYawScale", Util.Fmt(s.MouseYawScale)),
                new KeyVal("Input", "MousePitchScale", Util.Fmt(s.MousePitchScale)),
                new KeyVal("Input", "InvertY", Util.B(s.InvertY)),
                new KeyVal("Input", "RawMouse", Util.B(s.RawMouse)),
                new KeyVal("Input", "AimMode", "Hold"),
                new KeyVal("Input", "SprintMode", "Hold"),
                new KeyVal("Input", "StickDeadzone", Util.Fmt(s.StickDeadzone)),
                new KeyVal("Input", "StickRange", Util.Fmt(s.StickRange)),
                new KeyVal("Audio", "MasterVolume", s.MasterVolume.ToString()),
                new KeyVal("Game", "SkipIntro", Util.B(s.SkipIntro)),
                new KeyVal("Game", "SkipLogos", Util.B(s.SkipLogos)),
                new KeyVal("Paths", "ISO", isoPath),
                new KeyVal("Launcher", "Show", "0"),
                new KeyVal("Testing", "UnlockAllLevels", "0"),
                new KeyVal("Testing", "SkipIntro", "0"),
                new KeyVal("Testing", "StartLevel", "0"),
                new KeyVal("Testing", "StartDifficulty", "0"),
                new KeyVal("Testing", "TestMemoryCard", "0"),
            };

            string text;
            if (!File.Exists(iniPath) || new FileInfo(iniPath).Length == 0)
                text = BuildDefaultIni(isoPath);
            else
            {
                text = File.ReadAllText(iniPath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(text))
                    text = BuildDefaultIni(isoPath);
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

        public static void VerifyWrote(string iniPath, Settings s)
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
            if (!ContainsKeyValue(t, "MouseSensitivity", Util.Fmt(s.MouseSensitivity)))
                throw new Exception("MouseSensitivity non scritto correttamente.");
            if (!ContainsKeyValue(t, "MouseYawScale", Util.Fmt(s.MouseYawScale)))
                throw new Exception("MouseYawScale non scritto correttamente.");
            if (!ContainsKeyValue(t, "MousePitchScale", Util.Fmt(s.MousePitchScale)))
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

        public static bool ContainsKeyValue(string text, string key, string value)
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

        public static string StripKey(string text, string section, string key)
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

        public static string BuildDefaultIni(string isoPath)
        {
            return
                "[Config]\r\nVersion=3\r\n\r\n" +
                "[Display]\r\nWindowMode=borderless\r\nWidth=2560\r\nHeight=1440\r\n" +
                "VSync=1\r\nFpsLimit=120\r\nShowFps=0\r\nFramePacing=0\r\nThreadedGraphics=-1\r\n\r\n" +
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
                "[Paths]\r\nISO=" + isoPath + "\r\n\r\n" +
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
    }
}
