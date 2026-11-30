using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages
{
    // Exercício 9: cadastro de propriedade ligada a uma cidade existente
    public class CreatePropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;

        public CreatePropertyModel(CityBreaksContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Property Property { get; set; } = new();

        // Opções do dropdown de cidades
        public SelectList Cities { get; private set; } = null!;

        [TempData]
        public string? Mensagem { get; set; }

        // cityId opcional: vem preenchido pelo botão "Nova propriedade" da página da cidade
        public async Task OnGetAsync(int? cityId)
        {
            if (cityId.HasValue)
            {
                Property.CityId = cityId.Value;
            }

            await CarregarCidadesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Campo que o formulário não deve controlar (proteção contra overposting)
            Property.Id = 0;
            Property.DeletedAt = null;

            string? nomeCidade = await _context.Cities
                .Where(c => c.Id == Property.CityId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();

            if (nomeCidade == null && Property.CityId > 0)
            {
                ModelState.AddModelError("Property.CityId", "Selecione uma cidade válida.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarCidadesAsync();
                return Page();
            }

            Property.Name = Property.Name.Trim();

            await _context.Properties.AddAsync(Property);
            await _context.SaveChangesAsync();          // INSERT INTO Properties ...

            Mensagem = $"Propriedade \"{Property.Name}\" cadastrada com sucesso.";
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