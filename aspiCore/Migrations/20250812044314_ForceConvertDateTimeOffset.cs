using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aspiCore.Migrations
{
    /// <inheritdoc />
    public partial class ForceConvertDateTimeOffset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "CreatedAt",
            table: "Comment",
            type: "datetimeoffset",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
