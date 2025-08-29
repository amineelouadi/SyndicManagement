using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SyndicManagement.Charges;
using SyndicManagement.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyndicManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChargeController : ControllerBase
    {
        private readonly SyndicManagementDbContext _context;

        public ChargeController(SyndicManagementDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Charge>>> GetCharges()
        {
            return await _context.Charges
                .Include(c => c.Immeuble)
                .Include(c => c.ChargeRepartitions)
                .OrderByDescending(c => c.DateCharge)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Charge>> GetCharge(int id)
        {
            var charge = await _context.Charges
                .Include(c => c.Immeuble)
                .Include(c => c.ChargeRepartitions)
                    .ThenInclude(r => r.Coproprietaire)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (charge == null)
                return NotFound();

            return charge;
        }

        [HttpPost]
        public async Task<ActionResult<Charge>> CreateCharge(Charge charge)
        {
            charge.DateCreation = DateTime.UtcNow;
            charge.Statut = StatutCharge.EnAttente;

            _context.Charges.Add(charge);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCharge), new { id = charge.Id }, charge);
        }

        [HttpPost("{id}/repartir")]
        public async Task<IActionResult> RepartirCharge(int id)
        {
            var charge = await _context.Charges
                .Include(c => c.Immeuble)
                    .ThenInclude(i => i.Appartements)
                    .ThenInclude(a => a.Coproprietaire)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (charge == null)
                return NotFound();

            // Calculer et créer les répartitions
            var totalTantiemes = charge.Immeuble.Appartements
                .Where(a => a.CoproprietaireId.HasValue)
                .Sum(a => a.Tantiemes);

            if (totalTantiemes == 0)
                return BadRequest(new { message = "Aucun tantième défini pour les appartements" });

            foreach (var appartement in charge.Immeuble.Appartements.Where(a => a.CoproprietaireId.HasValue))
            {
                var montantDu = (charge.Montant * appartement.Tantiemes) / totalTantiemes;

                var repartition = new ChargeRepartition
                {
                    ChargeId = id,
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

            return Ok(new { message = "Charge répartie avec succès" });
        }

        [HttpPost("repartition/{id}/payer")]
        public async Task<IActionResult> PayerCharge(int id, [FromBody] decimal montant)
        {
            var repartition = await _context.ChargeRepartitions
                .Include(r => r.Charge)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (repartition == null)
                return NotFound();

            repartition.MontantPaye += montant;
            repartition.DatePaiement = DateTime.UtcNow;

            if (repartition.MontantPaye >= repartition.MontantDu)
            {
                repartition.StatutPaiement = StatutPaiement.Paye;
            }

            repartition.DateModification = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Paiement enregistré avec succès" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCharge(int id, Charge charge)
        {
            if (id != charge.Id)
                return BadRequest();

            charge.DateModification = DateTime.UtcNow;
            _context.Entry(charge).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Charges.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCharge(int id)
        {
            var charge = await _context.Charges.FindAsync(id);
            if (charge == null)
                return NotFound();

            _context.Charges.Remove(charge);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
