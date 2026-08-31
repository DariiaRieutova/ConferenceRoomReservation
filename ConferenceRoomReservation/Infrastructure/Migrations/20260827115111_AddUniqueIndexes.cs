using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConferenceRoomReservation.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Orders");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceRooms_Name",
                table: "ConferenceRooms",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AddedServices_Name",
                table: "AddedServices",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ConferenceRooms_Name",
                table: "ConferenceRooms");

            migrationBuilder.DropIndex(
                name: "IX_AddedServices_Name",
                table: "AddedServices");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Orders",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
