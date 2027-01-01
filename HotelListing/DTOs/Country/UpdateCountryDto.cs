using System.ComponentModel.DataAnnotations;

namespace HotelListing.DTOs.Country;

public class UpdateCountryDto : CreateCountryDto
{
    [Required]
    public int CountryId { get; set; }
}
