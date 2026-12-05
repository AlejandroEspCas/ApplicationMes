using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationMesApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredProcedures : Migration
    {
        private const string ScriptResource = "ApplicationMesApi.Sql.stored-procedures.sql";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var batch in EmbeddedSql.SplitBatches(EmbeddedSql.Load(ScriptResource)))
            {
                // CREATE PROCEDURE must be the first statement in a batch, but an
                // idempotent script wraps each operation in IF NOT EXISTS ... BEGIN.
                // Executing the batch as dynamic SQL keeps both cases valid.
                migrationBuilder.Sql($"EXEC (N'{batch.Replace("'", "''")}');");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DROP PROCEDURE IF EXISTS dbo.usp_WipMaterial_Remove;
DROP PROCEDURE IF EXISTS dbo.usp_WipMaterial_Assign;
DROP PROCEDURE IF EXISTS dbo.usp_WipMaterial_Exists;
DROP PROCEDURE IF EXISTS dbo.usp_WipMaterial_GetById;
DROP PROCEDURE IF EXISTS dbo.usp_WipMaterial_GetAll;
DROP PROCEDURE IF EXISTS dbo.usp_Wip_Delete;
DROP PROCEDURE IF EXISTS dbo.usp_Wip_SetEnabled;
DROP PROCEDURE IF EXISTS dbo.usp_Wip_Update;
DROP PROCEDURE IF EXISTS dbo.usp_Wip_Create;
DROP PROCEDURE IF EXISTS dbo.usp_Wip_GetBySerialNumber;
DROP PROCEDURE IF EXISTS dbo.usp_Wip_GetById;
DROP PROCEDURE IF EXISTS dbo.usp_Wip_GetAll;
DROP PROCEDURE IF EXISTS dbo.usp_RawMaterial_Delete;
DROP PROCEDURE IF EXISTS dbo.usp_RawMaterial_SetEnabled;
DROP PROCEDURE IF EXISTS dbo.usp_RawMaterial_Update;
DROP PROCEDURE IF EXISTS dbo.usp_RawMaterial_Create;
DROP PROCEDURE IF EXISTS dbo.usp_RawMaterial_GetByPartNumber;
DROP PROCEDURE IF EXISTS dbo.usp_RawMaterial_GetById;
DROP PROCEDURE IF EXISTS dbo.usp_RawMaterial_GetAll;
DROP PROCEDURE IF EXISTS dbo.usp_Customer_Delete;
DROP PROCEDURE IF EXISTS dbo.usp_Customer_SetEnabled;
DROP PROCEDURE IF EXISTS dbo.usp_Customer_Update;
DROP PROCEDURE IF EXISTS dbo.usp_Customer_Create;
DROP PROCEDURE IF EXISTS dbo.usp_Customer_GetByCode;
DROP PROCEDURE IF EXISTS dbo.usp_Customer_GetById;
DROP PROCEDURE IF EXISTS dbo.usp_Customer_GetAll;");
        }
    }
}
