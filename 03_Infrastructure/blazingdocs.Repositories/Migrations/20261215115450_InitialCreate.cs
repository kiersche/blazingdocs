using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace blazingdocs.Repositories.Migrations;

/// <inheritdoc />
public partial class _20261215115450_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                CategoryId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.CategoryId);
            });

        migrationBuilder.CreateTable(
            name: "DocumentTypes",
            columns: table => new
            {
                DocumentTypeId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                ParentId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DocumentTypes", x => x.DocumentTypeId);
                table.ForeignKey(
                    name: "FK_DocumentTypes_DocumentTypes_ParentId",
                    column: x => x.ParentId,
                    principalTable: "DocumentTypes",
                    principalColumn: "DocumentTypeId");
            });

        migrationBuilder.CreateTable(
            name: "PhysicalDocumentContainers",
            columns: table => new
            {
                PhysicalDocumentContainerId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                ParentId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PhysicalDocumentContainers", x => x.PhysicalDocumentContainerId);
                table.ForeignKey(
                    name: "FK_PhysicalDocumentContainers_PhysicalDocumentContainers_Paren~",
                    column: x => x.ParentId,
                    principalTable: "PhysicalDocumentContainers",
                    principalColumn: "PhysicalDocumentContainerId");
            });

        migrationBuilder.CreateTable(
            name: "PropertyValues",
            columns: table => new
            {
                PropertyValueId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TextValue = table.Column<string>(type: "text", nullable: true),
                NumberValue = table.Column<int>(type: "integer", nullable: true),
                FloatValue = table.Column<float>(type: "real", nullable: true),
                MoneyValue = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                DateValue = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                DateTimeValue = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PropertyValues", x => x.PropertyValueId);
            });

        migrationBuilder.CreateTable(
            name: "Documents",
            columns: table => new
            {
                DocumentId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Created = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Modified = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                DocumentTypeId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Documents", x => x.DocumentId);
                table.ForeignKey(
                    name: "FK_Documents_DocumentTypes_DocumentTypeId",
                    column: x => x.DocumentTypeId,
                    principalTable: "DocumentTypes",
                    principalColumn: "DocumentTypeId");
            });

        migrationBuilder.CreateTable(
            name: "PropertyFields",
            columns: table => new
            {
                PropertyFieldId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                PropertyType = table.Column<int>(type: "integer", nullable: false),
                DocumentTypeId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PropertyFields", x => x.PropertyFieldId);
                table.ForeignKey(
                    name: "FK_PropertyFields_DocumentTypes_DocumentTypeId",
                    column: x => x.DocumentTypeId,
                    principalTable: "DocumentTypes",
                    principalColumn: "DocumentTypeId");
            });

        migrationBuilder.CreateTable(
            name: "CategoryDocument",
            columns: table => new
            {
                CategoriesCategoryId = table.Column<int>(type: "integer", nullable: false),
                DocumentsDocumentId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CategoryDocument", x => new { x.CategoriesCategoryId, x.DocumentsDocumentId });
                table.ForeignKey(
                    name: "FK_CategoryDocument_Categories_CategoriesCategoryId",
                    column: x => x.CategoriesCategoryId,
                    principalTable: "Categories",
                    principalColumn: "CategoryId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CategoryDocument_Documents_DocumentsDocumentId",
                    column: x => x.DocumentsDocumentId,
                    principalTable: "Documents",
                    principalColumn: "DocumentId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Files",
            columns: table => new
            {
                FileId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RelativePath = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                OriginalFilename = table.Column<string>(type: "text", nullable: false),
                DocumentId = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Files", x => x.FileId);
                table.ForeignKey(
                    name: "FK_Files_Documents_DocumentId",
                    column: x => x.DocumentId,
                    principalTable: "Documents",
                    principalColumn: "DocumentId");
            });

        migrationBuilder.CreateTable(
            name: "PhysicalDocuments",
            columns: table => new
            {
                PhysicalDocumentId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                IndexInContainer = table.Column<int>(type: "integer", nullable: true),
                PhysicalDocumentContainerId = table.Column<int>(type: "integer", nullable: false),
                DocumentId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PhysicalDocuments", x => x.PhysicalDocumentId);
                table.ForeignKey(
                    name: "FK_PhysicalDocuments_Documents_DocumentId",
                    column: x => x.DocumentId,
                    principalTable: "Documents",
                    principalColumn: "DocumentId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PhysicalDocuments_PhysicalDocumentContainers_PhysicalDocume~",
                    column: x => x.PhysicalDocumentContainerId,
                    principalTable: "PhysicalDocumentContainers",
                    principalColumn: "PhysicalDocumentContainerId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Properties",
            columns: table => new
            {
                PropertyId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PropertyFieldId = table.Column<int>(type: "integer", nullable: false),
                PropertyValueId = table.Column<int>(type: "integer", nullable: true),
                DocumentId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Properties", x => x.PropertyId);
                table.ForeignKey(
                    name: "FK_Properties_Documents_DocumentId",
                    column: x => x.DocumentId,
                    principalTable: "Documents",
                    principalColumn: "DocumentId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Properties_PropertyFields_PropertyFieldId",
                    column: x => x.PropertyFieldId,
                    principalTable: "PropertyFields",
                    principalColumn: "PropertyFieldId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Properties_PropertyValues_PropertyValueId",
                    column: x => x.PropertyValueId,
                    principalTable: "PropertyValues",
                    principalColumn: "PropertyValueId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_CategoryDocument_DocumentsDocumentId",
            table: "CategoryDocument",
            column: "DocumentsDocumentId");

        migrationBuilder.CreateIndex(
            name: "IX_Documents_DocumentTypeId",
            table: "Documents",
            column: "DocumentTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_DocumentTypes_ParentId",
            table: "DocumentTypes",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_Files_DocumentId",
            table: "Files",
            column: "DocumentId");

        migrationBuilder.CreateIndex(
            name: "IX_PhysicalDocumentContainers_ParentId",
            table: "PhysicalDocumentContainers",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_PhysicalDocuments_DocumentId",
            table: "PhysicalDocuments",
            column: "DocumentId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PhysicalDocuments_PhysicalDocumentContainerId",
            table: "PhysicalDocuments",
            column: "PhysicalDocumentContainerId");

        migrationBuilder.CreateIndex(
            name: "IX_Properties_DocumentId",
            table: "Properties",
            column: "DocumentId");

        migrationBuilder.CreateIndex(
            name: "IX_Properties_PropertyFieldId",
            table: "Properties",
            column: "PropertyFieldId");

        migrationBuilder.CreateIndex(
            name: "IX_Properties_PropertyValueId",
            table: "Properties",
            column: "PropertyValueId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PropertyFields_DocumentTypeId",
            table: "PropertyFields",
            column: "DocumentTypeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CategoryDocument");

        migrationBuilder.DropTable(
            name: "Files");

        migrationBuilder.DropTable(
            name: "PhysicalDocuments");

        migrationBuilder.DropTable(
            name: "Properties");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "PhysicalDocumentContainers");

        migrationBuilder.DropTable(
            name: "Documents");

        migrationBuilder.DropTable(
            name: "PropertyFields");

        migrationBuilder.DropTable(
            name: "PropertyValues");

        migrationBuilder.DropTable(
            name: "DocumentTypes");
    }
}
