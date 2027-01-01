using HotelListing.DTOs.Hotel;

namespace HotelListing.DTOs.Country;

public record GetCountryDetailsDto(
    int Id,
    string Name,
    string ShortName,
    IList<GetHotelDto> Hotels
);
