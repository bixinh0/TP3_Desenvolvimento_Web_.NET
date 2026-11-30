using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CityBreaks.Web.Models
{
    public class City
    {
        public int Id { get; set; }

        [Display(Name = "Cidade")]
        public string Name { get; set; } = string.Empty;

        public int CountryId { get; set; }

        [ValidateNever]
        public Country Country { get; set; } = null!;

        public List<Property> Properties { get; set; } = new();
    }
}