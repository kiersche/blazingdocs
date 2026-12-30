using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace blazingdocs.Repositories.Migrations;

/// <inheritdoc />
public partial class _20261230220049_IndependentPropertyFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DO $check$
            DECLARE duplicate_ids text;
            BEGIN
                SELECT string_agg("PropertyFieldId"::text, ', ' ORDER BY "PropertyFieldId")
                INTO duplicate_ids FROM "PropertyFields"
                GROUP BY lower(btrim("Name")) HAVING count(*) > 1 LIMIT 1;
                IF duplicate_ids IS NOT NULL THEN
                    RAISE EXCEPTION 'Doppelter Feldname bei Feld-IDs %. Bitte vor der Migration umbenennen.', duplicate_ids;
                END IF;
            END $check$;
            """);

        migrationBuilder.AddColumn<string>(
            name: "NormalizedName",
            table: "PropertyFields",
            type: "text",
            nullable: true,
            computedColumnSql: "lower(btrim(\"Name\"))",
            stored: true);

        migrationBuilder.CreateTable(
            name: "DocumentTypePropertyFields",
            columns: table => new
            {
                DocumentTypeId = table.Column<int>(type: "integer", nullable: false),
                PropertyFieldId = table.Column<int>(type: "integer", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: true),
                IsRecommended = table.Column<bool>(type: "boolean", nullable: false),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DocumentTypePropertyFields", x => new { x.DocumentTypeId, x.PropertyFieldId });
                table.ForeignKey(
                    name: "FK_DocumentTypePropertyFields_DocumentTypes_DocumentTypeId",
                    column: x => x.DocumentTypeId,
                    principalTable: "DocumentTypes",
                    principalColumn: "DocumentTypeId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DocumentTypePropertyFields_PropertyFields_PropertyFieldId",
                    column: x => x.PropertyFieldId,
                    principalTable: "PropertyFields",
                    principalColumn: "PropertyFieldId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.Sql("""
            INSERT INTO "DocumentTypePropertyFields" ("DocumentTypeId", "PropertyFieldId", "DisplayOrder", "IsRecommended")
            SELECT "DocumentTypeId", "PropertyFieldId", "DisplayOrder", "IsRecommended" FROM "PropertyFields";
            """);

        migrationBuilder.DropForeignKey(
            name: "FK_PropertyFields_DocumentTypes_DocumentTypeId",
            table: "PropertyFields");

        migrationBuilder.DropIndex(
            name: "IX_PropertyFields_DocumentTypeId",
            table: "PropertyFields");

        migrationBuilder.DropColumn(
            name: "DisplayOrder",
            table: "PropertyFields");

        migrationBuilder.DropColumn(
            name: "DocumentTypeId",
            table: "PropertyFields");

        migrationBuilder.DropColumn(
            name: "IsRecommended",
            table: "PropertyFields");

        migrationBuilder.CreateIndex(
            name: "IX_PropertyFields_NormalizedName",
            table: "PropertyFields",
            column: "NormalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DocumentTypePropertyFields_PropertyFieldId",
            table: "DocumentTypePropertyFields",
            column: "PropertyFieldId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DO $check$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM "PropertyFields" f LEFT JOIN "DocumentTypePropertyFields" a USING ("PropertyFieldId")
                    GROUP BY f."PropertyFieldId"
                    HAVING count(a."DocumentTypeId") <> 1 OR count(a."DisplayName") > 0
                ) THEN
                    RAISE EXCEPTION 'Die Feldzuordnungen lassen sich nicht verlustfrei zurückführen.';
                END IF;
            END $check$;
            """);

        migrationBuilder.DropIndex(
            name: "IX_PropertyFields_NormalizedName",
            table: "PropertyFields");

        migrationBuilder.DropColumn(
            name: "NormalizedName",
            table: "PropertyFields");

        migrationBuilder.AddColumn<int>(
            name: "DisplayOrder",
            table: "PropertyFields",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "DocumentTypeId",
            table: "PropertyFields",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<bool>(
            name: "IsRecommended",
            table: "PropertyFields",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.Sql("""
            UPDATE "PropertyFields" f SET "DocumentTypeId" = a."DocumentTypeId",
                "DisplayOrder" = a."DisplayOrder", "IsRecommended" = a."IsRecommended"
            FROM "DocumentTypePropertyFields" a WHERE f."PropertyFieldId" = a."PropertyFieldId";
            """);

        migrationBuilder.DropTable(name: "DocumentTypePropertyFields");

        migrationBuilder.CreateIndex(
            name: "IX_PropertyFields_DocumentTypeId",
            table: "PropertyFields",
            column: "DocumentTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_PropertyFields_DocumentTypes_DocumentTypeId",
            table: "PropertyFields",
            column: "DocumentTypeId",
            principalTable: "DocumentTypes",
            principalColumn: "DocumentTypeId",
            onDelete: ReferentialAction.Restrict);
    }
}
