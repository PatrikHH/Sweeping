using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sweeping.Domain.Entities;

namespace Sweeping.Infrastructure.Persistence.Configuration;

public class HouseholdMemberConfiguration : IEntityTypeConfiguration<HouseholdMember>
{
    public void Configure(EntityTypeBuilder<HouseholdMember> builder)
    {
        builder.HasKey(x => x.HouseholdMemberId);
        builder.HasIndex(x => x.UserId);
        builder.Property(x => x.HouseholdId).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Role).IsRequired();
        builder.Property(x => x.JoinedAt).IsRequired();
        builder.HasOne(x => x.Household).WithMany(x => x.Members).HasForeignKey(x => x.HouseholdId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new
        {
            x.HouseholdId,
            x.UserId
        }).IsUnique();
    }
}
