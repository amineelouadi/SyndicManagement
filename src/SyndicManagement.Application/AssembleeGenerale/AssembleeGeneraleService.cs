using SyndicManagement.AssembleeGenerales;
using SyndicManagement.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SyndicManagement.AssembleeGenerales
{
    public class AssembleeGeneraleService : IAssembleeGeneraleService
    {
        private readonly SyndicManagementDbContext _context;

        public AssembleeGeneraleService(SyndicManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AssembleeGenerale>> GetAllAsync()
        {
            return await _context.AssembleesGenerales
                .Include(ag => ag.Immeuble)
                .Include(ag => ag.Votes)
                .OrderByDescending(ag => ag.DateAssemblee)
                .ToListAsync();
        }

        public async Task<AssembleeGenerale?> GetByIdAsync(int id)
        {
            return await _context.AssembleesGenerales
                .Include(ag => ag.Immeuble)
                .Include(ag => ag.Votes)
                    .ThenInclude(v => v.Coproprietaire)
                .FirstOrDefaultAsync(ag => ag.Id == id);
        }

        public async Task<AssembleeGenerale> CreateAsync(AssembleeGenerale assemblee)
        {
            assemblee.DateCreation = DateTime.UtcNow;
            assemblee.Statut = StatutAssemblee.Planifiee;
            _context.AssembleesGenerales.Add(assemblee);
            await _context.SaveChangesAsync();
            return assemblee;
        }

        public async Task<AssembleeGenerale?> UpdateAsync(int id, AssembleeGenerale assemblee)
        {
            var existingAssemblee = await _context.AssembleesGenerales.FindAsync(id);
            if (existingAssemblee == null)
                return null;

            existingAssemblee.Titre = assemblee.Titre;
            existingAssemblee.Type = assemblee.Type;
            existingAssemblee.DateAssemblee = assemblee.DateAssemblee;
            existingAssemblee.Lieu = assemblee.Lieu;
            existingAssemblee.OrdreJour = assemblee.OrdreJour;
            existingAssemblee.ProcesVerbal = assemblee.ProcesVerbal;
            existingAssemblee.DateModification = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingAssemblee;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var assemblee = await _context.AssembleesGenerales.FindAsync(id);
            if (assemblee == null)
                return false;

            _context.AssembleesGenerales.Remove(assemblee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddVoteAsync(int assembleeId, Votes vote)
        {
            var assemblee = await _context.AssembleesGenerales.FindAsync(assembleeId);
            if (assemblee == null)
                return false;

            vote.AssembleeGeneraleId = assembleeId;
            vote.DateVote = DateTime.UtcNow;
            _context.Votes.Add(vote);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Votes>> GetVotesAsync(int assembleeId)
        {
            return await _context.Votes
                .Include(v => v.Coproprietaire)
                .Where(v => v.AssembleeGeneraleId == assembleeId)
                .ToListAsync();
        }

        public async Task<bool> UpdateStatutAsync(int assembleeId, StatutAssemblee statut)
        {
            var assemblee = await _context.AssembleesGenerales.FindAsync(assembleeId);
            if (assemblee == null)
                return false;

            assemblee.Statut = statut;
            assemblee.DateModification = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
