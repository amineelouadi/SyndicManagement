using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyndicManagement.Appartements;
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
    public class AppartementController : ControllerBase
    {
        private readonly IAppartementService _appartementService;

        public AppartementController(IAppartementService appartementService)
        {
            _appartementService = appartementService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Appartement>>> GetAppartements()
        {
            var appartements = await _appartementService.GetAllAsync();
            return Ok(appartements);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Appartement>> GetAppartement(int id)
        {
            var appartement = await _appartementService.GetByIdAsync(id);
            if (appartement == null)
                return NotFound();

            return Ok(appartement);
        }

        [HttpGet("immeuble/{immeubleId}")]
        public async Task<ActionResult<IEnumerable<Appartement>>> GetByImmeuble(int immeubleId)
        {
            var appartements = await _appartementService.GetByImmeubleAsync(immeubleId);
            return Ok(appartements);
        }

        [HttpPost]
        public async Task<ActionResult<Appartement>> CreateAppartement(Appartement appartement)
        {
            var createdAppartement = await _appartementService.CreateAsync(appartement);
            return CreatedAtAction(nameof(GetAppartement), new { id = createdAppartement.Id }, createdAppartement);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppartement(int id, Appartement appartement)
        {
            var updatedAppartement = await _appartementService.UpdateAsync(id, appartement);
            if (updatedAppartement == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppartement(int id)
        {
            var result = await _appartementService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/assign-coproprietaire/{coproprietaireId}")]
        public async Task<IActionResult> AssignCoproprietaire(int id, int coproprietaireId)
        {
            var result = await _appartementService.AssignCoproprietaireAsync(id, coproprietaireId);
            if (!result)
                return BadRequest(new { message = "Impossible d'assigner le copropriétaire" });

            return Ok(new { message = "Copropriétaire assigné avec succès" });
        }
    }
}
