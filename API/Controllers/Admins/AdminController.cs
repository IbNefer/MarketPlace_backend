using Application.Contracts.Account;
using Application.Contracts.Admin;
using Application.DTOs.Request.Admin;
using Application.DTOs.Request.Ressources;
using Application.DTOs.Request.Users;
using Application.DTOs.Request.Wallets;
using Application.DTOs.Response.Contributors;
using Application.DTOs.Response.Pagination;
using Application.DTOs.Response.SystemStats;
using Application.DTOs.Response.Transaction;
using Application.DTOs.Response.Users;
using Application.DTOs.Response.Wallets;
using Application.Services.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IAdminService adminService) : ControllerBase
    {
        [HttpGet("Stats")]
        public async Task<ActionResult<SystemStatsDTO>> GetStats()
        {
            var stats = await adminService.GetSystemStatsAsync();
            return Ok(stats);
        }

        [HttpGet("Transactions")]
        public async Task<ActionResult<IEnumerable<TransactionResponse>>> GetAllTransactions()
        {
            var transactions = await adminService.GetPlatformTransactionsAsync();
            return Ok(transactions);
        }


        [HttpGet("Users")]
        public async Task<ActionResult<PagedResponse<UserResponseDTO>>> GetAllUsers([FromQuery] PaginationParameter filter)
        {
            var response = await adminService.GetAllUsersAsync(filter);
            return Ok(response);
        }

        [HttpGet("Users/{id}")]
        public async Task<ActionResult<UserResponseDTO>> GetUserById(int id)
        {
            var user = await adminService.GetUserByIdAsync(id);
            if (user == null) return NotFound(new { Message = $"User with ID {id} not found." });
            return Ok(user);
        }

        [HttpPatch("Roles")]
        public async Task<ActionResult<UserResponseDTO>> ChangeRole([FromBody] ChangeUserRoleDTO request)
        {
            var updatedUser = await adminService.ChangeRoleAsync(request);
            if (updatedUser == null) return NotFound(new { Message = "Usuario o Rol no encontrado." });
            return Ok(updatedUser);
        }

        [HttpPut("UserStatus")]
        public async Task<ActionResult<UserResponseDTO>> UpdateUserStatus([FromBody] DesactivateUserDTO request)
        {
            var updatedUser = await adminService.DeactivateUserAsync(request);
            if (updatedUser == null) return NotFound(new { Message = "Usuario no encontrado." });
            return Ok(updatedUser);
        }

        [HttpDelete("Users/{id}")]
        public async Task<ActionResult> EliminateUser(int id)
        {
            var success = await adminService.EliminateUserAsync(id);
            if (!success) return NotFound(new { Message = "Usuario no encontrado" });
            return Ok(new { Message = "User eliminated successfully" });
        }

        [HttpGet("Contributors")]
        public async Task<ActionResult<IEnumerable<ContributorResponse>>> GetAllContributors()
        {
            var contributors = await adminService.GetAllContributorsAsync();
            return Ok(contributors);
        }

        [HttpGet("Contributors/{userId}")] 
        public async Task<ActionResult<ContributorResponse>> GetContributorById(int userId)
        {
            var contributor = await adminService.GetContributorByIdAsync(userId);
            if (contributor == null) return NotFound(new { Message = "Contribuyente no encontrado." });
            return Ok(contributor);
        }

        [HttpGet("Ressources_All")]
        public async Task<IActionResult> GetAll([FromQuery] RessourceFilterParameters filter)
        {
            var result = await adminService.GetAllResourcesForAdminAsync(filter);
            return Ok(result);
        }

        [HttpPatch("Resources/{id}/status")]
        public async Task<ActionResult> ModerateResource(int id, [FromQuery] int statusId)
        {
            var success = await adminService.ToggleResourceStatusAsync(id, statusId);

            if (!success)
                return NotFound(new { Message = "Recurso no encontrado o ID de estado inválido" });

            return Ok(new { Message = $"Estado del recurso actualizado a Disponible" });
        }

        [Authorize(Roles = "Admin")] 
        [HttpPost("wallet/deposit")]
        public async Task<IActionResult> DepositToUser([FromBody] AdminWalletActionRequest request)
        {
            var response = await adminService.ProcessTransactionAsync(request, "Deposit");
            return Ok(new { Message = "Depósito exitoso", Wallet = response });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("wallet/withdraw")]
        public async Task<IActionResult> WithdrawFromUser([FromBody] AdminWalletActionRequest request)
        {
            var response = await adminService.ProcessTransactionAsync(request, "Withdraw");
            return Ok(new { Message = "Retiro exitoso", Wallet = response });
        }
    }
}