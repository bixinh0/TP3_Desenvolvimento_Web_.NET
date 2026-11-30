using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.ToTable("Properties");

            builder.Property(p => p.Name)
                .HasColumnName("PropertyName")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(p => p.PricePerNight)
                .HasColumnName("DailyRate")
                .HasPrecision(10, 2);

            builder.HasOne(p => p.City)
                .WithMany(c => c.Properties)
                .HasForeignKey(p => p.CityId);
            builder.HasData(
                new { Id = 1, Name = "Copacabana Palace", PricePerNight = 2450.00m, CityId = 1 },
                new { Id = 2, Name = "Pousada Santa Teresa", PricePerNight = 380.00m, CityId = 1 },
                new { Id = 3, Name = "Chalé Vale dos Pinheiros", PricePerNight = 690.00m, CityId = 2 },
                new { Id = 4, Name = "Hotel Serra Azul", PricePerNight = 520.00m, CityId = 2 },
                new { Id = 5, Name = "Pousada Lagoa da Conceição", PricePerNight = 410.00m, CityId = 3 },
                new { Id = 6, Name = "Apartamento Alfama", PricePerNight = 450.00m, CityId = 4 },
                new { Id = 7, Name = "Hotel Baixa Lisboa", PricePerNight = 610.00m, CityId = 4 },
                new { Id = 8, Name = "Casa da Ribeira", PricePerNight = 395.00m, CityId = 5 },
                new { Id = 9, Name = "Loft Palermo Soho", PricePerNight = 320.00m, CityId = 6 },
                new { Id = 10, Name = "Hotel San Telmo", PricePerNight = 275.00m, CityId = 6 }
             );
        }
    }
}