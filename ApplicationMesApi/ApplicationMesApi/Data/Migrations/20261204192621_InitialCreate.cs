using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationMesApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(100)", nullable: false),
                    CustomerCode = table.Column<string>(type: "varchar(50)", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RawMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartNumber = table.Column<string>(type: "varchar(50)", nullable: false),
                    Description = table.Column<string>(type: "varchar(200)", nullable: false),
                    OnHandQty = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    UnitOfMeasure = table.Column<string>(type: "varchar(10)", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawMaterial", x => x.Id);
                    table.CheckConstraint("CK_RawMaterial_OnHandQty", "[OnHandQty] >= 0");
                    table.CheckConstraint("CK_RawMaterial_UnitOfMeasure", "[UnitOfMeasure] IN ('EA','KG','M')");
                });

            migrationBuilder.CreateTable(
                name: "WIP",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SerialNumber = table.Column<string>(type: "varchar(50)", nullable: false),
                    WorkOrder = table.Column<string>(type: "varchar(50)", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    PartNumber = table.Column<string>(type: "varchar(50)", nullable: false),
                    Operation = table.Column<string>(type: "varchar(20)", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedBy = table.Column<string>(type: "varchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WIP", x => x.Id);
                    table.CheckConstraint("CK_WIP_Operation", "[Operation] IN ('Assembly','Test','Packing')");
                    table.CheckConstraint("CK_WIP_Status", "[Status] IN ('In Process','On Hold','Completed')");
                    table.ForeignKey(
                        name: "FK_WIP_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WIPRawMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WipId = table.Column<int>(type: "int", nullable: false),
                    RawMaterialId = table.Column<int>(type: "int", nullable: false),
                    QuantityUsed = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WIPRawMaterial", x => x.Id);
                    table.CheckConstraint("CK_WIPRawMaterial_QuantityUsed", "[QuantityUsed] > 0");
                    table.ForeignKey(
                        name: "FK_WIPRawMaterial_RawMaterial_RawMaterialId",
                        column: x => x.RawMaterialId,
                        principalTable: "RawMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPRawMaterial_WIP_WipId",
                        column: x => x.WipId,
                        principalTable: "WIP",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customer_CustomerCode",
                table: "Customer",
                column: "CustomerCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterial_PartNumber",
                table: "RawMaterial",
                column: "PartNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIP_CustomerId",
                table: "WIP",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_WIP_SerialNumber",
                table: "WIP",
                column: "SerialNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPRawMaterial_RawMaterialId",
                table: "WIPRawMaterial",
                column: "RawMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPRawMaterial_WipId_RawMaterialId",
                table: "WIPRawMaterial",
                columns: new[] { "WipId", "RawMaterialId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WIPRawMaterial");

            migrationBuilder.DropTable(
                name: "RawMaterial");

            migrationBuilder.DropTable(
                name: "WIP");

            migrationBuilder.DropTable(
                name: "Customer");
        }
    }
}
