using Application.Contracts.Transactions;
using Application.DTOs.Request.Purchases;
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers.Transactions
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class TransactionsController(ITransaction _transactionService) : ControllerBase
    {
        [HttpPost("purchase")]
        public async Task<IActionResult> Purchase([FromBody] PurchaseRequestDTO request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();

            int buyerId = int.Parse(userIdClaim);

            try
            {
                var result = await _transactionService.ExecutePurchaseAsync(buyerId, request.ResourceId);

                if (result)
                    return Ok(new { Message = "Compra exitosa. El recurso ha sido añadido a tu biblioteca." });

                return BadRequest("No se pudo procesar la transacción.");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
