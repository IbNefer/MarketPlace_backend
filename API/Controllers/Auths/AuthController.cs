using Application.Contracts.Auth;
using Application.DTOs.Request.Account;
using Application.DTOs.Request.Users;
using Application.DTOs.Response.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuth authService) : ControllerBase
    {
        private int UserId => int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");

        [HttpPost("Register")]
        public async Task<ActionResult<UserResponseDTO>> Register(CreateUserDTO request)
        {
            var user = await authService.RegisterAsync(request);

            if (user is null)
                return BadRequest(new { Message = "Username or Email already exists." });

            return Ok(user);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<string>> Login(LoginRequestDTO request)
        {
            var token = await authService.LoginAsync(request);

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { Message = "Invalid Name/Email or Password." });
            }

            return Ok(new { Token = token });
        }

        [Authorize]
        [HttpPost("BecomeContributor")]
        public async Task<IActionResult> BecomeContributor()
        {
            var result = await authService.BecomeContributorAsync(UserId);

            if (!result)
                return BadRequest(new { Message = "No se pudo procesar el ascenso a Contribuidor." });

            return Ok(new { Message = "¡Felicidades! Ahora eres Contribuidor. Por favor, vuelve a iniciar sesión para actualizar tu Token." });
        }
    }
}
