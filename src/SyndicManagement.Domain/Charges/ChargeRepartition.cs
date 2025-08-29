using SyndicManagement.Coproprietaires;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Charges
{
    public enum StatutPaiement
    {
        EnAttente,
        Paye,
        Retard,
        Litige
    }

    public class ChargeRepartition
    {
        public int Id { get; set; }
        public decimal MontantDu { get; set; }
        public decimal MontantPaye { get; set; }
        public DateTime? DatePaiement { get; set; }
        public StatutPaiement StatutPaiement { get; set; }
        public string? Commentaire { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }

        // Foreign Keys
        public int ChargeId { get; set; }
        public int CoproprietaireId { get; set; }

        // Relations
        public virtual Charge Charge { get; set; } = null!;
        public virtual Coproprietaire Coproprietaire { get; set; } = null!;
    }
}
