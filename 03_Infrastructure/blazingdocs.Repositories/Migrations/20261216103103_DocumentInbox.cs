using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace blazingdocs.Repositories.Migrations;

/// <inheritdoc />
public partial class _20261216103103_DocumentInbox : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_PropertyFields_DocumentTypes_DocumentTypeId",
            table: "PropertyFields");

        migrationBuilder.DropIndex(
            name: "IX_Properties_DocumentId",
            table: "Properties");

        migrationBuilder.AlterColumn<int>(
            name: "DocumentTypeId",
            table: "PropertyFields",
            type: "integer",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "PropertyFieldId",
            table: "PropertyFields",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer")
            .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        migrationBuilder.AddColumn<int>(
            name: "DisplayOrder",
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

        migrationBuilder.AlterColumn<int>(
            name: "DocumentTypeId",
            table: "DocumentTypes",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer")
            .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        // START WITH alone does not advance an existing identity sequence.
        migrationBuilder.Sql("""
            ALTER TABLE "DocumentTypes" ALTER COLUMN "DocumentTypeId" RESTART WITH 100;
            ALTER TABLE "PropertyFields" ALTER COLUMN "PropertyFieldId" RESTART WITH 100;
            ALTER SEQUENCE "DocumentTypes_DocumentTypeId_seq" START WITH 100 MINVALUE 100;
            ALTER SEQUENCE "PropertyFields_PropertyFieldId_seq" START WITH 100 MINVALUE 100;
            """);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ReviewedAt",
            table: "Documents",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "PropertyFieldOverrides",
            columns: table => new
            {
                DocumentTypeId = table.Column<int>(type: "integer", nullable: false),
                PropertyFieldId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: true),
                IsRecommended = table.Column<bool>(type: "boolean", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PropertyFieldOverrides", x => new { x.DocumentTypeId, x.PropertyFieldId });
                table.ForeignKey(
                    name: "FK_PropertyFieldOverrides_DocumentTypes_DocumentTypeId",
                    column: x => x.DocumentTypeId,
                    principalTable: "DocumentTypes",
                    principalColumn: "DocumentTypeId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PropertyFieldOverrides_PropertyFields_PropertyFieldId",
                    column: x => x.PropertyFieldId,
                    principalTable: "PropertyFields",
                    principalColumn: "PropertyFieldId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "DocumentTypes",
            columns: new[] { "DocumentTypeId", "Name", "ParentId" },
            values: new object[,]
            {
                { 1, "Dokument", null },
                { 2, "Korrespondenz", 1 },
                { 4, "Vertrag", 1 },
                { 5, "Zeugnis", 1 }
            });

        migrationBuilder.InsertData(
            table: "PropertyFields",
            columns: new[] { "PropertyFieldId", "DisplayOrder", "DocumentTypeId", "IsRecommended", "Name", "PropertyType" },
            values: new object[,]
            {
                { 1, 10, 1, false, "Titel", 0 },
                { 2, 20, 1, false, "Dokumentdatum", 4 },
                { 3, 1000, 1, false, "Notizen", 0 }
            });

        migrationBuilder.InsertData(
            table: "DocumentTypes",
            columns: new[] { "DocumentTypeId", "Name", "ParentId" },
            values: new object[] { 3, "Rechnung", 2 });

        migrationBuilder.InsertData(
            table: "PropertyFields",
            columns: new[] { "PropertyFieldId", "DisplayOrder", "DocumentTypeId", "IsRecommended", "Name", "PropertyType" },
            values: new object[,]
            {
                { 4, 30, 2, false, "Absender", 0 },
                { 5, 40, 2, false, "Empfänger", 0 },
                { 9, 30, 4, false, "Vertragsnummer", 0 },
                { 10, 40, 4, false, "Vertragsbeginn", 4 },
                { 11, 50, 4, false, "Vertragsende", 4 },
                { 12, 30, 5, false, "Aussteller", 0 }
            });

        migrationBuilder.InsertData(
            table: "PropertyFieldOverrides",
            columns: new[] { "DocumentTypeId", "PropertyFieldId", "DisplayOrder", "IsRecommended", "Name" },
            values: new object[,]
            {
                { 3, 2, 35, true, "Rechnungsdatum" },
                { 3, 4, null, true, "Rechnungssteller" },
                { 3, 5, null, null, "Rechnungsempfänger" }
            });

        migrationBuilder.InsertData(
            table: "PropertyFields",
            columns: new[] { "PropertyFieldId", "DisplayOrder", "DocumentTypeId", "IsRecommended", "Name", "PropertyType" },
            values: new object[,]
            {
                { 6, 50, 3, true, "Rechnungsnummer", 0 },
                { 7, 60, 3, true, "Rechnungsbetrag", 3 },
                { 8, 70, 3, false, "Fälligkeitsdatum", 4 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Properties_DocumentId_PropertyFieldId",
            table: "Properties",
            columns: new[] { "DocumentId", "PropertyFieldId" },
            unique: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_DocumentTypes_Root",
            table: "DocumentTypes",
            sql: "(\"DocumentTypeId\" = 1) = (\"ParentId\" IS NULL) AND \"DocumentTypeId\" IS DISTINCT FROM \"ParentId\" ");

        migrationBuilder.CreateIndex(
            name: "IX_PropertyFieldOverrides_PropertyFieldId",
            table: "PropertyFieldOverrides",
            column: "PropertyFieldId");

        migrationBuilder.AddForeignKey(
            name: "FK_PropertyFields_DocumentTypes_DocumentTypeId",
            table: "PropertyFields",
            column: "DocumentTypeId",
            principalTable: "DocumentTypes",
            principalColumn: "DocumentTypeId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER SEQUENCE "DocumentTypes_DocumentTypeId_seq" MINVALUE 1 START WITH 1;
            ALTER SEQUENCE "PropertyFields_PropertyFieldId_seq" MINVALUE 1 START WITH 1;
            """);

        migrationBuilder.DropForeignKey(
            name: "FK_PropertyFields_DocumentTypes_DocumentTypeId",
            table: "PropertyFields");

        migrationBuilder.DropTable(
            name: "PropertyFieldOverrides");

        migrationBuilder.DropIndex(
            name: "IX_Properties_DocumentId_PropertyFieldId",
            table: "Properties");

        migrationBuilder.DropCheckConstraint(
            name: "CK_DocumentTypes_Root",
            table: "DocumentTypes");

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "PropertyFields",
            keyColumn: "PropertyFieldId",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "DocumentTypes",
            keyColumn: "DocumentTypeId",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "DocumentTypes",
            keyColumn: "DocumentTypeId",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "DocumentTypes",
            keyColumn: "DocumentTypeId",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "DocumentTypes",
            keyColumn: "DocumentTypeId",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "DocumentTypes",
            keyColumn: "DocumentTypeId",
            keyValue: 1);

        migrationBuilder.DropColumn(
            name: "DisplayOrder",
            table: "PropertyFields");

        migrationBuilder.DropColumn(
            name: "IsRecommended",
            table: "PropertyFields");

        migrationBuilder.DropColumn(
            name: "ReviewedAt",
            table: "Documents");

        migrationBuilder.AlterColumn<int>(
            name: "DocumentTypeId",
            table: "PropertyFields",
            type: "integer",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.AlterColumn<int>(
            name: "PropertyFieldId",
            table: "PropertyFields",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
            .OldAnnotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        migrationBuilder.AlterColumn<int>(
            name: "DocumentTypeId",
            table: "DocumentTypes",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
            .OldAnnotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        migrationBuilder.CreateIndex(
            name: "IX_Properties_DocumentId",
            table: "Properties",
            column: "DocumentId");

        migrationBuilder.AddForeignKey(
            name: "FK_PropertyFields_DocumentTypes_DocumentTypeId",
            table: "PropertyFields",
            column: "DocumentTypeId",
            principalTable: "DocumentTypes",
            principalColumn: "DocumentTypeId");
    }
}
