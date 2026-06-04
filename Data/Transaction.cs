using System;

namespace OrgRB.Data
{
    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Owner { get; set; } = string.Empty; // Personne1, Personne2, Commun
        public string Type { get; set; } = string.Empty; // Catégorie via mots-clés
    }
}
