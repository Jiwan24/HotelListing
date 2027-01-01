using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelListing.Data;
using HotelListing.DTOs.Country;
using HotelListing.DTOs.Hotel;

[Route("api/[controller]")]
[ApiController]
public class CountriesController(HotelListingDbContext context) : ControllerBase
{

    // GET: api/Country
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCountryDto>>> GetCountry()
    {
      var countries = await context.countries
            .Select(c => new GetCountryDto(
                c.CountryId,
                c.Name,
                c.ShortName
            ))
            .ToListAsync();

        return Ok(countries);
    }

    // GET: api/Country/5
    [HttpGet("{countryid}")]
    public async Task<ActionResult<GetCountryDetailsDto>> GetCountry(int countryid)
    {
        var country = await context.countries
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

        return Ok(country);
    }

    // PUT: api/Country/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{countryid}")]
    public async Task<IActionResult> PutCountry(int? countryid, UpdateCountryDto countryDto)
    {
        if (countryid != countryDto.CountryId)
        {
            return BadRequest();
        }

        var country = await context.countries.FindAsync(countryid);
        if(country == null)
        {
            return NotFound();
        }

        country.Name = countryDto.Name;
        country.ShortName = countryDto.ShortName;

        context.Entry(country).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CountryExists(countryid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Country
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GetCountryDto>> PostCountry(CreateCountryDto countryDto)
    {
        var country = new Country
        {
            Name = countryDto.Name,
            ShortName = countryDto.ShortName
        };
        context.countries.Add(country);
        await context.SaveChangesAsync();

        var result = new GetCountryDto(
            country.CountryId,
            country.Name,
            country.ShortName
        );

        return CreatedAtAction("GetCountry", new { countryid = country.CountryId }, result);
    }

    // DELETE: api/Country/5
    [HttpDelete("{countryid}")]
    public async Task<IActionResult> DeleteCountry(int? countryid)
    {
        var country = await context.countries.FindAsync(countryid);
        if (country == null)
        {
            return NotFound();
        }

        context.countries.Remove(country);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private bool CountryExists(int? countryid)
    {
        return context.countries.Any(e => e.CountryId == countryid);
    }
}
