using System.ComponentModel.DataAnnotations;

namespace HotelListing.Data;

public class Country
{
    public int CountryId { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    [MaxLength(5)]
    public string ShortName { get; set; } = string.Empty;
    public IList<Hotel> Hotels { get; set; } = [];
}
