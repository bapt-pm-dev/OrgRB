using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using OrgRB.Data;

// Requires NuGet: UglyToad.PdfPig
using UglyToad.PdfPig;

namespace OrgRB.Services
{
    public static class PdfProcessor
    {
        private static readonly Regex DateRegex = new(@"\b(\d{1,2}[./-]\d{1,2}[./-]\d{2,4})\b");
        private static readonly Regex AmountRegex = new(@"[\(\-]?[\d\s]+[.,]\d{2}[\)]?");

        public static List<Transaction> ProcessPdf(string path)
        {
            var text = ExtractTextFromPdf(path);
            var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();

            var owner = DetectOwner(lines);

            var transactions = new List<Transaction>();

            foreach (var line in lines)
            {
                var dateMatch = DateRegex.Match(line);
                var amountMatch = AmountRegex.Match(line);
                if (dateMatch.Success && amountMatch.Success)
                {
                    if (!TryParseDate(dateMatch.Value, out var date)) continue;
                    if (!TryParseAmount(amountMatch.Value, out var amount)) continue;

                    // Description: part of line without date and amount
                    var desc = line;
                    desc = desc.Replace(dateMatch.Value, "");
                    desc = desc.Replace(amountMatch.Value, "");
                    desc = desc.Trim();

                    transactions.Add(new Transaction
                    {
                        Date = date,
                        Description = desc,
                        Amount = amount,
                        Owner = owner
                    });
                }
            }

            return transactions;
        }

        public static string ExtractTextFromPdf(string path)
        {
            using var doc = PdfDocument.Open(path);
            var all = new List<string>();
            foreach (var page in doc.GetPages())
            {
                all.Add(page.Text);
            }
            return string.Join("\n", all);
        }

        public static string DetectOwner(string[] lines)
        {
            // Cherche des mots clés dans les premières lignes
            var keywords = new[] { "personne1", "personne 1", "personne2", "personne 2", "compte joint", "compte- joint", "compte commun" };
            foreach (var l in lines.Take(50))
            {
                var low = l.ToLowerInvariant();
                foreach (var k in keywords)
                {
                    if (low.Contains(k))
                    {
                        if (k.Contains("personne1") || k.Contains("personne 1")) return "Personne1";
                        if (k.Contains("personne2") || k.Contains("personne 2")) return "Personne2";
                        return "Commun";
                    }
                }
            }

            return "Inconnu";
        }

        private static bool TryParseDate(string text, out DateTime dt)
        {
            text = text.Replace('.', '/').Replace('-', '/');
            var formats = new[] { "d/M/yyyy", "dd/MM/yyyy", "d/M/yy", "dd/MM/yy" };
            return DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
        }

        private static bool TryParseAmount(string text, out decimal amount)
        {
            amount = 0;
            var t = text.Trim();
            var negative = false;
            if (t.StartsWith("(") && t.EndsWith(")")) { negative = true; t = t.Substring(1, t.Length - 2); }
            if (t.StartsWith("-")) { negative = true; t = t.Substring(1); }

            t = t.Replace(" ", "").Replace("\u00A0", "");
            // Normalize decimal separator to '.'
            t = t.Replace(',', '.');
            if (decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
            {
                amount = negative ? -v : v;
                return true;
            }

            return false;
        }

        public static void ApplyKeywordsAndExport(IEnumerable<Transaction> transactions, string keywordsPath, string outputDir)
        {
            var dict = File.Exists(keywordsPath) ? KeywordLoader.LoadKeywords(keywordsPath) : new Dictionary<string, string[]>();

            // assign type by first matching keyword
            foreach (var t in transactions)
            {
                foreach (var kv in dict)
                {
                    foreach (var kw in kv.Value)
                    {
                        if (t.Description.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            t.Type = kv.Key;
                            break;
                        }
                    }
                    if (!string.IsNullOrEmpty(t.Type)) break;
                }
            }

            // Group by owner and export
            var groups = transactions.GroupBy(t => string.IsNullOrEmpty(t.Owner) ? "Inconnu" : t.Owner);
            foreach (var g in groups)
            {
                var fileName = Path.Combine(outputDir, g.Key + ".csv");
                using var w = new StreamWriter(fileName, false, System.Text.Encoding.UTF8);
                w.WriteLine("Type;Dépense;Revenu");
                foreach (var t in g.OrderBy(x => x.Date))
                {
                    var dep = t.Amount < 0 ? Math.Abs(t.Amount).ToString("N2", CultureInfo.GetCultureInfo("fr-FR")) : "";
                    var rev = t.Amount >= 0 ? t.Amount.ToString("N2", CultureInfo.GetCultureInfo("fr-FR")) : "";
                    w.WriteLine($"{EscapeCsv(t.Type)};{dep};{rev}");
                }
            }
        }

        private static string EscapeCsv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace(';', ',');
        }
    }
}
