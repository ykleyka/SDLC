using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EvenUp.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Member> Members => Set<Member>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<AppUser>().Property(user => user.DisplayName).HasMaxLength(30);

        var groups = builder.Entity<Group>();
        groups.Property(group => group.Name).HasMaxLength(50);
        groups.Property(group => group.Currency).HasMaxLength(3);
        groups.HasOne<AppUser>().WithMany().HasForeignKey(group => group.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);
        groups.HasIndex(group => group.InviteToken).IsUnique();
        groups.HasMany(group => group.Members).WithOne().HasForeignKey(member => member.GroupId);

        var members = builder.Entity<Member>();
        members.Property(member => member.Name).HasMaxLength(30);
        members.HasOne<AppUser>().WithMany().HasForeignKey(member => member.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        members.HasIndex(member => new { member.GroupId, member.Name }).IsUnique();
        members.HasIndex(member => new { member.GroupId, member.UserId }).IsUnique()
            .HasFilter("\"UserId\" IS NOT NULL");
    }
}
