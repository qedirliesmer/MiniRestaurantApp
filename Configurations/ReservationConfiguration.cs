using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniRestaurantApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniRestaurantApp.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable(nameof(Reservation));

        builder.HasKey(rs=>rs.Id);

        builder.Property(rs=>rs.CustomerName)
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("CK_Reservation_GuestCount", "\"GuestCount\" > 1"));

        builder.Property(rs => rs.CreatedAt)
            .HasDefaultValueSql("timezone('utc', now())");

        builder.ToTable(t => t.HasCheckConstraint("CK_Reservation_ReservationDate", "\"ReservationDate\">=CURRENT_DATE"));

        builder.HasOne(rs=>rs.Restaurant)
            .WithMany(r=>r.Reservations)
            .HasForeignKey(rs=>rs.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rs => rs.DiningTable)
            .WithMany(dt => dt.Reservations)
            .HasForeignKey(rs => rs.DiningTableId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
