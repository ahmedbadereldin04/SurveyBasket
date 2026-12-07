namespace SurveyBasket.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.OwnsMany(p => p.RefreshTokens)
           .ToTable("RefreshTokens")
           .WithOwner()
           .HasForeignKey("UserId");

        builder.Property(p => p.FirstName)
            .HasMaxLength(100);
 
        builder.Property(p => p.LastName)
            .HasMaxLength(100);

        //Default Data

        builder.HasData(new ApplicationUser
        {
            Id = DefaultUsers.Admin.Id,
            FirstName = "Ahmed",
            LastName = "Badereldin",
            UserName = DefaultUsers.Admin.UserName,
            NormalizedUserName = DefaultUsers.Admin.UserName.ToUpper(),
            Email = DefaultUsers.Admin.Email,
            NormalizedEmail = DefaultUsers.Admin.Email.ToUpper(),
            SecurityStamp = DefaultUsers.Admin.SecurityStamp,
            ConcurrencyStamp = DefaultUsers.Admin.ConcurrencyStamp,
            EmailConfirmed = true,
            PasswordHash = DefaultUsers.Admin.PasswordHash
        });

    }
}
