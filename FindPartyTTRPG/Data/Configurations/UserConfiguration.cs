using FindPartyTTRPG.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FindPartyTTRPG.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.HasMany(u => u.Tags)
            .WithMany(u => u.Users);
        
        builder.HasMany(u => u.Friends)
            .WithMany()
            .UsingEntity(join => join.ToTable("UserFriends"));
        
    }
}