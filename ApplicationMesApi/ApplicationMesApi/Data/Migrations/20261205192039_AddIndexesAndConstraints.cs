using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationMesApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesAndConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_WIP_Enabled",
                table: "WIP",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_WIP_Operation",
                table: "WIP",
                column: "Operation");

            migrationBuilder.CreateIndex(
                name: "IX_WIP_Status",
                table: "WIP",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WIP_Updated",
                table: "WIP",
                column: "Updated");

            migrationBuilder.CreateIndex(
                name: "IX_WIP_WorkOrder",
                table: "WIP",
                column: "WorkOrder");

            migrationBuilder.AddCheckConstraint(
                name: "CK_WIP_PartNumber_NotBlank",
                table: "WIP",
                sql: "LEN(LTRIM(RTRIM([PartNumber]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_WIP_SerialNumber_NotBlank",
                table: "WIP",
                sql: "LEN(LTRIM(RTRIM([SerialNumber]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_WIP_UpdatedBy_NotBlank",
                table: "WIP",
                sql: "LEN(LTRIM(RTRIM([UpdatedBy]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_WIP_WorkOrder_NotBlank",
                table: "WIP",
                sql: "LEN(LTRIM(RTRIM([WorkOrder]))) > 0");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterial_Enabled",
                table: "RawMaterial",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterial_Updated",
                table: "RawMaterial",
                column: "Updated");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RawMaterial_Description_NotBlank",
                table: "RawMaterial",
                sql: "LEN(LTRIM(RTRIM([Description]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RawMaterial_PartNumber_NotBlank",
                table: "RawMaterial",
                sql: "LEN(LTRIM(RTRIM([PartNumber]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RawMaterial_UpdatedBy_NotBlank",
                table: "RawMaterial",
                sql: "LEN(LTRIM(RTRIM([UpdatedBy]))) > 0");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_Enabled",
                table: "Customer",
                column: "Enabled");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_Name",
                table: "Customer",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_Updated",
                table: "Customer",
                column: "Updated");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Customer_CustomerCode_NotBlank",
                table: "Customer",
                sql: "LEN(LTRIM(RTRIM([CustomerCode]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Customer_Name_NotBlank",
                table: "Customer",
                sql: "LEN(LTRIM(RTRIM([Name]))) > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Customer_UpdatedBy_NotBlank",
                table: "Customer",
                sql: "LEN(LTRIM(RTRIM([UpdatedBy]))) > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WIP_Enabled",
                table: "WIP");

            migrationBuilder.DropIndex(
                name: "IX_WIP_Operation",
                table: "WIP");

            migrationBuilder.DropIndex(
                name: "IX_WIP_Status",
                table: "WIP");

            migrationBuilder.DropIndex(
                name: "IX_WIP_Updated",
                table: "WIP");

            migrationBuilder.DropIndex(
                name: "IX_WIP_WorkOrder",
                table: "WIP");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WIP_PartNumber_NotBlank",
                table: "WIP");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WIP_SerialNumber_NotBlank",
                table: "WIP");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WIP_UpdatedBy_NotBlank",
                table: "WIP");

            migrationBuilder.DropCheckConstraint(
                name: "CK_WIP_WorkOrder_NotBlank",
                table: "WIP");

            migrationBuilder.DropIndex(
                name: "IX_RawMaterial_Enabled",
                table: "RawMaterial");

            migrationBuilder.DropIndex(
                name: "IX_RawMaterial_Updated",
                table: "RawMaterial");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RawMaterial_Description_NotBlank",
                table: "RawMaterial");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RawMaterial_PartNumber_NotBlank",
                table: "RawMaterial");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RawMaterial_UpdatedBy_NotBlank",
                table: "RawMaterial");

            migrationBuilder.DropIndex(
                name: "IX_Customer_Enabled",
                table: "Customer");

            migrationBuilder.DropIndex(
                name: "IX_Customer_Name",
                table: "Customer");

            migrationBuilder.DropIndex(
                name: "IX_Customer_Updated",
                table: "Customer");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Customer_CustomerCode_NotBlank",
                table: "Customer");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Customer_Name_NotBlank",
                table: "Customer");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Customer_UpdatedBy_NotBlank",
                table: "Customer");
        }
    }
}
