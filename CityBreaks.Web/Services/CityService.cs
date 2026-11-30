using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Services
{
    public class CityService : ICityService
    {
        // "NOCASE" só existe no SQLite. No SQL Server, a collation equivalente é esta:
        // CI = ignora maiúsculas/minúsculas, AI = ignora acentos.
        private const string CollationSemCaixaESemAcento = "Latin1_General_CI_AI";
        private readonly CityBreaksContext _context;

        public CityService(CityBreaksContext context)
        {
            _context = context;
        }

        public async Task<List<City>> GetAllAsync()
        {
            return await _context.Cities
                .AsNoTracking()
                .Include(c => c.Country)
                .Include(c => c.Properties
                    .Where(p => p.DeletedAt == null)
                    .OrderBy(p => p.Name))
                .OrderBy(c => c.Country.CountryName)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<City?> GetByNameAsync(string name)
        {
            return await _context.Cities
                .AsNoTracking()
                .Include(c => c.Country)
                .Include(c => c.Properties
                    .Where(p => p.DeletedAt == null)
                    .OrderBy(p => p.PricePerNight))
                .FirstOrDefaultAsync(c =>
                    EF.Functions.Collate(c.Name, CollationSemCaixaESemAcento) == name);
        }
    }
}