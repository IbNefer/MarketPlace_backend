using Application.Contracts.Account;
using Application.Contracts.Auth;
using Application.DTOs.Request.Account;
using Application.DTOs.Request.Users;
using Application.DTOs.Request.Wallets;
using Application.DTOs.Response.Users;
using Application.DTOs.Response.Wallets;
using Application.Services.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers.Account
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IAccount accountService) : ControllerBase
    {
        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet("profile_info")]
        public async Task<ActionResult<UserResponseDTO>> GetProfile()
        {
            var profile = await accountService.GetProfileAsync(UserId);
            if (profile == null) return NotFound(new { Message = "Usuario no encontrado" });

            return Ok(profile);
        }

        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDTO request)
        {
            try
            {
                var result = await accountService.UpdateProfileAsync(UserId, request);

                return result
                    ? Ok(new { Message = "Perfil actualizado correctamente" })
                    : BadRequest(new { Message = "No se pudo actualizar el perfil" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("Wallet")]
        public async Task<ActionResult<WalletResponse>> GetWallet()
        {
            var wallet = await accountService.GetWalletDetailsAsync(UserId);

            if (wallet == null)
                return NotFound(new { Message = "Billetera no encontrada" });

            return Ok(wallet);
        }

        [HttpPatch("UpdateAvatar")]
        public async Task<IActionResult> UpdateAvatar([FromBody] string avatarUrl)
        {
            var result = await accountService.UpdateAvatarUrlAsync(UserId, avatarUrl);
            return result ? Ok() : BadRequest();
        }
    }
}

