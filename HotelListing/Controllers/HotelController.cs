using HotelListing.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListing.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelController : ControllerBase
{
    private static List<Hotel> hotels = new List<Hotel>()
    {
        new Hotel{Id =  1, Name = "Grand Indonesia",Address = "Jakarta", Rating = 4.0},
        new Hotel{Id = 2, Name = "Hotel Prima",Address = "Makassar", Rating = 4.6}
    };
    // GET: api/<HotelController>
    [HttpGet]
    public ActionResult <IEnumerable<Hotel>> Get ()
    {
        if(hotels.Count == 0)
        {
           return NotFound("Data Hotel Tidak Ada");
        }
        return Ok(hotels);
    }

    // GET api/<HotelController>/5
    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
    {
        var getbyid = hotels.FirstOrDefault(x => x.Id == id);
        if(getbyid == null)
        {
            return NotFound("Id Tidak Di Temukan");
        }

        return Ok(getbyid);
    }

    // POST api/<HotelController>
    [HttpPost]
    public ActionResult Post([FromBody] Hotel addHotel)
    {
        if(hotels.Any(h => h.Id == addHotel.Id))
        {
            return BadRequest("Id Hotel Sudah Ada");
        }
        hotels.Add(addHotel);

        return CreatedAtAction(nameof(Get),new { id = addHotel.Id },addHotel);
    }

    // PUT api/<HotelController>/5
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Hotel update)
    {
        var existing = hotels.FirstOrDefault(h => h.Id == id);
        if(existing == null)
        {
            return NotFound("Id Tidak Di Temukan");
        }

        existing.Name = update.Name;
        existing.Address = update.Address;
        existing.Rating = update.Rating;

        return NoContent();
    }

    // DELETE api/<HotelController>/5
    [HttpDelete("{id}")]
    public ActionResult Delete (int id)
    {
        var delete = hotels.FirstOrDefault(h => h.Id == id);
        if(delete == null)
        {
            return NotFound("Id Tidak Di Temukan");
        }
        hotels.Remove(delete);
        return NoContent();
        
    }
}
