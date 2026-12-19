namespace FindPartyTTRPG.Data.Entities;

public class Tag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public List<User> Users { get; set; } = [];
}