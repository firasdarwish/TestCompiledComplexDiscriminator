using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestCompiledComplexDiscriminator.Models;

namespace TestCompiledComplexDiscriminator.Database;

internal sealed class UserTypeConfig : IEntityTypeConfiguration<BaseUser>,
    IEntityTypeConfiguration<NormalUser>, IEntityTypeConfiguration<AdminUser>
{
    public void Configure(EntityTypeBuilder<BaseUser> builder)
    {
        builder.ToTable("Users");

        builder.Property(p => p.UserType)
            .HasConversion(s => s.Name, s => UserType.FromName(s, true))
            .HasMaxLength(20);

        builder.HasDiscriminator(p => p.UserType)
            .HasValue<NormalUser>(UserType.Normal)
            .HasValue<AdminUser>(UserType.Admin)
            .IsComplete();
    }

    public void Configure(EntityTypeBuilder<NormalUser> builder)
    {
        builder.HasBaseType<BaseUser>();
    }

    public void Configure(EntityTypeBuilder<AdminUser> builder)
    {
        builder.HasBaseType<BaseUser>();
    }
}