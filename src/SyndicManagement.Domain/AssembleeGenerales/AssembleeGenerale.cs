using SyndicManagement.Immeubles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.AssembleeGenerales
{
    public enum TypeAssemblee
    {
        Ordinaire,
        Extraordinaire
    }

    public enum StatutAssemblee
    {
        Planifiee,
        EnCours,
        Terminee,
        Annulee
    }

    public class AssembleeGenerale
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public TypeAssemblee Type { get; set; }
        public DateTime DateAssemblee { get; set; }
        public string Lieu { get; set; } = string.Empty;
        public string OrdreJour { get; set; } = string.Empty;
        public StatutAssemblee Statut { get; set; }
        public string? ProcesVerbal { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime? DateModification { get; set; }

        // Foreign Keys
        public int ImmeubleId { get; set; }

        // Relations
        public virtual Immeuble Immeuble { get; set; } = null!;
        public virtual ICollection<Votes> Votes { get; set; } = new List<Votes>();
    }
}
