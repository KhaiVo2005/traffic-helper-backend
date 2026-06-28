using traffic_helper_backend.Models;

namespace traffic_helper_backend.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User> CreateAsync(User user);
        Task<bool> UserExistsAsync(string username);
    }
}
