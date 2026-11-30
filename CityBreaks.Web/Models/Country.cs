using System.ComponentModel.DataAnnotations;

namespace CityBreaks.Web.Models
{
    public class Country
    {
        public int Id { get; set; }

        [Display(Name = "Código")]
        public string CountryCode { get; set; } = string.Empty;

        [Display(Name = "País")]
        public string CountryName { get; set; } = string.Empty;

        public List<City> Cities { get; set; } = new();
    }
}