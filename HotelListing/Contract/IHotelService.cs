using HotelListing.DTOs.Hotel;

namespace HotelListing.Contract
{
    public interface IHotelService
    {
        Task<GetHotelDto> CreateHotelsAsync(CreateHotelDto createHotelDto);
        Task DeleteHotelAsync(int id);
        Task<IEnumerable<GetHotelDto>> GetAllHotelsAsync();
        Task<GetHotelDetailsDto?> GetHotelByIdAsync(int id);
        Task<GetHotelDto> UpdateHotelAsync(int id, UpdateHotelDto updateHotelDto);
    }
}
