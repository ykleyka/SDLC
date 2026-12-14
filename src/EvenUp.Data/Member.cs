namespace EvenUp.Data;

public sealed class Member
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string? UserId { get; init; }
    public required string Name { get; init; }
    public int Order { get; init; }
    public bool IsRemoved { get; set; }
}
