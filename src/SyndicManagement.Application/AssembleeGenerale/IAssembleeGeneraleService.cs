using SyndicManagement.AssembleeGenerales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.AssembleeGenerales
{
    public interface IAssembleeGeneraleService
    {
        Task<IEnumerable<AssembleeGenerale>> GetAllAsync();
        Task<AssembleeGenerale?> GetByIdAsync(int id);
        Task<AssembleeGenerale> CreateAsync(AssembleeGenerale assemblee);
        Task<AssembleeGenerale?> UpdateAsync(int id, AssembleeGenerale assemblee);
        Task<bool> DeleteAsync(int id);
        Task<bool> AddVoteAsync(int assembleeId, Votes vote);
        Task<IEnumerable<Votes>> GetVotesAsync(int assembleeId);
        Task<bool> UpdateStatutAsync(int assembleeId, StatutAssemblee statut);
    }
}
