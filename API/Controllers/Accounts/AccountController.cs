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
    public class AccountController(IAccount accountService, IAuth authService) : ControllerBase
    {
        private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpGet("profile_info")]
        public async Task<ActionResult<UserResponseDTO>> GetProfile()
        {
            var profile = await accountService.GetProfileAsync(UserId);

            if (profile == null) return NotFound(new { Message = "Usuario no encontrado" });

            return Ok(profile);
        }

        [HttpPut("Password")] 
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO request)
        {
            var result = await authService.ChangePasswordAsync(UserId, request);

            return result
                ? Ok(new { Message = "Password updated successfully" })
                : BadRequest(new { Message = "Old password incorrect or data mismatch" });
        }

        [HttpPut("UpdateProfile")] 
        public async Task<IActionResult> UpdateProfile(UpdateUserDTO request)
        {
            var result = await accountService.UpdateProfileAsync(UserId, request);

            return result
                ? Ok(new { Message = "Perfil actualizado correctamente" })
                : BadRequest(new { Message = "No se pudo actualizar el perfil" });
        }

       

        [HttpGet("Wallet")]
        public async Task<ActionResult<WalletResponse>> GetWallet()
        {
            var wallet = await accountService.GetWalletDetailsAsync(UserId);

            if (wallet == null)
                return NotFound(new { Message = "Billetera no encontrada" });

            return Ok(wallet);
        }
    }
}
