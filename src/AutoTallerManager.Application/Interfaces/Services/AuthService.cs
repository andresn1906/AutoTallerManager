using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Application.Interfaces.Services;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AutoTallerManager.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        var usuario = (await _unitOfWork.UsuarioRepository.GetAsync(u => u.Email == loginDto.Email)).FirstOrDefault();
        
        if (usuario == null || !VerifyPassword(loginDto.Password, usuario.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        var token = GenerateJwtToken(usuario);
        
        return new LoginResponseDto
        {
            Token = token,
            Usuario = _mapper.Map<UsuarioDto>(usuario),
            Expira = DateTime.UtcNow.AddHours(2)
        };
    }

    public async Task<UsuarioDto> RegisterAsync(CreateUsuarioDto createDto)
    {
        var usuarioExistente = (await _unitOfWork.UsuarioRepository.GetAsync(u => u.Email == createDto.Email)).FirstOrDefault();
        if (usuarioExistente != null)
        {
            throw new InvalidOperationException("El usuario ya existe");
        }

        var usuario = _mapper.Map<Usuario>(createDto);
        usuario.PasswordHash = HashPassword(createDto.Password);
        
        if (!Enum.TryParse<RolUsuario>(createDto.Rol, out var rol))
        {
            rol = RolUsuario.Recepcionista;
        }
        usuario.Rol = rol;

        var usuarioCreado = await _unitOfWork.UsuarioRepository.AddAsync(usuario);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<UsuarioDto>(usuarioCreado);
    }

    private string GenerateJwtToken(Usuario usuario)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JWT:Issuer"],
            audience: _configuration["JWT:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string HashPassword(string password)
    {
        // En producción usar BCrypt o similar
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPassword(string password, string storedHash)
    {
        var hashedPassword = Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
        return storedHash == hashedPassword;
    }
}