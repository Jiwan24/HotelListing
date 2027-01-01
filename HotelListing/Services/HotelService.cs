using HotelListing.Contract;
using HotelListing.Data;
using HotelListing.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Services;

public class HotelService(HotelListingDbContext context) : IHotelService
{
    public async Task<IEnumerable<GetHotelDto>> GetAllHotelsAsync()
    {
        var hotels = await context.hotels
            .Select(h => new GetHotelDto(
                h.Id,
                h.Name,
                h.Address,
                h.Rating,
                h.CountryId
            ))
            .ToListAsync();
        return hotels;
    }

    public async Task<GetHotelDetailsDto?> GetHotelByIdAsync(int id)
    {
        var hotels = await context.hotels
           .Where(h => h.Id == id)
           .Select(h => new GetHotelDetailsDto(
                 h.Id,
                 h.Name,
                 h.Address,
                 h.Rating,
                 h.Country.Name
            ))
           .FirstOrDefaultAsync();
        return hotels;     
    }

    public async Task<GetHotelDto> CreateHotelsAsync(CreateHotelDto createHotelDto)
    {
        if(!await context.countries.AnyAsync(c => c.CountryId == createHotelDto.CountryId))
        {
            throw new KeyNotFoundException($"Country with id {createHotelDto.CountryId} not found");
        }
        var hotel = new Hotel
        {
            Name = createHotelDto.Name,
            Address = createHotelDto.Address,
            Rating = createHotelDto.Rating,
            CountryId = createHotelDto.CountryId
        };
        
        context.hotels.Add(hotel);
        await context.SaveChangesAsync();

        return new GetHotelDto(
            hotel.Id,
            hotel.Name,
            hotel.Address,
            hotel.Rating,
            hotel.CountryId
        );
    }

    public async Task<GetHotelDto> UpdateHotelAsync(int id,UpdateHotelDto updateHotelDto)
    {
        var hotel = await context.hotels.FindAsync(id) ?? throw new KeyNotFoundException($"Hotel with id {id} not found");
        hotel.Id = updateHotelDto.Id;
        hotel.Name = updateHotelDto.Name;
        hotel.Address = updateHotelDto.Address;
        hotel.Rating = updateHotelDto.Rating;
        hotel.CountryId = updateHotelDto.CountryId;

        if(!await context.countries.AnyAsync(c => c.CountryId == updateHotelDto.CountryId))
        {
            throw new KeyNotFoundException($"Country with id {updateHotelDto.CountryId} not found");
        }

        context.hotels.Update(hotel);
        await context.SaveChangesAsync();
        return new GetHotelDto(
            hotel.Id,
            hotel.Name,
            hotel.Address,
            hotel.Rating,
            hotel.CountryId
        );
    }

    public async Task DeleteHotelAsync(int id)
    {
        var hotel = await context.hotels.FindAsync(id) ?? throw new KeyNotFoundException("hotels with id {id} not found");
        context.hotels.Remove(hotel);
        await context.SaveChangesAsync();
     

    }
}
