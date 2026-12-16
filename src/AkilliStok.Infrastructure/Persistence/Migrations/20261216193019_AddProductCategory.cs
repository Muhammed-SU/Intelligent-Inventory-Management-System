using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AkilliStok.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "Products",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Existing products need a valid category before the foreign key is created.
            // Create a default "Genel" category, but only if there are products to move.
            migrationBuilder.Sql("""
                INSERT INTO "Categories" ("Id", "Name", "Description", "CreatedAt")
                SELECT '01900000-0000-7000-8000-000000000001', 'Genel', 'Kategorisi atanmamış ürünler', now()
                WHERE EXISTS (SELECT 1 FROM "Products");
                """);

            migrationBuilder.Sql("""
                UPDATE "Products"
                SET "CategoryId" = '01900000-0000-7000-8000-000000000001'
                WHERE "CategoryId" = '00000000-0000-0000-0000-000000000000';
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Products");

            migrationBuilder.Sql("""
                DELETE FROM "Categories" WHERE "Id" = '01900000-0000-7000-8000-000000000001';
                """);
        }
    }
}
