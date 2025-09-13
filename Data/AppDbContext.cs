using Microsoft.EntityFrameworkCore;
using ReservationApp.Models;

namespace ReservationApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Reservation> Reservations { get; set; }
    }
}
