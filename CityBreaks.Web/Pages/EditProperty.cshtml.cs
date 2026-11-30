using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    public class EditPropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public EditPropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        // Sem [BindProperty]: quem escolhe os campos atualizados é o TryUpdateModelAsync
        public Property Property { get; private set; } = null!;

        public SelectList Cities { get; private set; } = null!;

        [TempData]
        public string? Mensagem { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Property? property = await _context.Properties.FindAsync(id);

            if (property == null || property.DeletedAt != null)
            {
                return NotFound();
            }

            Property = property;
            await CarregarCidadesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            Property? property = await _context.Properties.FindAsync(id);

            if (property == null || property.DeletedAt != null)
            {
                return NotFound();
            }

            // Copia do formulário SOMENTE estes 3 campos (o Id vem da rota)
            bool atualizou = await TryUpdateModelAsync(
                property,
                nameof(Property),
                p => p.Name,
                p => p.PricePerNight,
                p => p.CityId);

            if (!await _context.Cities.AnyAsync(c => c.Id == property.CityId))
            {
                ModelState.AddModelError("Property.CityId", "Selecione uma cidade válida.");
            }

            if (!atualizou || !ModelState.IsValid)
            {
                Property = property;
                await CarregarCidadesAsync();
                return Page();
            }

            property.Name = property.Name.Trim();
            await _context.SaveChangesAsync();

            string nomeCidade = await _context.Cities
                .Where(c => c.Id == property.CityId)
                .Select(c => c.Name)
                .FirstAsync();

            Mensagem = $"Propriedade \"{property.Name}\" atualizada com sucesso.";
            return RedirectToPage("/CityDetails", new { name = nomeCidade });
        }

        private async Task CarregarCidadesAsync()
        {
            var cidades = await _context.Cities
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            Cities = new SelectList(cidades, nameof(City.Id), nameof(City.Name), Property.CityId);
        }
    }
}