using MonShop.Models;

namespace MonShop.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Products.Any())
            {
                return;
            }

            var products = new Product[]
            {
                new Product
                {
                    Name = "iPhone 15 Pro",
                    Description = "Smartphone Apple dernière génération avec puce A17 Pro",
                    Price = 1199.00M,
                    Category = "Électronique",
                    Stock = 15,
                    ImageUrl = "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=500"
                },
                new Product
                {
                    Name = "MacBook Air M3",
                    Description = "Ordinateur portable ultra-léger avec puce M3",
                    Price = 1499.00M,
                    Category = "Électronique",
                    Stock = 10,
                    ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=500"
                },
                new Product
                {
                    Name = "AirPods Pro 2",
                    Description = "Écouteurs sans fil avec réduction de bruit active",
                    Price = 279.00M,
                    Category = "Électronique",
                    Stock = 25,
                    ImageUrl = "https://images.unsplash.com/photo-1606841837239-c5a1a4a07af7?w=500"
                },
                new Product
                {
                    Name = "Nike Air Max 90",
                    Description = "Chaussures de sport confortables et stylées",
                    Price = 129.99M,
                    Category = "Sports",
                    Stock = 30,
                    ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500"
                },
                new Product
                {
                    Name = "Sony PlayStation 5",
                    Description = "Console de jeux nouvelle génération",
                    Price = 499.99M,
                    Category = "Électronique",
                    Stock = 8,
                    ImageUrl = "https://images.unsplash.com/photo-1606813907291-d86efa9b94db?w=500"
                },
                new Product
                {
                    Name = "Samsung Galaxy S24",
                    Description = "Smartphone Android haut de gamme",
                    Price = 999.00M,
                    Category = "Électronique",
                    Stock = 20,
                    ImageUrl = "https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=500"
                },
                new Product
                {
                    Name = "Adidas Ultraboost",
                    Description = "Chaussures de running haute performance",
                    Price = 179.99M,
                    Category = "Sports",
                    Stock = 18,
                    ImageUrl = "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=500"
                },
                new Product
                {
                    Name = "iPad Pro 12.9\"",
                    Description = "Tablette professionnelle avec écran Retina",
                    Price = 1299.00M,
                    Category = "Électronique",
                    Stock = 12,
                    ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=500"
                },
                new Product
                {
                    Name = "Apple Watch Series 9",
                    Description = "Montre connectée avec suivi santé avancé",
                    Price = 449.00M,
                    Category = "Électronique",
                    Stock = 22,
                    ImageUrl = "https://images.unsplash.com/photo-1579586337278-3befd40fd17a?w=500"
                },
                new Product
                {
                    Name = "Canon EOS R6",
                    Description = "Appareil photo hybride professionnel",
                    Price = 2499.00M,
                    Category = "Électronique",
                    Stock = 5,
                    ImageUrl = "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?w=500"
                },
                new Product
                {
                    Name = "Bose QuietComfort 45",
                    Description = "Casque audio avec réduction de bruit",
                    Price = 349.00M,
                    Category = "Électronique",
                    Stock = 16,
                    ImageUrl = "https://images.unsplash.com/photo-1546435770-a3e426bf472b?w=500"
                },
                new Product
                {
                    Name = "Puma RS-X",
                    Description = "Baskets lifestyle rétro-futuristes",
                    Price = 99.99M,
                    Category = "Sports",
                    Stock = 28,
                    ImageUrl = "https://images.unsplash.com/photo-1539185441755-769473a23570?w=500"
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}