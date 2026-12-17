using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodDelivery.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Patronymic = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Restaurants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    OpeningTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    ClosingTime = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restaurants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dishes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    WeightGrams = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    RestaurantId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dishes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dishes_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dishes_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    RestaurantId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DishId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Dishes_DishId",
                        column: x => x.DishId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Пицца" },
                    { 2, "Суши" },
                    { 3, "Бургеры" },
                    { 4, "Супы" },
                    { 5, "Салаты" },
                    { 6, "Паста" },
                    { 7, "Десерты" },
                    { 8, "Напитки" },
                    { 9, "Завтраки" },
                    { 10, "Гриль" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "DeliveryAddress", "FirstName", "LastName", "Patronymic", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "ул. Мира, 1", "Иван", "Иванов", "Иванович", "+79001110001" },
                    { 2, "ул. Садовая, 2", "Петр", "Петров", "Сергеевич", "+79001110002" },
                    { 3, "ул. Ленина, 3", "Алексей", "Сидоров", "Михайлович", "+79001110003" },
                    { 4, "ул. Гагарина, 4", "Дмитрий", "Смирнов", "Александрович", "+79001110004" },
                    { 5, "ул. Победы, 5", "Сергей", "Кузнецов", "Павлович", "+79001110005" },
                    { 6, "ул. Полевая, 6", "Михаил", "Попов", "Андреевич", "+79001110006" },
                    { 7, "ул. Киевская, 7", "Андрей", "Васильев", "Николаевич", "+79001110007" },
                    { 8, "ул. Ново-Садовая, 8", "Николай", "Павлов", null, "+79001110008" },
                    { 9, "ул. Советская, 9", "Артем", "Семенов", "Олегович", "+79001110009" },
                    { 10, "ул. Дачная, 10", "Владимир", "Федоров", "Дмитриевич", "+79001110010" }
                });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "Id", "Address", "ClosingTime", "Name", "OpeningTime", "Rating" },
                values: new object[,]
                {
                    { 1, "ул. Победы, 10", new TimeOnly(23, 0, 0), "Додо", new TimeOnly(8, 0, 0), 4.7m },
                    { 2, "ул. Ленина, 25", new TimeOnly(23, 30, 0), "Тануки", new TimeOnly(10, 0, 0), 4.8m },
                    { 3, "пр. Юных Пионеров, 1", new TimeOnly(22, 0, 0), "Бургер Клаб", new TimeOnly(10, 0, 0), 4.2m },
                    { 4, "ул. Садовая, 5", new TimeOnly(23, 0, 0), "Перчини", new TimeOnly(11, 0, 0), 4.9m },
                    { 5, "Московское шоссе, 15", new TimeOnly(23, 59, 0), "Вкусно и точка", new TimeOnly(7, 0, 0), 4.5m },
                    { 6, "ул. Гагарина, 80", new TimeOnly(22, 0, 0), "СушиВесла", new TimeOnly(10, 0, 0), 4.1m },
                    { 7, "ул. Куйбышева, 4", new TimeOnly(23, 0, 0), "МясоRoob", new TimeOnly(12, 0, 0), 4.6m },
                    { 8, "ул. Полевая, 12", new TimeOnly(21, 0, 0), "Шоколадница", new TimeOnly(8, 30, 0), 4.3m },
                    { 9, "ул. Стара-Загора, 100", new TimeOnly(22, 0, 0), "ФоБо", new TimeOnly(10, 0, 0), 4.4m },
                    { 10, "ул. Советской Армии, 30", new TimeOnly(23, 0, 0), "Папа Джонс", new TimeOnly(9, 0, 0), 4.6m }
                });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "CategoryId", "Description", "Name", "Price", "RestaurantId", "WeightGrams" },
                values: new object[,]
                {
                    { 1, 1, null, "Пепперони", 550m, 1, 450 },
                    { 2, 8, null, "Морс Клюква", 150m, 1, 500 },
                    { 3, 9, null, "Омлет с сыром", 260m, 1, 210 },
                    { 4, 2, null, "Филадельфия", 620m, 2, 280 },
                    { 5, 2, null, "Калифорния", 540m, 2, 260 },
                    { 6, 8, null, "Зеленый чай", 120m, 2, 400 },
                    { 7, 3, null, "Чизбургер Премиум", 420m, 3, 320 },
                    { 8, 5, null, "Цезарь с курицей", 380m, 4, 220 },
                    { 9, 6, null, "Карбонара", 470m, 4, 300 },
                    { 10, 3, null, "Гранд Де Люкс", 230m, 5, 250 },
                    { 11, 2, null, "Запеченный с лососем", 460m, 6, 290 },
                    { 12, 10, null, "Стейк Рибай", 1450m, 7, 350 },
                    { 13, 10, null, "Овощи гриль", 320m, 7, 200 },
                    { 14, 7, null, "Чизкейк Нью-Йорк", 290m, 8, 150 },
                    { 15, 8, null, "Капучино", 210m, 8, 300 },
                    { 16, 9, null, "Сырники со сметаной", 310m, 8, 200 },
                    { 17, 4, null, "Суп Фо Бо", 490m, 9, 600 },
                    { 18, 1, null, "Супер Папа", 690m, 10, 520 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "CustomerId", "DeliveredAt", "RestaurantId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 9, 2, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 9, 2, 12, 40, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 2, new DateTime(2026, 9, 5, 13, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 9, 5, 13, 35, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 3, new DateTime(2026, 9, 8, 19, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 9, 8, 19, 50, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 4, new DateTime(2026, 9, 10, 14, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2026, 9, 10, 14, 25, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 5, new DateTime(2026, 9, 12, 15, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2026, 9, 12, 15, 30, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 6, new DateTime(2026, 9, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 9, 15, 18, 20, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 7, new DateTime(2026, 9, 18, 20, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2026, 9, 18, 20, 35, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 8, new DateTime(2026, 9, 20, 12, 0, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2026, 9, 20, 12, 30, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 9, new DateTime(2026, 9, 22, 13, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2026, 9, 22, 13, 40, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 10, new DateTime(2026, 9, 24, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2026, 9, 24, 14, 30, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 11, new DateTime(2026, 9, 3, 11, 0, 0, 0, DateTimeKind.Unspecified), 7, new DateTime(2026, 9, 3, 11, 15, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 12, new DateTime(2026, 9, 14, 12, 0, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2026, 9, 14, 12, 35, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 13, new DateTime(2026, 9, 25, 9, 0, 0, 0, DateTimeKind.Unspecified), 9, new DateTime(2026, 9, 25, 9, 25, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 14, new DateTime(2026, 9, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), 9, new DateTime(2026, 9, 7, 10, 30, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 15, new DateTime(2026, 9, 16, 11, 0, 0, 0, DateTimeKind.Unspecified), 10, new DateTime(2026, 9, 16, 11, 35, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 16, new DateTime(2026, 9, 21, 17, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 9, 21, 17, 30, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 17, new DateTime(2026, 9, 26, 13, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2026, 9, 26, 13, 30, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 18, new DateTime(2026, 9, 27, 15, 0, 0, 0, DateTimeKind.Unspecified), 7, new DateTime(2026, 9, 27, 15, 45, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 19, new DateTime(2026, 9, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2026, 9, 28, 18, 40, 0, 0, DateTimeKind.Unspecified), 10 },
                    { 20, new DateTime(2026, 9, 29, 12, 0, 0, 0, DateTimeKind.Unspecified), 4, null, 5 }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "DishId", "OrderId", "Quantity" },
                values: new object[,]
                {
                    { 1, 12, 1, 2 },
                    { 2, 13, 1, 1 },
                    { 3, 12, 2, 1 },
                    { 4, 13, 3, 3 },
                    { 5, 4, 4, 2 },
                    { 6, 6, 4, 1 },
                    { 7, 4, 5, 1 },
                    { 8, 4, 6, 2 },
                    { 9, 5, 6, 1 },
                    { 10, 5, 7, 2 },
                    { 11, 8, 8, 2 },
                    { 12, 9, 9, 2 },
                    { 13, 9, 10, 1 },
                    { 14, 1, 11, 1 },
                    { 15, 2, 11, 2 },
                    { 16, 1, 12, 1 },
                    { 17, 3, 13, 2 },
                    { 18, 14, 14, 1 },
                    { 19, 16, 14, 1 },
                    { 20, 15, 15, 2 },
                    { 21, 7, 16, 2 },
                    { 22, 11, 17, 2 },
                    { 23, 17, 18, 1 },
                    { 24, 18, 19, 1 },
                    { 25, 10, 20, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_CategoryId",
                table: "Dishes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_RestaurantId",
                table: "Dishes",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_DishId",
                table: "OrderItems",
                column: "DishId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_RestaurantId",
                table: "Orders",
                column: "RestaurantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Dishes");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Restaurants");
        }
    }
}
