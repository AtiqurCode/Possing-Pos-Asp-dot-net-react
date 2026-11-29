using Microsoft.EntityFrameworkCore.Migrations;
using Possing.Data;

#nullable disable

namespace Possing.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DemoCatalog.Apply(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DemoCatalog.Remove(migrationBuilder);
        }
    }
}
