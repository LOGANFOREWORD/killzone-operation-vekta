// Killzone - Operation Vekta — helper condivisi.
using System;
using System.Globalization;

namespace Killzone1Remastered
{
    static class Util
    {
        public static string B(bool v) { return v ? "1" : "0"; }

        public static string Fmt(float v)
        {
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }

        public static bool IsTrue(string v)
        {
            return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryFloat(string v, out float f)
        {
            return float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out f) ||
                   float.TryParse(v, NumberStyles.Float, CultureInfo.CurrentCulture, out f);
        }

        public static int Clamp(int v, int min, int max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        public static float ClampF(float v, float min, float max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        public static int ClampAniso(int v)
        {
            if (v <= 0) return 0;
            if (v <= 2) return 2;
            if (v <= 4) return 4;
            if (v <= 8) return 8;
            return 16;
        }

        public static bool HasArg(string[] args, params string[] names)
        {
            if (args == null) return false;
            foreach (string a in args)
                foreach (string n in names)
                    if (string.Equals(a, n, StringComparison.OrdinalIgnoreCase))
                        return true;
            return false;
        }
    }

    struct KeyVal
    {
        public string Section;
        public string Key;
        public string Value;
        public KeyVal(string s, string k, string v) { Section = s; Key = k; Value = v; }
    }
}
