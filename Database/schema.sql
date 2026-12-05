IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE TABLE [Customer] (
        [Id] int NOT NULL IDENTITY,
        [Name] varchar(100) NOT NULL,
        [CustomerCode] varchar(50) NOT NULL,
        [Enabled] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Updated] datetime2 NOT NULL DEFAULT (GETDATE()),
        [UpdatedBy] varchar(100) NOT NULL,
        CONSTRAINT [PK_Customer] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE TABLE [RawMaterial] (
        [Id] int NOT NULL IDENTITY,
        [PartNumber] varchar(50) NOT NULL,
        [Description] varchar(200) NOT NULL,
        [OnHandQty] decimal(10,2) NOT NULL,
        [UnitOfMeasure] varchar(10) NOT NULL,
        [Enabled] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Updated] datetime2 NOT NULL DEFAULT (GETDATE()),
        [UpdatedBy] varchar(100) NOT NULL,
        CONSTRAINT [PK_RawMaterial] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_RawMaterial_OnHandQty] CHECK ([OnHandQty] >= 0),
        CONSTRAINT [CK_RawMaterial_UnitOfMeasure] CHECK ([UnitOfMeasure] IN ('EA','KG','M'))
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE TABLE [WIP] (
        [Id] int NOT NULL IDENTITY,
        [SerialNumber] varchar(50) NOT NULL,
        [WorkOrder] varchar(50) NOT NULL,
        [CustomerId] int NOT NULL,
        [PartNumber] varchar(50) NOT NULL,
        [Operation] varchar(20) NOT NULL,
        [Status] varchar(20) NOT NULL,
        [Enabled] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Updated] datetime2 NOT NULL DEFAULT (GETDATE()),
        [UpdatedBy] varchar(100) NOT NULL,
        CONSTRAINT [PK_WIP] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_WIP_Operation] CHECK ([Operation] IN ('Assembly','Test','Packing')),
        CONSTRAINT [CK_WIP_Status] CHECK ([Status] IN ('In Process','On Hold','Completed')),
        CONSTRAINT [FK_WIP_Customer_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE TABLE [WIPRawMaterial] (
        [Id] int NOT NULL IDENTITY,
        [WipId] int NOT NULL,
        [RawMaterialId] int NOT NULL,
        [QuantityUsed] decimal(10,2) NOT NULL,
        CONSTRAINT [PK_WIPRawMaterial] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_WIPRawMaterial_QuantityUsed] CHECK ([QuantityUsed] > 0),
        CONSTRAINT [FK_WIPRawMaterial_RawMaterial_RawMaterialId] FOREIGN KEY ([RawMaterialId]) REFERENCES [RawMaterial] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_WIPRawMaterial_WIP_WipId] FOREIGN KEY ([WipId]) REFERENCES [WIP] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customer_CustomerCode] ON [Customer] ([CustomerCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RawMaterial_PartNumber] ON [RawMaterial] ([PartNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WIP_CustomerId] ON [WIP] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WIP_SerialNumber] ON [WIP] ([SerialNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WIPRawMaterial_RawMaterialId] ON [WIPRawMaterial] ([RawMaterialId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WIPRawMaterial_WipId_RawMaterialId] ON [WIPRawMaterial] ([WipId], [RawMaterialId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204192621_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204192621_InitialCreate', N'8.0.6');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204193651_AlignUpdatedDateTime'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[WIP]') AND [c].[name] = N'Updated');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [WIP] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [WIP] ALTER COLUMN [Updated] datetime NOT NULL;
    ALTER TABLE [WIP] ADD DEFAULT (GETDATE()) FOR [Updated];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204193651_AlignUpdatedDateTime'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RawMaterial]') AND [c].[name] = N'Updated');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [RawMaterial] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [RawMaterial] ALTER COLUMN [Updated] datetime NOT NULL;
    ALTER TABLE [RawMaterial] ADD DEFAULT (GETDATE()) FOR [Updated];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204193651_AlignUpdatedDateTime'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Customer]') AND [c].[name] = N'Updated');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Customer] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [Customer] ALTER COLUMN [Updated] datetime NOT NULL;
    ALTER TABLE [Customer] ADD DEFAULT (GETDATE()) FOR [Updated];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261204193651_AlignUpdatedDateTime'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261204193651_AlignUpdatedDateTime', N'8.0.6');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_WIP_Enabled] ON [WIP] ([Enabled]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_WIP_Operation] ON [WIP] ([Operation]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_WIP_Status] ON [WIP] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_WIP_Updated] ON [WIP] ([Updated]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_WIP_WorkOrder] ON [WIP] ([WorkOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [WIP] ADD CONSTRAINT [CK_WIP_PartNumber_NotBlank] CHECK (LEN(LTRIM(RTRIM([PartNumber]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [WIP] ADD CONSTRAINT [CK_WIP_SerialNumber_NotBlank] CHECK (LEN(LTRIM(RTRIM([SerialNumber]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [WIP] ADD CONSTRAINT [CK_WIP_UpdatedBy_NotBlank] CHECK (LEN(LTRIM(RTRIM([UpdatedBy]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [WIP] ADD CONSTRAINT [CK_WIP_WorkOrder_NotBlank] CHECK (LEN(LTRIM(RTRIM([WorkOrder]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_RawMaterial_Enabled] ON [RawMaterial] ([Enabled]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_RawMaterial_Updated] ON [RawMaterial] ([Updated]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [RawMaterial] ADD CONSTRAINT [CK_RawMaterial_Description_NotBlank] CHECK (LEN(LTRIM(RTRIM([Description]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [RawMaterial] ADD CONSTRAINT [CK_RawMaterial_PartNumber_NotBlank] CHECK (LEN(LTRIM(RTRIM([PartNumber]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [RawMaterial] ADD CONSTRAINT [CK_RawMaterial_UpdatedBy_NotBlank] CHECK (LEN(LTRIM(RTRIM([UpdatedBy]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_Customer_Enabled] ON [Customer] ([Enabled]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_Customer_Name] ON [Customer] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    CREATE INDEX [IX_Customer_Updated] ON [Customer] ([Updated]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [Customer] ADD CONSTRAINT [CK_Customer_CustomerCode_NotBlank] CHECK (LEN(LTRIM(RTRIM([CustomerCode]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [Customer] ADD CONSTRAINT [CK_Customer_Name_NotBlank] CHECK (LEN(LTRIM(RTRIM([Name]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    EXEC(N'ALTER TABLE [Customer] ADD CONSTRAINT [CK_Customer_UpdatedBy_NotBlank] CHECK (LEN(LTRIM(RTRIM([UpdatedBy]))) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192039_AddIndexesAndConstraints'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261205192039_AddIndexesAndConstraints', N'8.0.6');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'/*
        Stored procedures used by ApplicationMesApi.

        The script is idempotent (CREATE OR ALTER) and can be run directly in
        SSMS/sqlcmd. The EF migration AddStoredProcedures embeds this file and
        executes every batch (bounded by GO) separately.
    */

    SET ANSI_NULLS ON;
    SET QUOTED_IDENTIFIER ON;
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
    CREATE OR ALTER PROCEDURE dbo.usp_Customer_GetById
        @Id INT
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
        FROM dbo.Customer
        WHERE Id = @Id;
    END
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
    CREATE OR ALTER PROCEDURE dbo.usp_Customer_GetByCode
        @CustomerCode VARCHAR(50)
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT Id, Name, CustomerCode, Enabled, Updated, UpdatedBy
        FROM dbo.Customer
        WHERE CustomerCode = @CustomerCode;
    END
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
    CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_GetById
        @Id INT
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
        FROM dbo.RawMaterial
        WHERE Id = @Id;
    END
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
    CREATE OR ALTER PROCEDURE dbo.usp_RawMaterial_GetByPartNumber
        @PartNumber VARCHAR(50)
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT Id, PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy
        FROM dbo.RawMaterial
        WHERE PartNumber = @PartNumber;
    END
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
            ;THROW 50003, ''The WIP was not found.'', 1;
        END

        IF @WipEnabled = 0
        BEGIN
            ;THROW 50002, ''Cannot assign materials to a disabled WIP.'', 1;
        END

        SELECT @OnHandQty = OnHandQty,
               @PartNumber = PartNumber,
               @UnitOfMeasure = UnitOfMeasure,
               @MaterialEnabled = Enabled
        FROM dbo.RawMaterial WITH (UPDLOCK, ROWLOCK)
        WHERE Id = @RawMaterialId;

        IF @OnHandQty IS NULL
        BEGIN
            ;THROW 50003, ''The raw material was not found.'', 1;
        END

        IF @MaterialEnabled = 0
        BEGIN
            ;THROW 50002, ''The raw material is disabled and cannot be assigned.'', 1;
        END

        IF @QuantityUsed <= 0
        BEGIN
            ;THROW 50002, ''Quantity used must be greater than zero.'', 1;
        END

        IF EXISTS (
            SELECT 1
            FROM dbo.WIPRawMaterial WITH (UPDLOCK, HOLDLOCK)
            WHERE WipId = @WipId
              AND RawMaterialId = @RawMaterialId)
        BEGIN
            SET @Message = CONCAT(
                ''Material '''''', @PartNumber,
                '''''' is already assigned to this WIP. Remove the existing assignment before assigning it again.'');
            ;THROW 50001, @Message, 1;
        END

        IF @QuantityUsed > @OnHandQty
        BEGIN
            SET @Message = CONCAT(
                ''Insufficient inventory for '''''', @PartNumber, ''''''. On hand: '',
                CONVERT(VARCHAR(20), @OnHandQty), '' '', @UnitOfMeasure,
                '', requested: '', CONVERT(VARCHAR(20), @QuantityUsed), ''.'');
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    EXEC (N'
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
            ;THROW 50003, ''The material assignment was not found for this WIP.'', 1;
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
    ');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205192053_AddStoredProcedures'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261205192053_AddStoredProcedures', N'8.0.6');
END;
GO

COMMIT;
GO

