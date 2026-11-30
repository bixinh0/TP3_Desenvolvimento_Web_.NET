using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.ToTable("Countries");

            builder.Property(c => c.CountryName)
                .HasColumnName("Name")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.CountryCode)
                .HasColumnName("ISOCode")
                .HasMaxLength(2)
                .IsFixedLength()
                .IsRequired();

            builder.HasData(
                new { Id = 1, CountryCode = "BR", CountryName = "Brasil" },
                new { Id = 2, CountryCode = "PT", CountryName = "Portugal" },
                new { Id = 3, CountryCode = "AR", CountryName = "Argentina" }
                );
        }
    }
}