using HotelListing.DTOs.Country;

namespace HotelListing.Contract
{
    public interface ICountriesService
    {
        Task<bool> CountryExistsAsync(string name);
        Task<bool> CountryExistsAsync(int id);
        Task<GetCountryDto?> CreateCountryAsync(CreateCountryDto countryDto);
        Task DeleteCountryAsync(int id);
        Task<IEnumerable<GetCountryDto>> GetAllCountriesAsync();
        Task<GetCountryDetailsDto?> GetCountryByIdAsync(int countryId);
        Task UpdateCountryAsync(int id, UpdateCountryDto updateDto);
    }
}
