using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyndicManagement.Appartements;
using SyndicManagement.Charges;
using SyndicManagement.Coproprietaires;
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
    public class CoproprietaireController : ControllerBase
    {
        private readonly ICoproprietaireService _coproprietaireService;

        public CoproprietaireController(ICoproprietaireService coproprietaireService)
        {
            _coproprietaireService = coproprietaireService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Coproprietaire>>> GetCoproprietaires()
        {
            var coproprietaires = await _coproprietaireService.GetAllAsync();
            return Ok(coproprietaires);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Coproprietaire>> GetCoproprietaire(int id)
        {
            var coproprietaire = await _coproprietaireService.GetByIdAsync(id);
            if (coproprietaire == null)
                return NotFound();

            return Ok(coproprietaire);
        }

        [HttpPost]
        public async Task<ActionResult<Coproprietaire>> CreateCoproprietaire(Coproprietaire coproprietaire)
        {
            var createdCoproprietaire = await _coproprietaireService.CreateAsync(coproprietaire);
            return CreatedAtAction(nameof(GetCoproprietaire), new { id = createdCoproprietaire.Id }, createdCoproprietaire);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCoproprietaire(int id, Coproprietaire coproprietaire)
        {
            var updatedCoproprietaire = await _coproprietaireService.UpdateAsync(id, coproprietaire);
            if (updatedCoproprietaire == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoproprietaire(int id)
        {
            var result = await _coproprietaireService.DeleteAsync(id);
            if (!result)
                return BadRequest(new { message = "Impossible de supprimer ce copropriétaire (appartements liés)" });

            return NoContent();
        }

        [HttpGet("{id}/appartements")]
        public async Task<ActionResult<IEnumerable<Appartement>>> GetCoproprietaireAppartements(int id)
        {
            var appartements = await _coproprietaireService.GetAppartementsAsync(id);
            return Ok(appartements);
        }

        [HttpGet("{id}/charges")]
        public async Task<ActionResult<IEnumerable<ChargeRepartition>>> GetCoproprietaireCharges(int id)
        {
            var charges = await _coproprietaireService.GetChargesAsync(id);
            return Ok(charges);
        }
    }
}
