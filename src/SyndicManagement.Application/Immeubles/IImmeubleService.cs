using SyndicManagement.Appartements;
using SyndicManagement.Charges;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SyndicManagement.Immeubles
{
    public interface IImmeubleService
    {
        Task<IEnumerable<Immeuble>> GetAllAsync();
        Task<Immeuble?> GetByIdAsync(int id);
        Task<Immeuble> CreateAsync(Immeuble immeuble);
        Task<Immeuble?> UpdateAsync(int id, Immeuble immeuble);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Appartement>> GetAppartementsAsync(int immeubleId);
        Task<IEnumerable<Charge>> GetChargesAsync(int immeubleId);
    }
}