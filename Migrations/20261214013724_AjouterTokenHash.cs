using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonAPI.Migrations;

/// <inheritdoc />
public partial class _20261214013724_AjouterTokenHash : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "TokenHash",
            table: "RefreshTokens",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "TokenHash",
            table: "RefreshTokens");
    }
}
