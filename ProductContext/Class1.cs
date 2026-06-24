using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using ClassLibrary;
using Microsoft.Extensions.Configuration;

namespace ProductContext1
{
    public class ProductContext : DbContext
    {
        static DbContextOptions<ProductContext> _options;

        static ProductContext()
        {
            var builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory());
            builder.AddJsonFile("appsettings.json");
            var config = builder.Build();
            string? connectionString = config.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<ProductContext>();
            _options = optionsBuilder.UseSqlServer(connectionString).Options;

        }
        public ProductContext() : base(_options)
        {
            Database.EnsureCreated();
            if (!Supliers.Any())

            {
                var supliers = new List<Suplier>
                {
                    new() { NameSup = "Nike" },
                    new() { NameSup = "Adidas" },
                    new() { NameSup = "Fashion" },
                    new() { NameSup = "BrandStore" }
                };


                var typeofproducts = new List<TypeofProduct>
                {
                    new() {TypeName = "Sneakers" },
                    new() {TypeName = "High hils"},
                    new() {TypeName = "Clothers"},
                    new() {TypeName = "Bag"}
                };


                var products = new List<Product>
                {
                    new() {Name = "Air Force 1"},
                    new() {Name = "Air Max 90"},
                    new() {Name = "Samba"},
                    new() {Name = "Stan Smith"},
                    new() {Name = "Mules"},
                    new() {Name = "Tom Ford Padlock Pumps"},
                    new() {Name = "Gianvito Rossi Plexi"},
                    new() {Name = "Levis 501 Original"},
                    new() {Name = "Black Jacket"},
                    new() {Name = "Zara Sweathirt"},
                    new() {Name = "The Tote Bag"},
                    new() {Name = "Celine Triomphe"},
                    new() {Name = "Chanel Classic Flap"}
                };


                Supliers.AddRange(supliers);
                TypeOfProducts.AddRange(typeofproducts);
                Products.AddRange(products);

                SaveChanges();


                Supplies.Add(new Supply
                {
                    Suplier = supliers[0],
                    Product = products[0],
                    TypeOfProduct = typeofproducts[0],
                    Quantity = 10,
                    Cost = 1500,
                    DeliveryDate = new DateTime(2025, 10, 5)
                });

                Supplies.Add(new Supply
                {
                    Suplier = supliers[0],
                    Product = products[1],
                    TypeOfProduct = typeofproducts[0],
                    Quantity = 8,
                    Cost = 2000.500,
                    DeliveryDate = new DateTime(2025, 12, 5)
                });

                Supplies.Add(new Supply
                {
                    Suplier = supliers[1],
                    Product = products[3],
                    TypeOfProduct = typeofproducts[0],
                    Quantity = 5,
                    Cost = 2500,
                    DeliveryDate = new DateTime(2024, 5, 5)
                });

                Supplies.Add(new Supply
                {
                    Suplier = supliers[1],
                    Product = products[4],
                    TypeOfProduct = typeofproducts[0],
                    Quantity = 15,
                    Cost = 2800,
                    DeliveryDate = new DateTime(2025, 1, 18)
                });

                Supplies.Add(new Supply
                {
                    Suplier = supliers[2],
                    Product = products[5],
                    TypeOfProduct = typeofproducts[1],
                    Quantity = 7,
                    Cost = 1800,
                    DeliveryDate = new DateTime(2023, 10, 5)
                });
                Supplies.Add(new Supply
                {
                    Suplier = supliers[2],
                    Product = products[6],
                    TypeOfProduct = typeofproducts[1],
                    Quantity = 4,
                    Cost = 1000,
                    DeliveryDate = new DateTime(2024, 1, 5)
                });
                Supplies.Add(new Supply
                {
                    Suplier = supliers[2],
                    Product = products[7],
                    TypeOfProduct = typeofproducts[1],
                    Quantity = 1,
                    Cost = 2800,
                    DeliveryDate = new DateTime(2026, 3, 5)
                });
                Supplies.Add(new Supply
                {
                    Suplier = supliers[2],
                    Product = products[8],
                    TypeOfProduct = typeofproducts[2],
                    Quantity = 9,
                    Cost = 8800.200,
                    DeliveryDate = new DateTime(2024, 11, 15)
                });
                Supplies.Add(new Supply
                {
                    Suplier = supliers[2],
                    Product = products[9],
                    TypeOfProduct = typeofproducts[2],
                    Quantity = 11,
                    Cost = 10000,
                    DeliveryDate = new DateTime(2026, 2, 28)
                });
                Supplies.Add(new Supply
                {
                    Suplier = supliers[2],
                    Product = products[10],
                    TypeOfProduct = typeofproducts[2],
                    Quantity = 4,
                    Cost = 1600,
                    DeliveryDate = new DateTime(2025, 11, 17)
                });

                Supplies.Add(new Supply
                {
                    Suplier = supliers[3],
                    Product = products[11],
                    TypeOfProduct = typeofproducts[3],
                    Quantity = 2,
                    Cost = 11500,
                    DeliveryDate = new DateTime(2025, 10, 25)
                });

                Supplies.Add(new Supply
                {
                    Suplier = supliers[3],
                    Product = products[12],
                    TypeOfProduct = typeofproducts[3],
                    Quantity = 4,
                    Cost = 21500,
                    DeliveryDate = new DateTime(2026, 2, 5)
                });

                Supplies.Add(new Supply
                {
                    Suplier = supliers[3],
                    Product = products[12],
                    TypeOfProduct = typeofproducts[3],
                    Quantity = 1,
                    Cost = 25500,
                    DeliveryDate = new DateTime(2026, 1, 14)
                });

                SaveChanges();
            }
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Suplier> Supliers { get; set; }
        public DbSet<TypeofProduct> TypeOfProducts { get; set; }
        public DbSet<Supply> Supplies { get; set; }




        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }

    }
}