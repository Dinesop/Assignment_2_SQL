using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WeatherData.Data.Migrations;

/// <inheritdoc />
public partial class _20261130110711_UpdatedModelBuilder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "StationName",
            table: "WeatherDataPoints",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "DataSource",
            table: "WeatherDataPoints",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.CreateIndex(
            name: "IX_WeatherDataPoints_Id",
            table: "WeatherDataPoints",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WeatherDataPoints_StationName_Timestamp",
            table: "WeatherDataPoints",
            columns: new[] { "StationName", "Timestamp" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_WeatherDataPoints_Id",
            table: "WeatherDataPoints");

        migrationBuilder.DropIndex(
            name: "IX_WeatherDataPoints_StationName_Timestamp",
            table: "WeatherDataPoints");

        migrationBuilder.AlterColumn<string>(
            name: "StationName",
            table: "WeatherDataPoints",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "DataSource",
            table: "WeatherDataPoints",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50);
    }
}
