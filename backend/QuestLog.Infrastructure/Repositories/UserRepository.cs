using Microsoft.EntityFrameworkCore;
using QuestLog.Application.Interfaces;
using QuestLog.Domain.Entities;
using QuestLog.Infrastructure.Data;

namespace QuestLog.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly QuestLogDbContext _context;

    public UserRepository(QuestLogDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByDeviceIdAsync(string deviceId)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.DeviceId == deviceId);
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
}
