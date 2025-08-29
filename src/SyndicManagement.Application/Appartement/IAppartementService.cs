using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SyndicManagement.Appartements
{
    public interface IAppartementService
    {
        Task<IEnumerable<Appartement>> GetAllAsync();
        Task<Appartement?> GetByIdAsync(int id);
        Task<Appartement> CreateAsync(Appartement appartement);
        Task<Appartement?> UpdateAsync(int id, Appartement appartement);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Appartement>> GetByImmeubleAsync(int immeubleId);
        Task<bool> AssignCoproprietaireAsync(int appartementId, int coproprietaireId);
    }
}
