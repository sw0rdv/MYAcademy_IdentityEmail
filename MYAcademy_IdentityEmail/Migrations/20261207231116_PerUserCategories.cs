using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MYAcademy_IdentityEmail.Migrations
{
    /// <inheritdoc />
    public partial class PerUserCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Categories_CategoryId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_CategoryId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Messages");

            migrationBuilder.AddColumn<int>(
                name: "ReceiverCategoryId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SenderCategoryId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReceiverCategoryId",
                table: "Messages",
                column: "ReceiverCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderCategoryId",
                table: "Messages",
                column: "SenderCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Categories_ReceiverCategoryId",
                table: "Messages",
                column: "ReceiverCategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Categories_SenderCategoryId",
                table: "Messages",
                column: "SenderCategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Categories_ReceiverCategoryId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Categories_SenderCategoryId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ReceiverCategoryId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_SenderCategoryId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "ReceiverCategoryId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "SenderCategoryId",
                table: "Messages");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_CategoryId",
                table: "Messages",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Categories_CategoryId",
                table: "Messages",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
