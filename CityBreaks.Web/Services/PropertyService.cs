using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly CityBreaksContext _context;

        public PropertyService(CityBreaksContext context)
        {
            _context = context;
        }

        public async Task<Property?> GetByIdAsync(int id)
        {
            return await _context.Properties
                .AsNoTracking()
                .Include(p => p.City)
                    .ThenInclude(c => c.Country)
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
        }

        // Não apaga a linha: só marca a data (gera UPDATE, não DELETE)
        public async Task<bool> DeleteAsync(int id)
        {
            Property? property = await _context.Properties.FindAsync(id);

            if (property == null || property.DeletedAt != null)
            {
                return false;
            }

            property.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string? cityName, string? propertyName)
        {
            IQueryable<Property> query = _context.Properties
                .AsNoTracking()
                .Include(p => p.City)
                    .ThenInclude(c => c.Country)
                .Where(p => p.DeletedAt == null);

            if (minPrice.HasValue)
                query = query.Where(p => p.PricePerNight >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.PricePerNight <= maxPrice.Value);

            if (!string.IsNullOrWhiteSpace(cityName))
                query = query.Where(p => p.City.Name == cityName);

            if (!string.IsNullOrWhiteSpace(propertyName))
            {
                string termo = propertyName.Trim();
                query = query.Where(p => p.Name.Contains(termo));
            }

            // A consulta só vai ao banco aqui, com todos os filtros no WHERE
            return await query
                .OrderBy(p => p.PricePerNight)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }
    }
}