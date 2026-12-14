using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonAPI.Migrations;

/// <inheritdoc />
public partial class _20261214020116_SupprimerAncienToken : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Token",
            table: "RefreshTokens");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Token",
            table: "RefreshTokens",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }
}
