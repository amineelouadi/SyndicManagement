using SyndicManagement.Appartements;
using SyndicManagement.AssembleeGenerales;
using SyndicManagement.Charges;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Immeubles
{
    public class Immeuble
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string CodePostal { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public int NombreEtages { get; set; }
        public DateTime DateConstruction { get; set; }
        public string? Description { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }

        // Relations
        public virtual ICollection<Appartement> Appartements { get; set; } = new List<Appartement>();
        public virtual ICollection<Charge> Charges { get; set; } = new List<Charge>();
        public virtual ICollection<AssembleeGenerale> AssembleesGenerales { get; set; } = new List<AssembleeGenerale>();
    }

}
