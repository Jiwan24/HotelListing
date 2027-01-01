using HotelListing.Contract;
using HotelListing.Data;
using HotelListing.DTOs.Country;
using HotelListing.DTOs.Hotel;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Services;

public class CountriesService(HotelListingDbContext context) : ICountriesService
{
    public async Task<IEnumerable<GetCountryDto>> GetAllCountriesAsync()
    {
        var countries = await context.countries
           .Select(c => new GetCountryDto(
               c.CountryId,
               c.Name,
               c.ShortName
           ))
           .ToListAsync();

        return countries;
    }

    public async Task<GetCountryDetailsDto?> GetCountryByIdAsync(int Id)
    {
        var country = await context.countries
           .Where(q => q.CountryId == Id)
           .Select(c => new GetCountryDetailsDto(
               c.CountryId,
               c.Name,
               c.ShortName,
               c.Hotels.Select(h => new GetHotelDto(
                   h.Id,
                   h.Name,
                   h.Address,
                   h.Rating,
                   h.CountryId
               )).ToList()
           ))
           .FirstOrDefaultAsync();

        return country;
    }

    public async Task<GetCountryDto?> CreateCountryAsync(CreateCountryDto countryDto)
    {
        var country = new Country
        {
            Name = countryDto.Name,
            ShortName = countryDto.ShortName
        };

        context.countries.Add(country);
        await context.SaveChangesAsync();

        return new GetCountryDto(
            country.CountryId,
            country.Name,
            country.ShortName
        );
    }

    public async Task UpdateCountryAsync(int id, UpdateCountryDto updateDto)
    {
        var country = await context.countries.FindAsync(id) ?? throw new KeyNotFoundException($"Country with id {id} not found");

        country.Name = updateDto.Name;
        country.ShortName = updateDto.ShortName;

        context.countries.Update(country);
        await context.SaveChangesAsync();

    }

    public async Task DeleteCountryAsync(int id)
    {
        var country = await context.countries.FindAsync(id) ?? throw new KeyNotFoundException($"Country with id {id} not found");
        context.countries.Remove(country);
        await context.SaveChangesAsync();
    }

    public async Task<bool> CountryExistsAsync(int id)
    {
        return await context.countries.AnyAsync(c => c.CountryId == id);
    }

    public async Task<bool> CountryExistsAsync(string name)
    {
        return await context.countries.AnyAsync(c => c.Name == name);
    }
}
