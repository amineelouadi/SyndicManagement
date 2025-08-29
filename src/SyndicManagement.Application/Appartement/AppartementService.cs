using Microsoft.EntityFrameworkCore;
using SyndicManagement.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Appartements
{
    public class AppartementService : IAppartementService
    {
        private readonly SyndicManagementDbContext _context;

        public AppartementService(SyndicManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appartement>> GetAllAsync()
        {
            return await _context.Appartements
                .Include(a => a.Immeuble)
                .Include(a => a.Coproprietaire)
                .OrderBy(a => a.Immeuble.Nom)
                .ThenBy(a => a.Numero)
                .ToListAsync();
        }

        public async Task<Appartement?> GetByIdAsync(int id)
        {
            return await _context.Appartements
                .Include(a => a.Immeuble)
                .Include(a => a.Coproprietaire)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Appartement> CreateAsync(Appartement appartement)
        {
            appartement.DateCreation = DateTime.UtcNow;
            _context.Appartements.Add(appartement);
            await _context.SaveChangesAsync();
            return appartement;
        }

        public async Task<Appartement?> UpdateAsync(int id, Appartement appartement)
        {
            var existingAppartement = await _context.Appartements.FindAsync(id);
            if (existingAppartement == null)
                return null;

            existingAppartement.Numero = appartement.Numero;
            existingAppartement.Etage = appartement.Etage;
            existingAppartement.Surface = appartement.Surface;
            existingAppartement.NombrePieces = appartement.NombrePieces;
            existingAppartement.Tantiemes = appartement.Tantiemes;
            existingAppartement.Description = appartement.Description;
            existingAppartement.DateModification = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingAppartement;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var appartement = await _context.Appartements.FindAsync(id);
            if (appartement == null)
                return false;

            _context.Appartements.Remove(appartement);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Appartement>> GetByImmeubleAsync(int immeubleId)
        {
            return await _context.Appartements
                .Include(a => a.Coproprietaire)
                .Where(a => a.ImmeubleId == immeubleId)
                .OrderBy(a => a.Etage)
                .ThenBy(a => a.Numero)
                .ToListAsync();
        }

        public async Task<bool> AssignCoproprietaireAsync(int appartementId, int coproprietaireId)
        {
            var appartement = await _context.Appartements.FindAsync(appartementId);
            if (appartement == null)
                return false;

            var coproprietaire = await _context.Coproprietaires.FindAsync(coproprietaireId);
            if (coproprietaire == null)
                return false;

            appartement.CoproprietaireId = coproprietaireId;
            appartement.DateModification = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
