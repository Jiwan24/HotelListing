using Microsoft.EntityFrameworkCore;

namespace HotelListing.Data;

public class HotelListingDbContext : DbContext
{
    public HotelListingDbContext(DbContextOptions<HotelListingDbContext> options) : base(options)
    {
        
    }

    public DbSet<Country> countries { get; set; }
    public DbSet<Hotel> hotels { get; set; }
}
