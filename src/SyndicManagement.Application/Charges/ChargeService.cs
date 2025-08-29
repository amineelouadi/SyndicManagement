using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SyndicManagement.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace SyndicManagement.Charges
{
    public class ChargeService : IChargeService
    {
        private readonly SyndicManagementDbContext _context;

        public ChargeService(SyndicManagementDbContext context)
        {
            _context = context;
        }

        public async Task<Charge> CreateChargeAsync(Charge charge)
        {
            charge.DateCreation = DateTime.UtcNow;
            charge.Statut = StatutCharge.EnAttente;
            
            _context.Charges.Add(charge);
            await _context.SaveChangesAsync();
            
            return charge;
        }

        public async Task<bool> RepartirChargeAsync(int chargeId)
        {
            var charge = await _context.Charges
                .Include(c => c.Immeuble)
                    .ThenInclude(i => i.Appartements)
                    .ThenInclude(a => a.Coproprietaire)
                .FirstOrDefaultAsync(c => c.Id == chargeId);

            if (charge == null)
                return false;

            // Calculer le total des tantièmes
            var totalTantiemes = charge.Immeuble.Appartements
                .Where(a => a.CoproprietaireId.HasValue)
                .Sum(a => a.Tantiemes);

            if (totalTantiemes == 0)
                return false;

            // Répartir la charge entre les copropriétaires
            foreach (var appartement in charge.Immeuble.Appartements.Where(a => a.CoproprietaireId.HasValue))
            {
                var montantDu = (charge.Montant * appartement.Tantiemes) / totalTantiemes;
                
                var repartition = new ChargeRepartition
                {
                    ChargeId = chargeId,
                    CoproprietaireId = appartement.CoproprietaireId!.Value,
                    MontantDu = montantDu,
                    MontantPaye = 0,
                    StatutPaiement = StatutPaiement.EnAttente,
                    DateCreation = DateTime.UtcNow
                };
                
                _context.ChargeRepartitions.Add(repartition);
            }

            charge.Statut = StatutCharge.Repartie;
            charge.DateModification = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EnregistrerPaiementAsync(int chargeRepartitionId, decimal montant)
        {
            var repartition = await _context.ChargeRepartitions
                .Include(r => r.Charge)
                .FirstOrDefaultAsync(r => r.Id == chargeRepartitionId);

            if (repartition == null)
                return false;

            repartition.MontantPaye += montant;
            repartition.DatePaiement = DateTime.UtcNow;
            
            if (repartition.MontantPaye >= repartition.MontantDu)
            {
                repartition.StatutPaiement = StatutPaiement.Paye;
            }
            
            repartition.DateModification = DateTime.UtcNow;

            // Mettre à jour le statut de la charge si nécessaire
            await UpdateChargeStatutAsync(repartition.ChargeId);
            
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task UpdateChargeStatutAsync(int chargeId)
        {
            var charge = await _context.Charges
                .Include(c => c.ChargeRepartitions)
                .FirstOrDefaultAsync(c => c.Id == chargeId);

            if (charge == null) return;

            var totalDu = charge.ChargeRepartitions.Sum(r => r.MontantDu);
            var totalPaye = charge.ChargeRepartitions.Sum(r => r.MontantPaye);

            if (totalPaye >= totalDu)
            {
                charge.Statut = StatutCharge.Payee;
            }
            else if (totalPaye > 0)
            {
                charge.Statut = StatutCharge.PartiellementPayee;
            }

            charge.DateModification = DateTime.UtcNow;
        }

        public Task<IEnumerable<Charge>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Charge?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Charge?> UpdateAsync(int id, Charge charge)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ChargeRepartition>> GetRepartitionsAsync(int chargeId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Charge>> GetByImmeubleAsync(int immeubleId)
        {
            throw new NotImplementedException();
        }
    }
}
