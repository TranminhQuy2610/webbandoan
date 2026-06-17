using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace webbandoan.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReceiverAddress",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverName",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiverPhone",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ingredients",
                table: "Foods",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FoodID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    ReviewDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewID);
                    table.ForeignKey(
                        name: "FK_Reviews_Foods_FoodID",
                        column: x => x.FoodID,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Cơm" },
                    { 2, "Phở & Bún" },
                    { 3, "Đồ uống" },
                    { 4, "Tráng miệng" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "Address", "Password", "Phone", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Số 1, Quản trị viên", "JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=", "0900000001", "Admin", "Admin" },
                    { 2, "Shipper khu vực 1", "PtGRJ+iS9Yo/Zbwg94Csq0MMQTKqX3QVI+pHONw47IQ=", "0900000002", "Shipper", "shipper1" },
                    { 3, "123 Đường ABC, Quận 1", "5gbjiw2MGbJM8O44CBgxYup81j/3kS27IrXoAyhrREY=", "0900000003", "Customer", "customer1" }
                });

            migrationBuilder.InsertData(
                table: "Foods",
                columns: new[] { "FoodId", "CategoryId", "Description", "FoodName", "ImageUrl", "Ingredients", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Cơm nóng với sườn nướng than hồng, kèm rau sống và nước mắm pha.", "Cơm sườn nướng", "https://images.unsplash.com/photo-1512058564366-18510be2db19?w=400", "Sườn heo, cơm trắng, rau sống, đồ chua", 45000m },
                    { 2, 2, "Phở bò truyền thống với nước dùng ninh xương 12 tiếng, thịt bò tái mềm.", "Phở bò tái", "https://images.unsplash.com/photo-1582878826629-29b7ad1cdc43?w=400", "Bánh phở, thịt bò, hành, ngò, giá đỗ", 55000m },
                    { 3, 2, "Bún chả đúng vị Hà Nội, chả miếng và chả viên nướng than.", "Bún chả Hà Nội", "https://images.unsplash.com/photo-1529692236671-f1f6cf9683ba?w=400", "Bún, chả nướng, nước mắm pha, rau sống", 50000m },
                    { 4, 3, "Trà sữa tự pha với trân châu đường đen dẻo mềm.", "Trà sữa trân châu", "https://images.unsplash.com/photo-1558857563-b371033873b8?w=400", "Trà, sữa, trân châu đường đen", 35000m },
                    { 5, 4, "Bánh flan mềm mịn với lớp caramel đắng nhẹ.", "Bánh flan caramel", "https://images.unsplash.com/photo-1528975604071-b4dc52a2d18c?w=400", "Trứng, sữa, đường, caramel", 20000m },
                    { 6, 1, "Cơm gà Sài Gòn, gà giòn xối mỡ hành phi thơm lừng.", "Cơm gà xối mỡ", "https://images.unsplash.com/photo-1598103442097-8b74394b95c6?w=400", "Gà, cơm trắng, mỡ hành, đồ chua", 42000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_FoodID",
                table: "Reviews",
                column: "FoodID");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserID",
                table: "Reviews",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DeleteData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Foods",
                keyColumn: "FoodId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ReceiverAddress",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ReceiverName",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ReceiverPhone",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Ingredients",
                table: "Foods");
        }
    }
}
