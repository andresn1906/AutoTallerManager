namespace AutoTallerManager.Application.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<string> LoginAsync(string email, string password);
        Task<bool> RegisterAsync(string nombre, string email, string password, string rol);
    }
}