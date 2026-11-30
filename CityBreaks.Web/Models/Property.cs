using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CityBreaks.Web.Models
{
    public class Property
    {
        public int Id { get; set; }

        [Display(Name = "Nome da propriedade")]
        [Required(ErrorMessage = "Informe o nome da propriedade.")]
        [StringLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Preço por noite")]
        [Range(0.01, 100000, ErrorMessage = "O preço por noite deve estar entre R$ 0,01 e R$ 100.000,00.")]
        public decimal PricePerNight { get; set; }

        [Display(Name = "Cidade")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma cidade.")]
        public int CityId { get; set; }

        [ValidateNever]
        public City City { get; set; } = null!;

        public DateTime? DeletedAt { get; set; }
    }
}