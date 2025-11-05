using Assignment11._3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment11._3.Data
{
    public class CarContext:DbContext
    {
        public CarContext(DbContextOptions<CarContext> options)
        : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<Car>().HasData(
                    new Car { VIN = 1010102, Year = 2015, Make = "Toyota", Model = "Corolla"},
                    new Car { VIN = 1000502, Year = 2018, Make = "Ford", Model = "Focus"},
                    new Car { VIN = 1030303, Year = 2006, Make = "Lexus", Model = "IS350"}
            );
        }


    }

    
}
