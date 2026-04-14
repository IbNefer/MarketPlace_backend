using Application.Contracts.Catalogo;
using Application.DTOs.Response.Trees;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController(ICatalogo catalogService) : ControllerBase
    {
        [HttpGet("Tree")]
        public async Task<ActionResult<IEnumerable<CategoryTreeDTO>>> GetTree()
        {
            var tree = await catalogService.GetCatalogTreeAsync();
            return Ok(tree);
        }
    }
}
