using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniRestaurantApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniRestaurantApp.Configurations;

public class DiningTableConfiguration : IEntityTypeConfiguration<DiningTable>
{
    public void Configure(EntityTypeBuilder<DiningTable> builder)
    {
        builder.ToTable(nameof(DiningTable));

        builder.HasKey(dt => dt.Id);

        builder.Property(dt=>dt.DiningTableNumber)
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("CK_DiningTable_Capacity", "\"Capacity\" >= 1"));

        builder.Property(dt=>dt.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(dt => new { dt.RestaurantId, dt.DiningTableNumber }).IsUnique();

        builder.HasOne(dt=>dt.Restaurant)
            .WithMany(r=>r.DiningTables)
            .HasForeignKey(dt=>dt.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
