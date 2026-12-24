using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Snakk.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    // Raw-SQL migration with no Designer file: the [DbContext]/[Migration] attributes
    // (normally generated in the Designer) are REQUIRED for EF to discover and apply
    // a migration - without them it is silently skipped.
    // IF NOT EXISTS: this migration originally shipped without the attributes, so some
    // databases already have the columns (added out of band) but no history row for it.
    [DbContext(typeof(SnakkDbContext))]
    [Migration("20260623000001_AddViewCountColumns")]
    public partial class AddViewCountColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""ALTER TABLE "Discussion" ADD COLUMN IF NOT EXISTS "ViewCount" bigint NOT NULL DEFAULT 0;""");
            migrationBuilder.Sql("""ALTER TABLE "Space" ADD COLUMN IF NOT EXISTS "ViewCount" bigint NOT NULL DEFAULT 0;""");
            migrationBuilder.Sql("""ALTER TABLE "Hub" ADD COLUMN IF NOT EXISTS "ViewCount" bigint NOT NULL DEFAULT 0;""");
            migrationBuilder.Sql("""ALTER TABLE "Community" ADD COLUMN IF NOT EXISTS "ViewCount" bigint NOT NULL DEFAULT 0;""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""ALTER TABLE "Discussion" DROP COLUMN IF EXISTS "ViewCount";""");
            migrationBuilder.Sql("""ALTER TABLE "Space" DROP COLUMN IF EXISTS "ViewCount";""");
            migrationBuilder.Sql("""ALTER TABLE "Hub" DROP COLUMN IF EXISTS "ViewCount";""");
            migrationBuilder.Sql("""ALTER TABLE "Community" DROP COLUMN IF EXISTS "ViewCount";""");
        }
    }
}
