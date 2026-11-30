using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class FilterPropertiesModel : PageModel
    {
        private readonly IPropertyService _propertyService;
        private readonly CityBreaksContext _context;

        public FilterPropertiesModel(IPropertyService propertyService, CityBreaksContext context)
        {
            _propertyService = propertyService;
            _context = context;
        }

        [BindProperty(SupportsGet = true)] public decimal? MinPrice { get; set; }
        [BindProperty(SupportsGet = true)] public decimal? MaxPrice { get; set; }
        [BindProperty(SupportsGet = true)] public string? CityName { get; set; }
        [BindProperty(SupportsGet = true)] public string? PropertyName { get; set; }

        public List<Property> Results { get; private set; } = new();
        public List<string> CityNames { get; private set; } = new();
        public List<string> FiltrosAplicados { get; } = new();

        public async Task OnGetAsync()
        {
            CityNames = await _context.Cities
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => c.Name)
                .ToListAsync();

            if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice > MaxPrice)
            {
                ModelState.AddModelError(string.Empty, "O preço mínimo não pode ser maior que o preço máximo.");
                return;
            }

            if (MinPrice.HasValue) FiltrosAplicados.Add($"Preço mínimo: {MinPrice.Value:C}");
            if (MaxPrice.HasValue) FiltrosAplicados.Add($"Preço máximo: {MaxPrice.Value:C}");
            if (!string.IsNullOrWhiteSpace(CityName)) FiltrosAplicados.Add($"Cidade: {CityName}");
            if (!string.IsNullOrWhiteSpace(PropertyName)) FiltrosAplicados.Add($"Nome contém: \"{PropertyName.Trim()}\"");

            Results = await _propertyService.GetFilteredAsync(MinPrice, MaxPrice, CityName, PropertyName);
        }
    }
}