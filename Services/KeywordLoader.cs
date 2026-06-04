using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OrgRB.Services
{
    public static class KeywordLoader
    {
        // Charge un CSV simple : Type;keywords (séparateur '|' entre mots clés)
        public static Dictionary<string, string[]> LoadKeywords(string path)
        {
            var dict = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(path)) return dict;

            foreach (var line in File.ReadAllLines(path))
            {
                var trim = line.Trim();
                if (string.IsNullOrEmpty(trim)) continue;
                if (trim.StartsWith("#")) continue;

                var parts = trim.Split(';');
                if (parts.Length < 2) continue;
                var type = parts[0].Trim();
                var keywords = parts[1].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).Where(s => s.Length>0).ToArray();
                if (keywords.Length == 0) continue;
                dict[type] = keywords;
            }

            return dict;
        }
    }
}
