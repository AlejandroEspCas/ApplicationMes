SET NOCOUNT ON;

/*
    Idempotent sample data for the Application MES database.
    The API also seeds this data automatically in Development when the
    Customer table is empty, so running this script is optional.
*/

IF NOT EXISTS (SELECT 1 FROM dbo.Customer WHERE CustomerCode = 'ACME-001')
BEGIN
    INSERT INTO dbo.Customer (Name, CustomerCode, Enabled, Updated, UpdatedBy)
    VALUES ('Acme Manufacturing', 'ACME-001', 1, GETDATE(), 'SystemAdmin');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Customer WHERE CustomerCode = 'GLOBEX-002')
BEGIN
    INSERT INTO dbo.Customer (Name, CustomerCode, Enabled, Updated, UpdatedBy)
    VALUES ('Globex Industries', 'GLOBEX-002', 1, GETDATE(), 'SystemAdmin');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Customer WHERE CustomerCode = 'INITECH-003')
BEGIN
    INSERT INTO dbo.Customer (Name, CustomerCode, Enabled, Updated, UpdatedBy)
    VALUES ('Initech Systems', 'INITECH-003', 1, GETDATE(), 'SystemAdmin');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.RawMaterial WHERE PartNumber = 'RM-1001')
BEGIN
    INSERT INTO dbo.RawMaterial (PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy)
    VALUES ('RM-1001', 'Steel Bracket', 500.00, 'EA', 1, GETDATE(), 'SystemAdmin');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.RawMaterial WHERE PartNumber = 'RM-1002')
BEGIN
    INSERT INTO dbo.RawMaterial (PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy)
    VALUES ('RM-1002', 'Copper Wire', 250.50, 'KG', 1, GETDATE(), 'SystemAdmin');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.RawMaterial WHERE PartNumber = 'RM-1003')
BEGIN
    INSERT INTO dbo.RawMaterial (PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy)
    VALUES ('RM-1003', 'Cable Harness', 1000.00, 'M', 1, GETDATE(), 'SystemAdmin');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.RawMaterial WHERE PartNumber = 'RM-1004')
BEGIN
    INSERT INTO dbo.RawMaterial (PartNumber, Description, OnHandQty, UnitOfMeasure, Enabled, Updated, UpdatedBy)
    VALUES ('RM-1004', 'Fastener Kit', 75.00, 'EA', 1, GETDATE(), 'SystemAdmin');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.WIP WHERE SerialNumber = 'SN-100001')
BEGIN
    INSERT INTO dbo.WIP (SerialNumber, WorkOrder, CustomerId, PartNumber, Operation, Status, Enabled, Updated, UpdatedBy)
    SELECT 'SN-100001', 'WO-5001', Id, 'FG-2001', 'Assembly', 'In Process', 1, GETDATE(), 'SystemAdmin'
    FROM dbo.Customer WHERE CustomerCode = 'ACME-001';
END;

IF NOT EXISTS (SELECT 1 FROM dbo.WIP WHERE SerialNumber = 'SN-100002')
BEGIN
    INSERT INTO dbo.WIP (SerialNumber, WorkOrder, CustomerId, PartNumber, Operation, Status, Enabled, Updated, UpdatedBy)
    SELECT 'SN-100002', 'WO-5001', Id, 'FG-2001', 'Test', 'On Hold', 1, GETDATE(), 'SystemAdmin'
    FROM dbo.Customer WHERE CustomerCode = 'ACME-001';
END;

IF NOT EXISTS (SELECT 1 FROM dbo.WIP WHERE SerialNumber = 'SN-100003')
BEGIN
    INSERT INTO dbo.WIP (SerialNumber, WorkOrder, CustomerId, PartNumber, Operation, Status, Enabled, Updated, UpdatedBy)
    SELECT 'SN-100003', 'WO-5002', Id, 'FG-2002', 'Packing', 'Completed', 1, GETDATE(), 'SystemAdmin'
    FROM dbo.Customer WHERE CustomerCode = 'GLOBEX-002';
END;
