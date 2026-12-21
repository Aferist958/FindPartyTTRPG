using Microsoft.AspNetCore.Identity;

namespace FindPartyTTRPG.Data.Entities;

public class User : IdentityUser<Guid>
{
    public Guid Id = Guid.NewGuid();
    
    public string Description { get; set; } = "";

    public List<Tag> Tags { get; set; } = [];
    
    public List<User> Friends { get; set; } = [];
    
    public List<RefreshToken> RefreshTokens { get; set; } = [];
}