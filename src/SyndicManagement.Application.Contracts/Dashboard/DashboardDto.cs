using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Dashboard
{
    public class DashboardDto
    {
        public int TotalImmeubles { get; set; }
        public int TotalAppartements { get; set; }
        public int TotalCoproprietaires { get; set; }
        public decimal TotalChargesAnnee { get; set; }
        public decimal TotalChargesPayees { get; set; }
        public decimal TotalChargesImpayees { get; set; }
        public decimal TauxRecouvrement { get; set; }
        public List<ChargeParTypeDto> ChargesParType { get; set; } = new();
        public List<ChargeEvolutionDto> EvolutionCharges { get; set; } = new();
        public List<ImpayeDto> Top5Impayes { get; set; } = new();
    }

    public class ChargeParTypeDto
    {
        public string Type { get; set; } = string.Empty;
        public decimal Montant { get; set; }
        public decimal Pourcentage { get; set; }
    }

    public class ChargeEvolutionDto
    {
        public string Mois { get; set; } = string.Empty;
        public decimal MontantTotal { get; set; }
        public decimal MontantPaye { get; set; }
    }

    public class ImpayeDto
    {
        public string Coproprietaire { get; set; } = string.Empty;
        public decimal MontantImpaye { get; set; }
        public int NombreChargesImpayees { get; set; }
    }
}
