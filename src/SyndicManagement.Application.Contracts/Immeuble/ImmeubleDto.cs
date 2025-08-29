using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Immeubles
{
    public class ImmeubleDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string CodePostal { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public int NombreEtages { get; set; }
        public DateTime DateConstruction { get; set; }
        public string? Description { get; set; }
        public int NombreAppartements { get; set; }
        public decimal TotalChargesEnCours { get; set; }
    }

    public class CreateImmeubleDto
    {
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string CodePostal { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public int NombreEtages { get; set; }
        public DateTime DateConstruction { get; set; }
        public string? Description { get; set; }
    }
}
