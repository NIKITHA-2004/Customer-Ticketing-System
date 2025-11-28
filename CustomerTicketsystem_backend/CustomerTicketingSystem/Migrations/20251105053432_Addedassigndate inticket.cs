using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerTicketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class Addedassigndateinticket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedDate",
                table: "Tickets",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedDate",
                table: "Tickets");
        }
    }
}
