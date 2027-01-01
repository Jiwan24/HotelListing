using System.ComponentModel.DataAnnotations;

namespace HotelListing.Data;

public class Hotel
{

    public int Id { get; set; }
    [Required]
    public required string Name { get; set; }
    [Required]
    [MaxLength(100)]
    public string Address { get; set; } = string.Empty;
    [Range(1,5)]
    public double Rating { get; set; }
    [Required]
    public int CountryId { get; set; }
    public Country Country { get; set; }
}
