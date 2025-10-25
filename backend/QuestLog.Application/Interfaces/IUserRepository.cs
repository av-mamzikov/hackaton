using QuestLog.Domain.Entities;

namespace QuestLog.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByDeviceIdAsync(string deviceId);
    Task<User> CreateAsync(User user);
    Task UpdateAsync(User user);
}
