using SyndicManagement.Coproprietaires;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.AssembleeGenerales
{
    public enum TypeVote
    {
        Pour,
        Contre,
        Abstention
    }

    public class Votes
    {
        public int Id { get; set; }
        public string Sujet { get; set; } = string.Empty;
        public TypeVote Decision { get; set; }
        public string? Commentaire { get; set; }
        public DateTime DateVote { get; set; }

        // Foreign Keys
        public int AssembleeGeneraleId { get; set; }
        public int CoproprietaireId { get; set; }

        // Relations
        public virtual AssembleeGenerale AssembleeGenerale { get; set; } = null!;
        public virtual Coproprietaire Coproprietaire { get; set; } = null!;
    }
}
