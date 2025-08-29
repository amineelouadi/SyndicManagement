using Microsoft.EntityFrameworkCore;
using SyndicManagement.Appartements;
using SyndicManagement.Charges;
using SyndicManagement.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SyndicManagement.Immeubles
{
    public class ImmeubleService : IImmeubleService
    {
        private readonly SyndicManagementDbContext _context;

        public ImmeubleService(SyndicManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Immeuble>> GetAllAsync()
        {
            return await _context.Immeubles
                .Include(i => i.Appartements)
                .ThenInclude(a => a.Coproprietaire)
                .Include(i => i.Charges)
                .OrderBy(i => i.Nom)
                .ToListAsync();
        }

        public async Task<Immeuble?> GetByIdAsync(int id)
        {
            return await _context.Immeubles
                .Include(i => i.Appartements)
                    .ThenInclude(a => a.Coproprietaire)
                .Include(i => i.Charges)
                    .ThenInclude(c => c.ChargeRepartitions)
                .Include(i => i.AssembleesGenerales)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Immeuble> CreateAsync(Immeuble immeuble)
        {
            if (immeuble == null)
                throw new ArgumentNullException(nameof(immeuble));

            immeuble.DateCreation = DateTime.UtcNow;
            immeuble.DateModification = DateTime.UtcNow;

            _context.Immeubles.Add(immeuble);
            await _context.SaveChangesAsync();

            return immeuble;
        }

        public async Task<Immeuble?> UpdateAsync(int id, Immeuble immeuble)
        {
            if (immeuble == null || immeuble.Id != id)
                return null;

            var existingImmeuble = await _context.Immeubles.FindAsync(id);
            if (existingImmeuble == null)
                return null;

            // Mise à jour des champs
            _context.Entry(existingImmeuble).CurrentValues.SetValues(immeuble);
            existingImmeuble.DateModification = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingImmeuble;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var immeuble = await _context.Immeubles.FindAsync(id);
            if (immeuble == null)
                return false;

            _context.Immeubles.Remove(immeuble);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Appartement>> GetAppartementsAsync(int immeubleId)
        {
            return await _context.Appartements
                .Include(a => a.Coproprietaire)
                .Where(a => a.ImmeubleId == immeubleId)
                .OrderBy(a => a.Etage)
                .ThenBy(a => a.Numero)
                .ToListAsync();
        }

        public async Task<IEnumerable<Charge>> GetChargesAsync(int immeubleId)
        {
            return await _context.Charges
                .Include(c => c.ChargeRepartitions)
                .Where(c => c.ImmeubleId == immeubleId)
                .OrderByDescending(c => c.DateCharge)
                .ToListAsync();
        }
    }
}