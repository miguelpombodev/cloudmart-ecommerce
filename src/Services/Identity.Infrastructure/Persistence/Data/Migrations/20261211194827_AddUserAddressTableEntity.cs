using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Infrastructure.Persistence.Data.Migrations;

/// <inheritdoc />
public partial class AddUserAddressTableEntity : Migration
{
  /// <inheritdoc />
  protected override void Up(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.CreateTable(
      name: "users_addresses",
      schema: "identity",
      columns: table => new
      {
        Id = table.Column<Guid>(type: "uuid", nullable: false),
        UserId = table.Column<Guid>(type: "uuid", nullable: false),
        address_street = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
        address_number = table.Column<int>(type: "integer", maxLength: 500, nullable: false),
        address_neighborhood = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
        address_city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
        address_zipcode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
        address_is_primary = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
        created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
        CreatedBy = table.Column<string>(type: "text", nullable: true),
        update_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
        UpdatedBy = table.Column<string>(type: "text", nullable: true)
      },
      constraints: table =>
      {
        table.PrimaryKey("PK_users_addresses", x => x.Id);
        table.ForeignKey(
          name: "FK_users_addresses_users_UserId",
          column: x => x.UserId,
          principalSchema: "identity",
          principalTable: "users",
          principalColumn: "Id",
          onDelete: ReferentialAction.Cascade);
      });

    migrationBuilder.CreateIndex(
      name: "IX_users_addresses_UserId",
      schema: "identity",
      table: "users_addresses",
      column: "UserId",
      unique: true);
  }

  /// <inheritdoc />
  protected override void Down(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.DropTable(
      name: "users_addresses",
      schema: "identity");
  }
}
