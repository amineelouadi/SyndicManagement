using SyndicManagement.Appartements;
using SyndicManagement.AssembleeGenerales;
using SyndicManagement.Charges;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Coproprietaires
{
    public class Coproprietaire
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string? Adresse { get; set; }
        public string? CodePostal { get; set; }
        public string? Ville { get; set; }
        public bool EstProprietaireOccupant { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }

        // Relations
        public virtual ICollection<Appartement> Appartements { get; set; } = new List<Appartement>();
        public virtual ICollection<ChargeRepartition> ChargeRepartitions { get; set; } = new List<ChargeRepartition>();
        public virtual ICollection<Votes> Votes { get; set; } = new List<Votes>();
    }
}
