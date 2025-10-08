using AutoTallerManager.Application.Interfaces.Repositories;
using AutoTallerManager.Application.Interfaces.IServices;
using AutoTallerManager.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace AutoTallerManager.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().GetAllAsync();
            var user = usuario.FirstOrDefault(u => u.Correo == email);
            
            if (user == null)
                throw new Exception("Usuario no encontrado");

            // En una aplicación real, aquí verificarías el hash de la contraseña
            if (user.PasswordHash != HashPassword(password))
                throw new Exception("Contraseña incorrecta");

            // En una aplicación real, aquí generarías un JWT token
            return "token_simulado_" + user.Id;
        }

        public async Task<bool> RegisterAsync(string nombre, string email, string password, string rol)
        {
            var usuario = new Usuario
            {
                Nombre = nombre,
                Correo = email,
                PasswordHash = HashPassword(password),
                Rol = rol
            };

            await _unitOfWork.Repository<Usuario>().AddAsync(usuario);
            await _unitOfWork.CommitAsync();
            
            return true;
        }

        private string HashPassword(string password)
        {
            // En una aplicación real, usa BCrypt o similar
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }
    }
}