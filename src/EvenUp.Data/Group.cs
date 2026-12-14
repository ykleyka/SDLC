namespace EvenUp.Data;

public sealed class Group
{
    public int Id { get; set; }
    public required string Name { get; init; }
    public required string Currency { get; init; }
    public required string OwnerUserId { get; init; }
    public required string InviteToken { get; init; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; init; }
    public List<Member> Members { get; } = [];
}
