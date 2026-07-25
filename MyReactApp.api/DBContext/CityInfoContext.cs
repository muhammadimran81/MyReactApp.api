using Microsoft.EntityFrameworkCore;
using MyReactApp.api.Entities;

namespace MyReactApp.api.DBContext
{
    public class CityInfoContext(DbContextOptions<CityInfoContext> options) : DbContext(options)
    {
        public DbSet<City> Cities {  get; set; }
        public DbSet<PointOfInterest> PointsOfInterest { get; set; }

        public DbSet<Product> Products { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlite("connectionstring");
        //    base.OnConfiguring(optionsBuilder);
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>()
                .HasData(
                    new City("New York City")
                    {
                        Id = 1,
                        Description = "The one with that big park."
                    },
                    new City("Antwerp")
                    {
                        Id = 2,
                        Description = "The one with the cathedral that was never really finished."
                    },
                    new City("Paris")
                    {
                        Id = 3,
                        Description = "The one with that big tower."
                    });

            modelBuilder.Entity<PointOfInterest>()
                 .HasData(
                   new PointOfInterest("Central Park")
                   {
                       Id = 1,
                       CityId = 1,
                       Description = "The most visited urban park in the United States."
                   },
                   new PointOfInterest("Empire State Building")
                   {
                       Id = 2,
                       CityId = 1,
                       Description = "A 102-story skyscraper located in Midtown Manhattan."
                   },
                     new PointOfInterest("Cathedral")
                     {
                         Id = 3,
                         CityId = 2,
                         Description = "A Gothic style cathedral, conceived by architects Jan and Pieter Appelmans."
                     },
                   new PointOfInterest("Antwerp Central Station")
                   {
                       Id = 4,
                       CityId = 2,
                       Description = "The the finest example of railway architecture in Belgium."
                   },
                   new PointOfInterest("Eiffel Tower")
                   {
                       Id = 5,
                       CityId = 3,
                       Description = "A wrought iron lattice tower on the Champ de Mars, named after engineer Gustave Eiffel."
                   },
                   new PointOfInterest("The Louvre")
                   {
                       Id = 6,
                       CityId = 3,
                       Description = "The world's largest museum."
                   }
                   );

            modelBuilder.Entity<Product>()
                .HasData(
                new Product("Surface Laptop 4")
                {
                    Id = 1,
                    Description = "Thin and light laptop",
                    Price = 999.99m,
                    StockQuantity = 15
                },
                new Product("Xbox Series X")
                {
                    Id = 2,
                    Description = "Next-gen gaming console",
                    Price = 499.99m,
                    StockQuantity = 5
                },
                new Product("Surface Pro 8")
                {
                    Id = 3,
                    Description = "Versatile 2-in-1 tablet",
                    Price = 1099.99m,
                    StockQuantity = 10
                }

                );

            base.OnModelCreating(modelBuilder);
        }
    }
}
