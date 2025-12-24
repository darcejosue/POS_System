using POSSystem.Models;

namespace POSSystem.Services.Interfaces;

public interface IAuthenticationService
{
    Task<User?> LoginAsync(string username, string password);
    Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
    Task<User?> CreateUserAsync(string username, string password, string fullName, int roleId, string? email = null);
    Task<List<User>> GetAllUsersAsync();
    Task<bool> UpdateUserAsync(User user);
    Task<bool> DeleteUserAsync(int userId);
}
