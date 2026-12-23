using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectConnection.Storage.Actions;

namespace ProjectConnection.Storage.Configurations;

public class NavigateActionConfiguration : IEntityTypeConfiguration<NavigateAction>
{
    public void Configure(EntityTypeBuilder<NavigateAction> builder)
    {
        builder.HasOne(x => x.TargetPage)
            .WithMany()
            .HasForeignKey(x => x.TargetPageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
