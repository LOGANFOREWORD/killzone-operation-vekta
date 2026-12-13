// Killzone - Operation Vekta — i18n IT/EN (source of truth: repo\locales\).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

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
            // 1) Accanto all'exe (deploy)
            yield return Path.Combine(baseDir, "locales", name);
            yield return Path.Combine(baseDir, name);
            // 2) Repo root locales/ rispetto a launcher\ o game root
            yield return Path.Combine(baseDir, "..", "locales", name);
            yield return Path.Combine(baseDir, "..", "..", "locales", name);
            yield return Path.Combine(baseDir, "..", "..", "..", "locales", name);
            // 3) Override esplicito (test / CI)
            string envLocales = Environment.GetEnvironmentVariable("KILLZONE_LOCALES");
            if (!string.IsNullOrWhiteSpace(envLocales))
                yield return Path.Combine(envLocales.Trim(), name);
        }

        public static string T(string key, string fallback)
        {
            string v;
            if (Map.TryGetValue(key, out v) && !string.IsNullOrEmpty(v)) return v;
            return fallback;
        }
    }
}