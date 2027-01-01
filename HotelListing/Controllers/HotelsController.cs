using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelListing.Data;
using HotelListing.DTOs.Hotel;
using HotelListing.Contract;

[Route("api/[controller]")]
[ApiController]
public class HotelsController(IHotelService hotelService) : ControllerBase
{

    // GET: api/Hotel
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetHotelDto>>> GetHotel()
    {
        var hotels = await hotelService.GetAllHotelsAsync();
        return Ok(hotels);
    }

    // GET: api/Hotel/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetHotelDetailsDto>> GetHotel(int id)
    {
         var hotel = await hotelService.GetHotelByIdAsync(id);
        return hotel == null ? NotFound("Hotel Tidak Ditemukan") : Ok(hotel);
    }

    // PUT: api/Hotel/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutHotel(int id, UpdateHotelDto updateHotelDto)
    {
        var hotel = await hotelService.UpdateHotelAsync(id, updateHotelDto);
        if (hotel == null)
        {
            return BadRequest();
        }
        return Ok(hotel);
    }

    // POST: api/Hotel
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Hotel>> PostHotel(CreateHotelDto hotelDto)
    {

        var hotel = await hotelService.CreateHotelsAsync(hotelDto);
        return CreatedAtAction("GetHotel", new { id = hotel.Id }, hotel);
    }

    // DELETE: api/Hotel/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHotel(int Id)
    {
        await hotelService.DeleteHotelAsync(Id);
        if(!HotelExists(Id))
        {
            return NotFound("Hotel Tidak Ditemukan");
        }
        return NoContent();
    }

    public bool HotelExists(int? id)
    {
        return hotelService.GetHotelByIdAsync(id ?? 0) != null;
    }
}
