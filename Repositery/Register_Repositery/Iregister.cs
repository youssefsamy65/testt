using UserApp.Models;

namespace WebApplication4.Repositery.Register_Repositery
{
    public interface Iregister
    {
        // ✅ Create
        Task<User> PostUserAsync(User user);

        // ✅ Read
        Task<User?> GetUserAsync(int id);
        Task<IEnumerable<User>> GetUsersAsync();

        // ✅ Update
        Task<User?> UpdateUserAsync(int id, User user);

        // ✅ Delete
        Task<bool> DeleteUserAsync(int id);
    }
}
