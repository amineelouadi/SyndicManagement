using SyndicManagement.Immeubles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Charges
{
    public enum TypeCharge
    {
        Eau,
        Electricite,
        Chauffage,
        Ascenseur,
        Nettoyage,
        Entretien,
        Travaux,
        Assurance,
        Autre
    }

    public enum StatutCharge
    {
        EnAttente,
        Repartie,
        PartiellementPayee,
        Payee
    }

    public class Charge
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = string.Empty;
        public TypeCharge Type { get; set; }
        public decimal Montant { get; set; }
        public DateTime DateCharge { get; set; }
        public DateTime DateEcheance { get; set; }
        public StatutCharge Statut { get; set; }
        public string? Description { get; set; }
        public string? NumeroFacture { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }

        // Foreign Keys
        public int ImmeubleId { get; set; }

        // Relations
        public virtual Immeuble Immeuble { get; set; } = null!;
        public virtual ICollection<ChargeRepartition> ChargeRepartitions { get; set; } = new List<ChargeRepartition>();
    }
}
