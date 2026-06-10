using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Petto.Models;

namespace Petto.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Каишки и нашийници",
                    Description = "Каишки, нагръдници и нашийници за кучета и котки."
                },
                new Category
                {
                    Id = 2,
                    Name = "Играчки",
                    Description = "Играчки за забавление и активност на домашните любимци."
                },
                new Category
                {
                    Id = 3,
                    Name = "Легла и комфорт",
                    Description = "Легла, възглавници и меки аксесоари за почивка."
                },
                new Category
                {
                    Id = 4,
                    Name = "Купички за хранене",
                    Description = "Купички, поилки и аксесоари за хранене."
                },
                new Category
                {
                    Id = 5,
                    Name = "Хигиена и грижа",
                    Description = "Четки, шампоани и продукти за поддръжка."
                }
            );

            builder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Червен нашийник за куче",
                    Description = "Удобен регулируем нашийник за ежедневно ползване.",
                    Price = 19.90m,
                    StockQuantity = 25,
                    Picture = "https://cdn5.focus.bg/bazar/2e/pics/2ed430d681dcd794a1151a57a87b8546.jpg",
                    IsAvailable = true,
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Синя каишка за разходка",
                    Description = "Здрава каишка за разходки и тренировки.",
                    Price = 24.50m,
                    StockQuantity = 18,
                    Picture = "https://frankfurt.apollo.olxcdn.com/v1/files/so4cu0zom4ko3-BG/image",
                    IsAvailable = true,
                    CategoryId = 1
                },
                new Product
                {
                    Id = 3,
                    Name = "Мека нагръдник-сбруя",
                    Description = "Комфортен нагръдник за малки и средни кучета.",
                    Price = 32.00m,
                    StockQuantity = 14,
                    Picture = "https://mypetshop.bg/images/thumbs/0000190_ferplast-daytona-p-large-black-nagrdnik-za-kucheta-p4174_550.webp",
                    IsAvailable = true,
                    CategoryId = 1
                },
                new Product
                {
                    Id = 4,
                    Name = "Интерактивна играчка за котка",
                    Description = "Играчка за активна игра и забавление у дома.",
                    Price = 15.99m,
                    StockQuantity = 30,
                    Picture = "https://www.petsmania.bg/media/7/7869.webp",
                    IsAvailable = true,
                    CategoryId = 2
                },
                new Product
                {
                    Id = 5,
                    Name = "Плюшена играчка за куче",
                    Description = "Мека играчка за дъвчене и игра.",
                    Price = 12.49m,
                    StockQuantity = 22,
                    Picture = "https://sambs.bg/wp-content/uploads/2022/08/F040100016-1.jpg",
                    IsAvailable = true,
                    CategoryId = 2
                },
                new Product
                {
                    Id = 6,
                    Name = "Легло за домашен любимец",
                    Description = "Меко и удобно легло за кучета и котки.",
                    Price = 49.90m,
                    StockQuantity = 10,
                    Picture = "https://cdncloudcart.com/11354/products/images/41660/leglo-za-domasni-lubimci-61-h-48-h-17-cm-image_61debbca1181f_800x800.jpeg?1641987041",
                    IsAvailable = true,
                    CategoryId = 3
                },
                new Product
                {
                    Id = 7,
                    Name = "Керамична купичка",
                    Description = "Стилна купичка за храна или вода.",
                    Price = 17.80m,
                    StockQuantity = 27,
                    Picture = "https://kulinski.bg/image/cache/catalog/products/sites/default/files/styles/product_image/public/0108199-650x650.png",
                    IsAvailable = true,
                    CategoryId = 4
                },
                new Product
                {
                    Id = 8,
                    Name = "Автоматична поилка",
                    Description = "Удобна поилка за постоянен достъп до вода.",
                    Price = 59.00m,
                    StockQuantity = 8,
                    Picture = "https://marpex-market.bg/uploads/2022/10/59db89c13575d11a45465fc06dd492e8.jpg",
                    IsAvailable = true,
                    CategoryId = 4
                },
                new Product
                {
                    Id = 9,
                    Name = "Четка за козина",
                    Description = "Четка за разресване и поддръжка на козината.",
                    Price = 13.60m,
                    StockQuantity = 35,
                    Picture = "https://www.petsmania.bg/media/101/5674.webp",
                    IsAvailable = true,
                    CategoryId = 5
                },
                new Product
                {
                    Id = 10,
                    Name = "Шампоан за домашни любимци",
                    Description = "Нежен шампоан за кучета и котки.",
                    Price = 21.30m,
                    StockQuantity = 16,
                    Picture = "https://galen.bg/media/catalog/product/cache/4587ace2ea33d73df121dcde1c6b054a/1/0-60406-59080/argos-bezsulfaten-shampoan-za-d-lgokosmesti-domashni-ljubimci-400-ml.jpg",
                    IsAvailable = true,
                    CategoryId = 5
                },
                new Product
                {
                    Id = 11,
                    Name = "Кожен нашийник Premium",
                    Description = "Елегантен кожен нашийник с метална закопчалка.",
                    Price = 34.90m,
                    StockQuantity = 12,
                    Picture = "https://roff.bg/wp-content/uploads/2022/02/H6A7306.jpg",
                    IsAvailable = true,
                    CategoryId = 1
                },
new Product
{
    Id = 12,
    Name = "Светлоотразителна каишка",
    Description = "Каишка със светлоотразителни елементи за вечерни разходки.",
    Price = 27.40m,
    StockQuantity = 20,
    Picture = "https://s13emagst.akamaized.net/products/59915/59914482/images/res_79b398af5ed2bf5f039343861421abbf.png?width=720&height=720&hash=3E2A76A42A078DE1525F770DD5F216C8",
    IsAvailable = true,
    CategoryId = 1
},
new Product
{
    Id = 13,
    Name = "Комплект нагръдник и повод",
    Description = "Практичен комплект за комфорт и контрол по време на разходка.",
    Price = 39.90m,
    StockQuantity = 11,
    Picture = "https://s13emagst.akamaized.net/products/99809/99808270/images/res_5fb8051bcbd093a79df87703117735ad.jpg",
    IsAvailable = true,
    CategoryId = 1
},
new Product
{
    Id = 14,
    Name = "Топка за куче",
    Description = "Издръжлива гумена топка за игри навън и у дома.",
    Price = 9.90m,
    StockQuantity = 40,
    Picture = "https://daylapa.bg/image/cache/catalog/products/kucheta/aksesoari/igrachki-za-kucheta/phpjnbGNB_5c3253ee1d7239_26642262-1000x1229.JPG",
    IsAvailable = true,
    CategoryId = 2
},
new Product
{
    Id = 15,
    Name = "Въже за дърпане",
    Description = "Играчка въже за забавни и активни игри с кучето.",
    Price = 11.50m,
    StockQuantity = 24,
    Picture = "https://s13emagst.akamaized.net/products/43687/43686356/images/res_a20cf4f12b585a0c429bd72f6364ebad.jpg",
    IsAvailable = true,
    CategoryId = 2
},
new Product
{
    Id = 16,
    Name = "Мишка играчка за котка",
    Description = "Лека и забавна играчка за котки с мека текстура.",
    Price = 8.40m,
    StockQuantity = 36,
    Picture = "https://olele.bg/images/products/komplekt-2-broya-plyusheni-mishki-igrachki-za-kotki-41721-5f11a08a533d6.jpg",
    IsAvailable = true,
    CategoryId = 2
},
new Product
{
    Id = 17,
    Name = "Ортопедично легло",
    Description = "Комфортно легло с мек пълнеж за по-спокоен сън.",
    Price = 69.90m,
    StockQuantity = 7,
    Picture = "https://www.felixdogs.com/wp-content/uploads/1-gri.jpg",
    IsAvailable = true,
    CategoryId = 3
},
new Product
{
    Id = 18,
    Name = "Кръгло пухено легло",
    Description = "Пухено легло за котки и малки кучета.",
    Price = 44.20m,
    StockQuantity = 13,
    Picture = "https://neshto.bg/16558-superlarge_default/%D0%BC%D0%B5%D0%BA%D0%BE-%D0%BB%D0%B5%D0%B3%D0%BB%D0%BE-%D0%B7%D0%B0-%D0%BA%D0%BE%D1%82%D0%BA%D0%B8-%D0%B8-%D0%BA%D1%83%D1%87%D0%B5%D1%82%D0%B0.jpg",
    IsAvailable = true,
    CategoryId = 3
},
new Product
{
    Id = 19,
    Name = "Одеяло за домашен любимец",
    Description = "Меко одеяло за допълнителен комфорт и топлина.",
    Price = 18.70m,
    StockQuantity = 19,
    Picture = "https://jumbobgazure.lhscdn.com/uploads/resources/730443/565385000033_01-enlarge.jpg?lm=e9b6acde9915c254f241d0fc7f80e83c",
    IsAvailable = true,
    CategoryId = 3
},
new Product
{
    Id = 20,
    Name = "Метална купичка",
    Description = "Практична и лесна за почистване купичка от неръждаема стомана.",
    Price = 14.20m,
    StockQuantity = 29,
    Picture = "https://anmar.bg/sites/default/files/gallery/337/kupa-silistra.jpg",
    IsAvailable = true,
    CategoryId = 4
},
new Product
{
    Id = 21,
    Name = "Двойна купичка за храна и вода",
    Description = "Удобен комплект за сервиране на храна и вода.",
    Price = 28.90m,
    StockQuantity = 15,
    Picture = "https://zoomagazin.eu/cdn/shop/files/ef84508f2ea5d57fb39e620864c46617.jpg?v=1758710251&width=1445",
    IsAvailable = true,
    CategoryId = 4
},
new Product
{
    Id = 22,
    Name = "Сгъваема купичка за път",
    Description = "Лека и удобна купичка за разходки и пътуване.",
    Price = 10.80m,
    StockQuantity = 26,
    Picture = "https://zoomania.eu/2400/sgvaema-silikonova-kupa-500-ml.jpg",
    IsAvailable = true,
    CategoryId = 4
},
new Product
{
    Id = 23,
    Name = "Ножичка за нокти",
    Description = "Удобна ножичка за поддържане на ноктите.",
    Price = 16.30m,
    StockQuantity = 17,
    Picture = "https://nailshop.bg/media/7/1432.jpg",
    IsAvailable = true,
    CategoryId = 5
},
new Product
{
    Id = 24,
    Name = "Почистващи кърпички",
    Description = "Нежни кърпички за почистване на лапи и козина.",
    Price = 7.90m,
    StockQuantity = 42,
    Picture = "https://www.petconsult.bg/wp-content/uploads/2023/10/mokri-karpi-za-kucheta-i-kotki-petcare-40-br-01.jpg",
    IsAvailable = true,
    CategoryId = 5
},
new Product
{
    Id = 25,
    Name = "Гребен против сплъстяване",
    Description = "Практичен гребен за по-лесна грижа за козината.",
    Price = 19.60m,
    StockQuantity = 14,
    Picture = "https://tonex1.com/image/cache/data/marki/Produkti/1-CHINA/898580-greben-murtva-kozina-1-600x600.jpg",
    IsAvailable = true,
    CategoryId = 5
}
            );
        }
    }
}
