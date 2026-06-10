using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Petto.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Picture = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Каишки, нагръдници и нашийници за кучета и котки.", "Каишки и нашийници" },
                    { 2, "Играчки за забавление и активност на домашните любимци.", "Играчки" },
                    { 3, "Легла, възглавници и меки аксесоари за почивка.", "Легла и комфорт" },
                    { 4, "Купички, поилки и аксесоари за хранене.", "Купички за хранене" },
                    { 5, "Четки, шампоани и продукти за поддръжка.", "Хигиена и грижа" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "IsAvailable", "Name", "Picture", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, "Удобен регулируем нашийник за ежедневно ползване.", true, "Червен нашийник за куче", "https://cdn5.focus.bg/bazar/2e/pics/2ed430d681dcd794a1151a57a87b8546.jpg", 19.90m, 25 },
                    { 2, 1, "Здрава каишка за разходки и тренировки.", true, "Синя каишка за разходка", "https://frankfurt.apollo.olxcdn.com/v1/files/so4cu0zom4ko3-BG/image", 24.50m, 18 },
                    { 3, 1, "Комфортен нагръдник за малки и средни кучета.", true, "Мека нагръдник-сбруя", "https://mypetshop.bg/images/thumbs/0000190_ferplast-daytona-p-large-black-nagrdnik-za-kucheta-p4174_550.webp", 32.00m, 14 },
                    { 4, 2, "Играчка за активна игра и забавление у дома.", true, "Интерактивна играчка за котка", "https://www.petsmania.bg/media/7/7869.webp", 15.99m, 30 },
                    { 5, 2, "Мека играчка за дъвчене и игра.", true, "Плюшена играчка за куче", "https://sambs.bg/wp-content/uploads/2022/08/F040100016-1.jpg", 12.49m, 22 },
                    { 6, 3, "Меко и удобно легло за кучета и котки.", true, "Легло за домашен любимец", "https://cdncloudcart.com/11354/products/images/41660/leglo-za-domasni-lubimci-61-h-48-h-17-cm-image_61debbca1181f_800x800.jpeg?1641987041", 49.90m, 10 },
                    { 7, 4, "Стилна купичка за храна или вода.", true, "Керамична купичка", "https://kulinski.bg/image/cache/catalog/products/sites/default/files/styles/product_image/public/0108199-650x650.png", 17.80m, 27 },
                    { 8, 4, "Удобна поилка за постоянен достъп до вода.", true, "Автоматична поилка", "https://marpex-market.bg/uploads/2022/10/59db89c13575d11a45465fc06dd492e8.jpg", 59.00m, 8 },
                    { 9, 5, "Четка за разресване и поддръжка на козината.", true, "Четка за козина", "https://www.petsmania.bg/media/101/5674.webp", 13.60m, 35 },
                    { 10, 5, "Нежен шампоан за кучета и котки.", true, "Шампоан за домашни любимци", "https://galen.bg/media/catalog/product/cache/4587ace2ea33d73df121dcde1c6b054a/1/0-60406-59080/argos-bezsulfaten-shampoan-za-d-lgokosmesti-domashni-ljubimci-400-ml.jpg", 21.30m, 16 },
                    { 11, 1, "Елегантен кожен нашийник с метална закопчалка.", true, "Кожен нашийник Premium", "https://roff.bg/wp-content/uploads/2022/02/H6A7306.jpg", 34.90m, 12 },
                    { 12, 1, "Каишка със светлоотразителни елементи за вечерни разходки.", true, "Светлоотразителна каишка", "https://s13emagst.akamaized.net/products/59915/59914482/images/res_79b398af5ed2bf5f039343861421abbf.png?width=720&height=720&hash=3E2A76A42A078DE1525F770DD5F216C8", 27.40m, 20 },
                    { 13, 1, "Практичен комплект за комфорт и контрол по време на разходка.", true, "Комплект нагръдник и повод", "https://s13emagst.akamaized.net/products/99809/99808270/images/res_5fb8051bcbd093a79df87703117735ad.jpg", 39.90m, 11 },
                    { 14, 2, "Издръжлива гумена топка за игри навън и у дома.", true, "Топка за куче", "https://daylapa.bg/image/cache/catalog/products/kucheta/aksesoari/igrachki-za-kucheta/phpjnbGNB_5c3253ee1d7239_26642262-1000x1229.JPG", 9.90m, 40 },
                    { 15, 2, "Играчка въже за забавни и активни игри с кучето.", true, "Въже за дърпане", "https://s13emagst.akamaized.net/products/43687/43686356/images/res_a20cf4f12b585a0c429bd72f6364ebad.jpg", 11.50m, 24 },
                    { 16, 2, "Лека и забавна играчка за котки с мека текстура.", true, "Мишка играчка за котка", "https://olele.bg/images/products/komplekt-2-broya-plyusheni-mishki-igrachki-za-kotki-41721-5f11a08a533d6.jpg", 8.40m, 36 },
                    { 17, 3, "Комфортно легло с мек пълнеж за по-спокоен сън.", true, "Ортопедично легло", "https://www.felixdogs.com/wp-content/uploads/1-gri.jpg", 69.90m, 7 },
                    { 18, 3, "Пухено легло за котки и малки кучета.", true, "Кръгло пухено легло", "https://neshto.bg/16558-superlarge_default/%D0%BC%D0%B5%D0%BA%D0%BE-%D0%BB%D0%B5%D0%B3%D0%BB%D0%BE-%D0%B7%D0%B0-%D0%BA%D0%BE%D1%82%D0%BA%D0%B8-%D0%B8-%D0%BA%D1%83%D1%87%D0%B5%D1%82%D0%B0.jpg", 44.20m, 13 },
                    { 19, 3, "Меко одеяло за допълнителен комфорт и топлина.", true, "Одеяло за домашен любимец", "https://jumbobgazure.lhscdn.com/uploads/resources/730443/565385000033_01-enlarge.jpg?lm=e9b6acde9915c254f241d0fc7f80e83c", 18.70m, 19 },
                    { 20, 4, "Практична и лесна за почистване купичка от неръждаема стомана.", true, "Метална купичка", "https://anmar.bg/sites/default/files/gallery/337/kupa-silistra.jpg", 14.20m, 29 },
                    { 21, 4, "Удобен комплект за сервиране на храна и вода.", true, "Двойна купичка за храна и вода", "https://zoomagazin.eu/cdn/shop/files/ef84508f2ea5d57fb39e620864c46617.jpg?v=1758710251&width=1445", 28.90m, 15 },
                    { 22, 4, "Лека и удобна купичка за разходки и пътуване.", true, "Сгъваема купичка за път", "https://zoomania.eu/2400/sgvaema-silikonova-kupa-500-ml.jpg", 10.80m, 26 },
                    { 23, 5, "Удобна ножичка за поддържане на ноктите.", true, "Ножичка за нокти", "https://nailshop.bg/media/7/1432.jpg", 16.30m, 17 },
                    { 24, 5, "Нежни кърпички за почистване на лапи и козина.", true, "Почистващи кърпички", "https://www.petconsult.bg/wp-content/uploads/2023/10/mokri-karpi-za-kucheta-i-kotki-petcare-40-br-01.jpg", 7.90m, 42 },
                    { 25, 5, "Практичен гребен за по-лесна грижа за козината.", true, "Гребен против сплъстяване", "https://tonex1.com/image/cache/data/marki/Produkti/1-CHINA/898580-greben-murtva-kozina-1-600x600.jpg", 19.60m, 14 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UserId",
                table: "CartItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
