using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ratel_backend_creatures.DAO.Migrations;

/// <inheritdoc />
public partial class _20261211193110_UniqueRevokedEvents : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_SessionEventDbo_SessionId",
            table: "SessionEventDbo");

        migrationBuilder.CreateIndex(
            name: "IX_SessionEventDbo_Id",
            table: "SessionEventDbo",
            column: "Id");

        migrationBuilder.CreateIndex(
            name: "IX_SessionEventDbo_SessionId",
            table: "SessionEventDbo",
            column: "SessionId",
            unique: true,
            filter: "\"Type\" = 2");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_SessionEventDbo_Id",
            table: "SessionEventDbo");

        migrationBuilder.DropIndex(
            name: "IX_SessionEventDbo_SessionId",
            table: "SessionEventDbo");

        migrationBuilder.CreateIndex(
            name: "IX_SessionEventDbo_SessionId",
            table: "SessionEventDbo",
            column: "SessionId");
    }
}
