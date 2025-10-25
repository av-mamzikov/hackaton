using QuestLog.Application.DTOs;
using QuestLog.Application.Interfaces;
using QuestLog.Domain.Entities;

namespace QuestLog.Application.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserProfileDto?> GetUserProfileAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return null;

        return MapToDto(user);
    }

    public async Task<User> GetOrCreateUserByDeviceIdAsync(string deviceId)
    {
        var user = await _userRepository.GetByDeviceIdAsync(deviceId);
        if (user != null) return user;

        var newUser = new User
        {
            Id = Guid.NewGuid(),
            DeviceId = deviceId,
            XpTotal = 0,
            GoldTotal = 0,
            DailyStreak = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return await _userRepository.CreateAsync(newUser);
    }

    private static UserProfileDto MapToDto(User user)
    {
        return new UserProfileDto(
            user.Id,
            user.XpTotal,
            user.GoldTotal,
            user.DailyStreak,
            user.CurrentLevel,
            user.XpProgressInCurrentLevel,
            user.XpRequiredForNextLevel
        );
    }
}
