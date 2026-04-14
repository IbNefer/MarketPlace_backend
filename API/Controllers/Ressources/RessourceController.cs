using Application.Contracts.Ressources;
using Application.DTOs.Request.Ressources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers.Ressources
{
    [Route("api/[controller]")]
    [ApiController]
    public class RessourceController(IRessource ressourceService) : ControllerBase
    {
        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] RessourceFilterParameters filter)
        {
            var result = await ressourceService.GetAllResourcesPublicAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var resource = await ressourceService.GetResourceByIdAsync(id);
            if (resource == null) return NotFound(new { Message = "Recurso no encontrado" });
            return Ok(resource);
        }

        [Authorize(Roles = "Contributor")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RessourceCreateRequest request)
        {
            var result = await ressourceService.CreateResourceAsync(UserId, request);

            if (result == null)
                return BadRequest(new { Message = "No se pudo crear el recurso. Verifica la materia o el usuario." });

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await ressourceService.DeleteResourceAsync(id, UserId);

            if (!success)
                return Forbid(); 

            return NoContent();
        }
    }
}
