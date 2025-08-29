using System.Collections.Generic;
using System.Threading.Tasks;

namespace SyndicManagement.Charges
{
    public interface IChargeService
    {
        Task<IEnumerable<Charge>> GetAllAsync();
        Task<Charge?> GetByIdAsync(int id);
        Task<Charge> CreateChargeAsync(Charge charge);
        Task<Charge?> UpdateAsync(int id, Charge charge);
        Task<bool> DeleteAsync(int id);
        Task<bool> RepartirChargeAsync(int chargeId);
        Task<bool> EnregistrerPaiementAsync(int chargeRepartitionId, decimal montant);
        Task<IEnumerable<ChargeRepartition>> GetRepartitionsAsync(int chargeId);
        Task<IEnumerable<Charge>> GetByImmeubleAsync(int immeubleId);
    }
}
