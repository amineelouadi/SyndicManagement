using Microsoft.EntityFrameworkCore;
using SyndicManagement.Charges;
using SyndicManagement.Dashboard;
using SyndicManagement.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Dashboards
{
    public class DashboardService : IDashboardService
    {
        private readonly SyndicManagementDbContext _context;

        public DashboardService(SyndicManagementDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardDataAsync()
        {
            var dashboard = new DashboardDto();

            // Statistiques générales
            dashboard.TotalImmeubles = await _context.Immeubles.CountAsync();
            dashboard.TotalAppartements = await _context.Appartements.CountAsync();
            dashboard.TotalCoproprietaires = await _context.Coproprietaires.CountAsync();

            // Charges de l'année en cours
            var currentYear = DateTime.UtcNow.Year;
            var chargesAnnee = await _context.Charges
                .Where(c => c.DateCharge.Year == currentYear)
                .Include(c => c.ChargeRepartitions)
                .ToListAsync();

            dashboard.TotalChargesAnnee = chargesAnnee.Sum(c => c.Montant);
            dashboard.TotalChargesPayees = chargesAnnee
                .SelectMany(c => c.ChargeRepartitions)
                .Sum(r => r.MontantPaye);
            dashboard.TotalChargesImpayees = dashboard.TotalChargesAnnee - dashboard.TotalChargesPayees;
            dashboard.TauxRecouvrement = dashboard.TotalChargesAnnee > 0
                ? (dashboard.TotalChargesPayees / dashboard.TotalChargesAnnee) * 100
                : 0;

            // Répartition par type de charge
            dashboard.ChargesParType = chargesAnnee
                .GroupBy(c => c.Type)
                .Select(g => new ChargeParTypeDto
                {
                    Type = g.Key.ToString(),
                    Montant = g.Sum(c => c.Montant),
                    Pourcentage = dashboard.TotalChargesAnnee > 0
                        ? (g.Sum(c => c.Montant) / dashboard.TotalChargesAnnee) * 100
                        : 0
                })
                .OrderByDescending(c => c.Montant)
                .ToList();

            // Evolution mensuelle des charges
            dashboard.EvolutionCharges = chargesAnnee
                .GroupBy(c => new { c.DateCharge.Year, c.DateCharge.Month })
                .Select(g => new ChargeEvolutionDto
                {
                    Mois = $"{g.Key.Month:00}/{g.Key.Year}",
                    MontantTotal = g.Sum(c => c.Montant),
                    MontantPaye = g.SelectMany(c => c.ChargeRepartitions).Sum(r => r.MontantPaye)
                })
                .OrderBy(e => e.Mois)
                .ToList();

            // Top 5 des impayés
            var impayes = await _context.ChargeRepartitions
                .Include(r => r.Coproprietaire)
                .Where(r => r.StatutPaiement != StatutPaiement.Paye)
                .GroupBy(r => new { r.CoproprietaireId, Nom = $"{r.Coproprietaire.Prenom} {r.Coproprietaire.Nom}" })
                .Select(g => new ImpayeDto
                {
                    Coproprietaire = g.Key.Nom,
                    MontantImpaye = g.Sum(r => r.MontantDu - r.MontantPaye),
                    NombreChargesImpayees = g.Count()
                })
                .OrderByDescending(i => i.MontantImpaye)
                .Take(5)
                .ToListAsync();

            dashboard.Top5Impayes = impayes;

            return dashboard;
        }
    }
}
