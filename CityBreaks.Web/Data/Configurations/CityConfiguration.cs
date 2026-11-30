using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("Cities");

            builder.Property(c => c.Name)
                .HasColumnName("CityName")
                .HasMaxLength(100)
                .IsRequired();

            builder.HasOne(c => c.Country)
                .WithMany(c => c.Cities)
                .HasForeignKey(c => c.CountryId);

            builder.HasData(
                new { Id = 1, Name = "Rio de Janeiro", CountryId = 1 },
                new { Id = 2, Name = "Gramado", CountryId = 1 },
                new { Id = 3, Name = "Florianópolis", CountryId = 1 },
                new { Id = 4, Name = "Lisboa", CountryId = 2 },
                new { Id = 5, Name = "Porto", CountryId = 2 },
                new { Id = 6, Name = "Buenos Aires", CountryId = 3 }
            );
        }
    }
}