using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GLMSInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveServiceRequestStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "ServiceRequests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ServiceRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
