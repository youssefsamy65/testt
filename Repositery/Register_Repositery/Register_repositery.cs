using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using UserApp.Data;
using UserApp.Models;
namespace WebApplication4.Repositery.Register_Repositery
{
    public class Register_repositery : Iregister
    {
        private readonly AppDbContext _context;

        public Register_repositery(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Create
        public async Task<User> PostUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        // ✅ Read - Get by ID
        public async Task<User?> GetUserAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        // ✅ Read - Get all
        public async Task<IEnumerable<User>> GetUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        // ✅ Update
        public async Task<User?> UpdateUserAsync(int id, User user)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (existingUser != null)
            {
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                existingUser.Password = user.Password;

                await _context.SaveChangesAsync();
            }
            return existingUser;
        }

        // ✅ Delete
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
