// Killzone - Operation Vekta — risoluzione path portabile (KILLZONE_ROOT / KILLZONE_ISO).
using System;
using System.IO;

namespace Killzone1Remastered
{
    /// <summary>
    /// Risolve GameRoot / PC-Extended / ISO senza hardcode di drive di macchina.
    /// Priorità root: KILLZONE_ROOT → walk da BaseDirectory cercando PC-Extended → parent dell'exe.
    /// Priorità ISO: KILLZONE_ISO → Paths.ISO in killzone.ini → scan GameRoot\ISO\ → path atteso di default.
    /// </summary>
    static class GamePaths
    {
        public const string ExeName = "killzone.exe";
        public const string IniName = "killzone.ini";
        public const string MarkerDir = "PC-Extended";

        public static string GameRoot { get; private set; }
        public static string ExtendedDir { get; private set; }
        public static string ClassicDir { get; private set; }
        public static string IsoUsa { get; private set; }
        public static string PrefsFile { get; private set; }

        /// <summary>Risolve i path. Se <paramref name="baseDirectoryOverride"/> è valorizzato (test/fixture), sostituisce BaseDirectory.</summary>
        public static void Resolve(string baseDirectoryOverride = null)
        {
            string baseDir = string.IsNullOrWhiteSpace(baseDirectoryOverride)
                ? AppDomain.CurrentDomain.BaseDirectory
                : Path.GetFullPath(baseDirectoryOverride);

            string envRoot = Environment.GetEnvironmentVariable("KILLZONE_ROOT");
            string root = null;
            if (!string.IsNullOrWhiteSpace(envRoot) && Directory.Exists(envRoot.Trim()))
                root = Path.GetFullPath(envRoot.Trim());

            if (root == null)
                root = FindRootByMarker(baseDir);

            // Nessun fallback G:\… nel tree pubblico: parent dell'exe / base di probe.
            if (root == null)
                root = Path.GetFullPath(Path.Combine(baseDir, ".."));

            GameRoot = root;
            ExtendedDir = Path.Combine(GameRoot, MarkerDir);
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

        /// <summary>Usato dai test: forza i path già risolti senza toccare l'ambiente.</summary>
        public static void SetForTests(string gameRoot, string isoPath, string prefsFile = null)
        {
            GameRoot = Path.GetFullPath(gameRoot);
            ExtendedDir = Path.Combine(GameRoot, MarkerDir);
            ClassicDir = Path.Combine(GameRoot, "PC");
            IsoUsa = string.IsNullOrEmpty(isoPath) ? null : Path.GetFullPath(isoPath);
            PrefsFile = prefsFile ?? Path.Combine(Path.GetTempPath(), "Killzone1Remastered-test-prefs.txt");
        }

        public static string FindRootByMarker(string startDir)
        {
            string probe = startDir;
            for (int i = 0; i < 8 && !string.IsNullOrEmpty(probe); i++)
            {
                if (Directory.Exists(Path.Combine(probe, MarkerDir)))
                    return Path.GetFullPath(probe);
                DirectoryInfo parent = Directory.GetParent(probe);
                probe = parent != null ? parent.FullName : null;
            }
            return null;
        }

        public static string TryReadIsoFromIni(string iniPath)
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

        public static string FindUsaIso(string root)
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
    }
}
