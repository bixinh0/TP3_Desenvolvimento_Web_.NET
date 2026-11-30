using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages
{
    public class DeletePropertyModel : PageModel
    {
        private readonly IPropertyService _propertyService;

        public DeletePropertyModel(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        public Property Property { get; private set; } = null!;

        [TempData]
        public string? Mensagem { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Property? property = await _propertyService.GetByIdAsync(id);
            if (property == null) return NotFound();

            Property = property;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            Property? property = await _propertyService.GetByIdAsync(id);
            if (property == null) return NotFound();

            await _propertyService.DeleteAsync(id);

            Mensagem = $"Propriedade \"{property.Name}\" excluída. O registro continua no banco, com a data de exclusão.";
            return RedirectToPage("/CityDetails", new { name = property.City.Name });
        }
    }
}