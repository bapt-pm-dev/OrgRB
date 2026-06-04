using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OrgRB.Data;
using OrgRB.Services;

namespace OrgRB.Demo
{
    public static class DemoRunner
    {
        // Traitement d'un fichier texte demo (ligne par ligne) pour tester le parser
        public static void RunDemo()
        {
            var demoDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "demo");
            demoDir = Path.GetFullPath(demoDir);
            var txt = Path.Combine(demoDir, "releve_exemple.txt");
            var keywords = Path.Combine(demoDir, "mots_cles_exemple.csv");
            var outDir = demoDir;

            if (!File.Exists(txt))
            {
                Console.WriteLine("Fichier demo non trouvé: " + txt);
                return;
            }

            var lines = File.ReadAllLines(txt);
            // Simuler extraction: parser lignes
            var transactions = new List<Transaction>();
            foreach (var line in lines)
            {
                var txs = ParseLine(line);
                if (txs != null) transactions.Add(txs);
            }

            PdfProcessor.ApplyKeywordsAndExport(transactions, keywords, outDir);
            Console.WriteLine("Demo: CSV exportés dans " + outDir);
        }

        private static Transaction? ParseLine(string line)
        {
            // Format demo: date description amount
            var parts = line.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3) return null;
            if (!DateTime.TryParse(parts[0], out var date)) return null;
            // last token is amount
            var lastSpace = line.LastIndexOf(' ');
            var amountText = line.Substring(lastSpace + 1);
            if (!decimal.TryParse(amountText.Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var amount)) return null;
            var desc = line.Substring(parts[0].Length, lastSpace - parts[0].Length).Trim();
            return new Transaction { Date = date, Description = desc, Amount = amount, Owner = "Personne1" };
        }
    }
}
