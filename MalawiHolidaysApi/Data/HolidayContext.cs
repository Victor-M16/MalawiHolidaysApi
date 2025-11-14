using Microsoft.EntityFrameworkCore;
using MalawiHolidaysApi.Models;

namespace MalawiHolidaysApi.Data;

public class HolidayContext : DbContext
{
    public HolidayContext(DbContextOptions<HolidayContext> options) 
        : base(options)
    {
    }

    public DbSet<Holiday> Holidays => Set<Holiday>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Date);
            entity.Property(e => e.Type).HasConversion<string>();
        });

        // Seed permanent Malawian holidays for 2025
        modelBuilder.Entity<Holiday>().HasData(
            new Holiday
            {
                Id = 1,
                Date = new DateTime(2025, 1, 1),
                Name = "New Year's Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 1,
                RecurringDay = 1,
                Description = "First day of the Gregorian calendar year"
            },
            new Holiday
            {
                Id = 2,
                Date = new DateTime(2025, 1, 15),
                Name = "John Chilembwe Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 1,
                RecurringDay = 15,
                Description = "Commemorates Baptist minister and revolutionary John Chilembwe"
            },
            new Holiday
            {
                Id = 3,
                Date = new DateTime(2025, 3, 3),
                Name = "Martyrs' Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 3,
                RecurringDay = 3,
                Description = "Commemorates those who died in the struggle for independence"
            },
            new Holiday
            {
                Id = 4,
                Date = new DateTime(2025, 4, 18),
                Name = "Good Friday",
                Type = HolidayType.Permanent,
                IsRecurring = false,
                Description = "Christian holiday commemorating the crucifixion of Jesus"
            },
            new Holiday
            {
                Id = 5,
                Date = new DateTime(2025, 4, 21),
                Name = "Easter Monday",
                Type = HolidayType.Permanent,
                IsRecurring = false,
                Description = "Day after Easter Sunday"
            },
            new Holiday
            {
                Id = 6,
                Date = new DateTime(2025, 5, 1),
                Name = "Labour Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 5,
                RecurringDay = 1,
                Description = "International Workers' Day"
            },
            new Holiday
            {
                Id = 7,
                Date = new DateTime(2025, 5, 14),
                Name = "Kamuzu Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 5,
                RecurringDay = 14,
                Description = "Birthday of Malawi's first president, Hastings Kamuzu Banda"
            },
            new Holiday
            {
                Id = 8,
                Date = new DateTime(2025, 7, 6),
                Name = "Independence Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 7,
                RecurringDay = 6,
                Description = "Commemorates independence from British rule in 1964"
            },
            new Holiday
            {
                Id = 9,
                Date = new DateTime(2025, 10, 15),
                Name = "Mother's Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 10,
                RecurringDay = 15,
                Description = "Day honoring mothers and motherhood"
            },
            new Holiday
            {
                Id = 10,
                Date = new DateTime(2025, 12, 25),
                Name = "Christmas Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 12,
                RecurringDay = 25,
                Description = "Christian celebration of the birth of Jesus"
            },
            new Holiday
            {
                Id = 11,
                Date = new DateTime(2025, 12, 26),
                Name = "Boxing Day",
                Type = HolidayType.Permanent,
                IsRecurring = true,
                RecurringMonth = 12,
                RecurringDay = 26,
                Description = "Day after Christmas"
            }
        );
    }
}