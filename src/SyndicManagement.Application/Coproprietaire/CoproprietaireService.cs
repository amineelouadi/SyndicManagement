using Microsoft.EntityFrameworkCore;
using SyndicManagement.Appartements;
using SyndicManagement.Charges;
using SyndicManagement.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Coproprietaires
{
    public class CoproprietaireService : ICoproprietaireService
    {
        private readonly SyndicManagementDbContext _context;

        public CoproprietaireService(SyndicManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Coproprietaire>> GetAllAsync()
        {
            return await _context.Coproprietaires
                .Include(c => c.Appartements)
                .OrderBy(c => c.Nom)
                .ThenBy(c => c.Prenom)
                .ToListAsync();
        }

        public async Task<Coproprietaire?> GetByIdAsync(int id)
        {
            return await _context.Coproprietaires
                .Include(c => c.Appartements)
                    .ThenInclude(a => a.Immeuble)
                .Include(c => c.ChargeRepartitions)
                    .ThenInclude(cr => cr.Charge)
                .Include(c => c.Votes)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Coproprietaire> CreateAsync(Coproprietaire coproprietaire)
        {
            coproprietaire.DateCreation = DateTime.UtcNow;
            _context.Coproprietaires.Add(coproprietaire);
            await _context.SaveChangesAsync();
            return coproprietaire;
        }

        public async Task<Coproprietaire?> UpdateAsync(int id, Coproprietaire coproprietaire)
        {
            var existingCoproprietaire = await _context.Coproprietaires.FindAsync(id);
            if (existingCoproprietaire == null)
                return null;

            existingCoproprietaire.Nom = coproprietaire.Nom;
            existingCoproprietaire.Prenom = coproprietaire.Prenom;
            existingCoproprietaire.Email = coproprietaire.Email;
            existingCoproprietaire.Telephone = coproprietaire.Telephone;
            existingCoproprietaire.Adresse = coproprietaire.Adresse;
            existingCoproprietaire.CodePostal = coproprietaire.CodePostal;
            existingCoproprietaire.Ville = coproprietaire.Ville;
            existingCoproprietaire.EstProprietaireOccupant = coproprietaire.EstProprietaireOccupant;
            existingCoproprietaire.DateModification = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingCoproprietaire;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var coproprietaire = await _context.Coproprietaires.FindAsync(id);
            if (coproprietaire == null)
                return false;

            // Vérifier s'il a des appartements
            var hasAppartements = await _context.Appartements
                .AnyAsync(a => a.CoproprietaireId == id);

            if (hasAppartements)
                return false; // Ne pas supprimer si des appartements sont liés

            _context.Coproprietaires.Remove(coproprietaire);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Appartement>> GetAppartementsAsync(int coproprietaireId)
        {
            return await _context.Appartements
                .Include(a => a.Immeuble)
                .Where(a => a.CoproprietaireId == coproprietaireId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ChargeRepartition>> GetChargesAsync(int coproprietaireId)
        {
            return await _context.ChargeRepartitions
                .Include(cr => cr.Charge)
                    .ThenInclude(c => c.Immeuble)
                .Where(cr => cr.CoproprietaireId == coproprietaireId)
                .OrderByDescending(cr => cr.Charge.DateCharge)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalImpayeAsync(int coproprietaireId)
        {
            var repartitions = await _context.ChargeRepartitions
                .Where(cr => cr.CoproprietaireId == coproprietaireId &&
                             cr.StatutPaiement != StatutPaiement.Paye)
                .ToListAsync();

            return repartitions.Sum(cr => cr.MontantDu - cr.MontantPaye);
        }
    }
}
