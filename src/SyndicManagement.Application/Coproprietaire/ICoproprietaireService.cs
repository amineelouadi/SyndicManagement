using SyndicManagement.Appartements;
using SyndicManagement.Charges;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Coproprietaires
{
    public interface ICoproprietaireService
    {
        Task<IEnumerable<Coproprietaire>> GetAllAsync();
        Task<Coproprietaire?> GetByIdAsync(int id);
        Task<Coproprietaire> CreateAsync(Coproprietaire coproprietaire);
        Task<Coproprietaire?> UpdateAsync(int id, Coproprietaire coproprietaire);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Appartement>> GetAppartementsAsync(int coproprietaireId);
        Task<IEnumerable<ChargeRepartition>> GetChargesAsync(int coproprietaireId);
        Task<decimal> GetTotalImpayeAsync(int coproprietaireId);
    }
}
