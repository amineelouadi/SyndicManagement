using SyndicManagement.Coproprietaires;
using SyndicManagement.Immeubles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Appartements
{
    public class Appartement
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public int Etage { get; set; }
        public decimal Surface { get; set; }
        public int NombrePieces { get; set; }
        public decimal Tantiemes { get; set; } // Quote-part dans les charges
        public string? Description { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }

        // Foreign Keys
        public int ImmeubleId { get; set; }
        public int? CoproprietaireId { get; set; }

        // Relations
        public virtual Immeuble Immeuble { get; set; } = null!;
        public virtual Coproprietaire? Coproprietaire { get; set; }
    }
}
