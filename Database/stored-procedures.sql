/*
    Stored procedures used by ApplicationMesApi.

    The script is idempotent (CREATE OR ALTER) and can be run directly in
    SSMS/sqlcmd. The EF migration AddStoredProcedures embeds this file and
    executes every batch (bounded by GO) separately.
*/

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ==========================================================================
   Customer
   ========================================================================== */

CREATE OR ALTER PROCEDURE dbo.usp_Customer_GetAll
    @IncludeDisabled BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
    FROM dbo.Customer
    WHERE @IncludeDisabled = 1 OR Enabled = 1
    ORDER BY Name;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Customer_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
    FROM dbo.Customer
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Customer_GetByCode
    @CustomerCode VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
    FROM dbo.Customer
    WHERE CustomerCode = @CustomerCode;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Customer_Create
    @Name VARCHAR(100),
    @CustomerCode VARCHAR(50),
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Customer (Name, CustomerCode, Enabled, Updated, UpdatedBy)
    VALUES (@Name, @CustomerCode, 1, GETDATE(), @UpdatedBy);

    SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
    FROM dbo.Customer
    WHERE Id = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Customer_Update
    @Id INT,
    @Name VARCHAR(100),
    @CustomerCode VARCHAR(50),
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Customer
    SET Name = @Name,
        CustomerCode = @CustomerCode,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id;

    SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
    FROM dbo.Customer
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Customer_SetEnabled
    @Id INT,
    @Enabled BIT,
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Customer
    SET Enabled = @Enabled,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id;

    SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
    FROM dbo.Customer
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Customer_Delete
    @Id INT,
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Customer
    SET Enabled = 0,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id
      AND Enabled = 1;
END
GO

/* ==========================================================================
   RawMaterial
   ========================================================================== */

CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_GetAll
    @IncludeDisabled BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
    FROM dbo.RawMaterial
    WHERE @IncludeDisabled = 1 OR Enabled = 1
    ORDER BY PartNumber;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
    FROM dbo.RawMaterial
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_GetByPartNumber
    @PartNumber VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
    FROM dbo.RawMaterial
    WHERE PartNumber = @PartNumber;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_Create
    @PartNumber VARCHAR(50),
    @Description VARCHAR(200),
    @OnHandQty DECIMAL(10, 2),
    @UnitOfMeasure VARCHAR(10),
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.RawMaterial (PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy)
    VALUES (@PartNumber, @Description, @OnHandQty, @UnitOfMeasure, 1, GETDATE(), @UpdatedBy);

    SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
    FROM dbo.RawMaterial
    WHERE Id = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_Update
    @Id INT,
    @PartNumber VARCHAR(50),
    @Description VARCHAR(200),
    @OnHandQty DECIMAL(10, 2),
    @UnitOfMeasure VARCHAR(10),
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.RawMaterial
    SET PartNumber = @PartNumber,
        Description = @Description,
        OnHandQty = @OnHandQty,
        UnitOfMeasure = @UnitOfMeasure,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id;

    SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
    FROM dbo.RawMaterial
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_SetEnabled
    @Id INT,
    @Enabled BIT,
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.RawMaterial
    SET Enabled = @Enabled,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id;

    SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
    FROM dbo.RawMaterial
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_Delete
    @Id INT,
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.RawMaterial
    SET Enabled = 0,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id
      AND Enabled = 1;
END
GO

/* ==========================================================================
   WIP
   ========================================================================== */

CREATE OR ALTER PROCEDURE dbo.usp_Wip_GetAll
    @IncludeDisabled BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT w.Id, w.SerialNumber, w.WorkOrder, w.CustomerId, c.Name AS CustomerName,
           w.PartNumber, w.Operation, w.Status, w.Enabled, w.Updated, w.UpdatedBy
    FROM dbo.WIP AS w
    INNER JOIN dbo.Customer AS c ON c.Id = w.CustomerId
    WHERE @IncludeDisabled = 1 OR w.Enabled = 1
    ORDER BY w.SerialNumber;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Wip_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT w.Id, w.SerialNumber, w.WorkOrder, w.CustomerId, c.Name AS CustomerName,
           w.PartNumber, w.Operation, w.Status, w.Enabled, w.Updated, w.UpdatedBy
    FROM dbo.WIP AS w
    INNER JOIN dbo.Customer AS c ON c.Id = w.CustomerId
    WHERE w.Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Wip_GetBySerialNumber
    @SerialNumber VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT w.Id, w.SerialNumber, w.WorkOrder, w.CustomerId, c.Name AS CustomerName,
           w.PartNumber, w.Operation, w.Status, w.Enabled, w.Updated, w.UpdatedBy
    FROM dbo.WIP AS w
    INNER JOIN dbo.Customer AS c ON c.Id = w.CustomerId
    WHERE w.SerialNumber = @SerialNumber;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Wip_Create
    @SerialNumber VARCHAR(50),
    @WorkOrder VARCHAR(50),
    @CustomerId INT,
    @PartNumber VARCHAR(50),
    @Operation VARCHAR(20),
    @Status VARCHAR(20),
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.WIP (SerialNumber, WorkOrder, CustomerId, PartNumber, Operation, Status, Enabled, Updated, UpdatedBy)
    VALUES (@SerialNumber, @WorkOrder, @CustomerId, @PartNumber, @Operation, @Status, 1, GETDATE(), @UpdatedBy);

    SELECT w.Id, w.SerialNumber, w.WorkOrder, w.CustomerId, c.Name AS CustomerName,
           w.PartNumber, w.Operation, w.Status, w.Enabled, w.Updated, w.UpdatedBy
    FROM dbo.WIP AS w
    INNER JOIN dbo.Customer AS c ON c.Id = w.CustomerId
    WHERE w.Id = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Wip_Update
    @Id INT,
    @SerialNumber VARCHAR(50),
    @WorkOrder VARCHAR(50),
    @CustomerId INT,
    @PartNumber VARCHAR(50),
    @Operation VARCHAR(20),
    @Status VARCHAR(20),
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.WIP
    SET SerialNumber = @SerialNumber,
        WorkOrder = @WorkOrder,
        CustomerId = @CustomerId,
        PartNumber = @PartNumber,
        Operation = @Operation,
        Status = @Status,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id;

    SELECT w.Id, w.SerialNumber, w.WorkOrder, w.CustomerId, c.Name AS CustomerName,
           w.PartNumber, w.Operation, w.Status, w.Enabled, w.Updated, w.UpdatedBy
    FROM dbo.WIP AS w
    INNER JOIN dbo.Customer AS c ON c.Id = w.CustomerId
    WHERE w.Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Wip_SetEnabled
    @Id INT,
    @Enabled BIT,
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.WIP
    SET Enabled = @Enabled,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id;

    SELECT w.Id, w.SerialNumber, w.WorkOrder, w.CustomerId, c.Name AS CustomerName,
           w.PartNumber, w.Operation, w.Status, w.Enabled, w.Updated, w.UpdatedBy
    FROM dbo.WIP AS w
    INNER JOIN dbo.Customer AS c ON c.Id = w.CustomerId
    WHERE w.Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Wip_Delete
    @Id INT,
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.WIP
    SET Enabled = 0,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @Id
      AND Enabled = 1;
END
GO

/* ==========================================================================
   WIP raw-material assignments
   ========================================================================== */

CREATE OR ALTER PROCEDURE dbo.usp_WipMaterial_GetAll
    @WipId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.Id, a.WipId, a.RawMaterialId, r.PartNumber, r.Description,
           a.QuantityUsed, r.UnitOfMeasure, r.OnHandQty
    FROM dbo.WIPRawMaterial AS a
    INNER JOIN dbo.RawMaterial AS r ON r.Id = a.RawMaterialId
    WHERE a.WipId = @WipId
    ORDER BY r.PartNumber;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_WipMaterial_GetById
    @WipId INT,
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.Id, a.WipId, a.RawMaterialId, r.PartNumber, r.Description,
           a.QuantityUsed, r.UnitOfMeasure, r.OnHandQty
    FROM dbo.WIPRawMaterial AS a
    INNER JOIN dbo.RawMaterial AS r ON r.Id = a.RawMaterialId
    WHERE a.WipId = @WipId
      AND a.Id = @AssignmentId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_WipMaterial_Exists
    @WipId INT,
    @RawMaterialId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM dbo.WIPRawMaterial
                WHERE WipId = @WipId
                  AND RawMaterialId = @RawMaterialId)
            THEN 1
            ELSE 0
        END AS BIT) AS AssignmentExists;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_WipMaterial_Assign
    @WipId INT,
    @RawMaterialId INT,
    @QuantityUsed DECIMAL(10, 2),
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @WipEnabled BIT,
            @OnHandQty DECIMAL(10, 2),
            @PartNumber VARCHAR(50),
            @UnitOfMeasure VARCHAR(10),
            @MaterialEnabled BIT,
            @Message NVARCHAR(400);

    SELECT @WipEnabled = Enabled
    FROM dbo.WIP WITH (UPDLOCK, ROWLOCK)
    WHERE Id = @WipId;

    IF @WipEnabled IS NULL
    BEGIN
        ;THROW 50003, 'The WIP was not found.', 1;
    END

    IF @WipEnabled = 0
    BEGIN
        ;THROW 50002, 'Cannot assign materials to a disabled WIP.', 1;
    END

    SELECT @OnHandQty = OnHandQty,
           @PartNumber = PartNumber,
           @UnitOfMeasure = UnitOfMeasure,
           @MaterialEnabled = Enabled
    FROM dbo.RawMaterial WITH (UPDLOCK, ROWLOCK)
    WHERE Id = @RawMaterialId;

    IF @OnHandQty IS NULL
    BEGIN
        ;THROW 50003, 'The raw material was not found.', 1;
    END

    IF @MaterialEnabled = 0
    BEGIN
        ;THROW 50002, 'The raw material is disabled and cannot be assigned.', 1;
    END

    IF @QuantityUsed <= 0
    BEGIN
        ;THROW 50002, 'Quantity used must be greater than zero.', 1;
    END

    IF EXISTS (
        SELECT 1
        FROM dbo.WIPRawMaterial WITH (UPDLOCK, HOLDLOCK)
        WHERE WipId = @WipId
          AND RawMaterialId = @RawMaterialId)
    BEGIN
        SET @Message = CONCAT(
            'Material ''', @PartNumber,
            ''' is already assigned to this WIP. Remove the existing assignment before assigning it again.');
        ;THROW 50001, @Message, 1;
    END

    IF @QuantityUsed > @OnHandQty
    BEGIN
        SET @Message = CONCAT(
            'Insufficient inventory for ''', @PartNumber, '''. On hand: ',
            CONVERT(VARCHAR(20), @OnHandQty), ' ', @UnitOfMeasure,
            ', requested: ', CONVERT(VARCHAR(20), @QuantityUsed), '.');
        ;THROW 50002, @Message, 1;
    END

    UPDATE dbo.RawMaterial
    SET OnHandQty = OnHandQty - @QuantityUsed,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @RawMaterialId;

    INSERT INTO dbo.WIPRawMaterial (WipId, RawMaterialId, QuantityUsed)
    VALUES (@WipId, @RawMaterialId, @QuantityUsed);

    SELECT a.Id, a.WipId, a.RawMaterialId, r.PartNumber, r.Description,
           a.QuantityUsed, r.UnitOfMeasure, r.OnHandQty
    FROM dbo.WIPRawMaterial AS a
    INNER JOIN dbo.RawMaterial AS r ON r.Id = a.RawMaterialId
    WHERE a.Id = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_WipMaterial_Remove
    @WipId INT,
    @AssignmentId INT,
    @UpdatedBy VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RawMaterialId INT,
            @QuantityUsed DECIMAL(10, 2);

    SELECT @RawMaterialId = RawMaterialId,
           @QuantityUsed = QuantityUsed
    FROM dbo.WIPRawMaterial WITH (UPDLOCK, ROWLOCK)
    WHERE Id = @AssignmentId
      AND WipId = @WipId;

    IF @RawMaterialId IS NULL
    BEGIN
        ;THROW 50003, 'The material assignment was not found for this WIP.', 1;
    END

    UPDATE dbo.RawMaterial
    SET OnHandQty = OnHandQty + @QuantityUsed,
        Updated = GETDATE(),
        UpdatedBy = @UpdatedBy
    WHERE Id = @RawMaterialId;

    DELETE FROM dbo.WIPRawMaterial
    WHERE Id = @AssignmentId
      AND WipId = @WipId;
END
GO
