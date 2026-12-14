using System.Security.Cryptography;
using EvenUp.Data;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace EvenUp.Web.Services;

public sealed record GroupSummary(int Id, string Name, string Currency, bool IsArchived);

public interface IGroupService
{
    Task<IReadOnlyList<GroupSummary>> ListAsync(string userId);
    Task CreateAsync(string userId, string name, string currency);
}

internal sealed class GroupService(IDbContextFactory<AppDbContext> dbFactory) : IGroupService
{
    public async Task<IReadOnlyList<GroupSummary>> ListAsync(string userId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Groups.AsNoTracking()
            .Where(group => group.Members.Any(member => member.UserId == userId && !member.IsRemoved))
            .OrderBy(group => group.Name).ThenBy(group => group.Id)
            .Select(group => new GroupSummary(group.Id, group.Name, group.Currency, group.IsArchived))
            .ToListAsync();
    }

    public async Task CreateAsync(string userId, string name, string currency)
    {
        name = name.Trim();
        if (name.Length is < 1 or > 50)
            throw new ArgumentException("Длина названия должна быть от 1 до 50 символов.", nameof(name));
        if (currency is not ("BYN" or "RUB" or "USD" or "EUR"))
            throw new ArgumentException("Выберите доступную валюту.", nameof(currency));

        await using var db = await dbFactory.CreateDbContextAsync();
        var displayName = await db.Users.Where(user => user.Id == userId)
            .Select(user => user.DisplayName).SingleAsync();
        var group = new Group
        {
            Name = name,
            Currency = currency,
            OwnerUserId = userId,
            InviteToken = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(16)),
            CreatedAt = DateTime.UtcNow
        };
        group.Members.Add(new Member { Name = displayName, UserId = userId, Order = 0 });
        db.Groups.Add(group);
        await db.SaveChangesAsync();
    }
}
