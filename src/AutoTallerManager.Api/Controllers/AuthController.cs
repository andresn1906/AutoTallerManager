using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var token = await _authService.LoginAsync(loginDto.Correo, loginDto.Password);
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                var result = await _authService.RegisterAsync(
                    registerDto.Nombre, 
                    registerDto.Correo, 
                    registerDto.Password, 
                    registerDto.Rol);
                
                if (result)
                    return Ok(new { Message = "Usuario registrado exitosamente" });
                else
                    return BadRequest(new { Message = "Error al registrar usuario" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}