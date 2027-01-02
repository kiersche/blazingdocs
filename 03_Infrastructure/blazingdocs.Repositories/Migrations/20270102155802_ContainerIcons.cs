using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace blazingdocs.Repositories.Migrations;

/// <inheritdoc />
public partial class _20270102155802_ContainerIcons : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Icon",
            table: "PhysicalDocumentContainers",
            type: "text",
            nullable: false,
            defaultValue: "box");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Icon",
            table: "PhysicalDocumentContainers");
    }
}
