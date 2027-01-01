using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelListing.Data;
using HotelListing.DTOs.Country;
using HotelListing.DTOs.Hotel;
using HotelListing.Contract;

[Route("api/[controller]")]
[ApiController]
public class CountriesController(ICountriesService countriesService) : ControllerBase
{

    // GET: api/Country
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCountryDto>>> GetCountry()
    {
      var countries = await countriesService.GetAllCountriesAsync();
        return Ok(countries);
    }

    // GET: api/Country/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetCountryDetailsDto>> GetCountry(int id)
    {
        var country = await countriesService.GetCountryByIdAsync(id);
        if (country == null)
        {
            return NotFound("Negara Tidak Ditemukan");
        }

        return Ok(country);
    }

    // PUT: api/Country/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCountry(int id, UpdateCountryDto updateDto)
    {
        if (id != updateDto.CountryId)
        {
            return BadRequest();
        }


        await countriesService.UpdateCountryAsync(id, updateDto);
        return NoContent();
    }

    // POST: api/Country
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GetCountryDto>> PostCountry(CreateCountryDto createDto)
    {
       
      var result = await countriesService.CreateCountryAsync(createDto);
        return CreatedAtAction("GetCountry", new { countryid = result?.Id }, result);
    }

    // DELETE: api/Country/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCountry(int countryid)
    {
       await countriesService.DeleteCountryAsync(countryid);
       if (!CountryExistsAsync(countryid))
        {
            return NotFound("Negara Tidak Ditemukan");
        }
        return NoContent();
    }

    public bool CountryExistsAsync(int? id)
    {
        return countriesService.CountryExistsAsync(id ?? 0).Result;
    }

}
