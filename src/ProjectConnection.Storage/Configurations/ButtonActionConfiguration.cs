using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectConnection.Storage.Actions;
using ProjectConnection.Storage.Models;

namespace ProjectConnection.Storage.Configurations;

public sealed class ButtonActionConfiguration : IEntityTypeConfiguration<ButtonAction>
{
    public void Configure(EntityTypeBuilder<ButtonAction> builder)
    {
        builder.ToTable("ButtonActions");
        builder.HasKey(x => x.Id);
        
        builder.HasDiscriminator<string>("ActionType")
            .HasValue<InsertTextAction>("insert_text")
            .HasValue<NavigateAction>("navigate");
        
        builder.HasOne(action => action.Button)
            .WithMany(button => button.Actions)
            .HasForeignKey(action => action.ButtonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
