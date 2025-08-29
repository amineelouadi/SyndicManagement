using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyndicManagement.Appartements;
using SyndicManagement.Charges;
using SyndicManagement.Immeubles;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SyndicManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ImmeubleController : ControllerBase
    {
        private readonly IImmeubleService _immeubleService;

        public ImmeubleController(IImmeubleService immeubleService)
        {
            _immeubleService = immeubleService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Immeuble>>> GetImmeubles()
        {
            var immeubles = await _immeubleService.GetAllAsync();
            return Ok(immeubles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Immeuble>> GetImmeuble(int id)
        {
            var immeuble = await _immeubleService.GetByIdAsync(id);
            if (immeuble == null)
                return NotFound();

            return Ok(immeuble);
        }

        [HttpPost]
        public async Task<ActionResult<Immeuble>> CreateImmeuble([FromBody] Immeuble immeuble)
        {
            if (immeuble == null)
                return BadRequest("Immeuble cannot be null.");

            var createdImmeuble = await _immeubleService.CreateAsync(immeuble);
            return CreatedAtAction(nameof(GetImmeuble), new { id = createdImmeuble.Id }, createdImmeuble);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateImmeuble(int id, [FromBody] Immeuble immeuble)
        {
            if (immeuble == null || immeuble.Id != id)
                return BadRequest("Invalid immeuble data or ID mismatch.");

            var updatedImmeuble = await _immeubleService.UpdateAsync(id, immeuble);
            if (updatedImmeuble == null)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteImmeuble(int id)
        {
            var result = await _immeubleService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("{id}/appartements")]
        public async Task<ActionResult<IEnumerable<Appartement>>> GetImmeubleAppartements(int id)
        {
            var appartements = await _immeubleService.GetAppartementsAsync(id);
            return Ok(appartements);
        }

        [HttpGet("{id}/charges")]
        public async Task<ActionResult<IEnumerable<Charge>>> GetImmeubleCharges(int id)
        {
            var charges = await _immeubleService.GetChargesAsync(id);
            return Ok(charges);
        }
    }
}