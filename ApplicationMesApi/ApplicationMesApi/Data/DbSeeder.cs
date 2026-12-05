using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ApplicationMesApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(MesDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Customers.AnyAsync(cancellationToken))
        {
            return;
        }

        var customers = new[]
        {
            new Customer { Name = "Acme Manufacturing", CustomerCode = "ACME-001", Enabled = true },
            new Customer { Name = "Globex Industries", CustomerCode = "GLOBEX-002", Enabled = true },
            new Customer { Name = "Initech Systems", CustomerCode = "INITECH-003", Enabled = true }
        };

        db.Customers.AddRange(customers);
        await db.SaveChangesAsync(cancellationToken);

        var materials = new[]
        {
            new RawMaterial
            {
                PartNumber = "RM-1001",
                Description = "Steel Bracket",
                OnHandQty = 500m,
                UnitOfMeasure = UnitOfMeasure.EA,
                Enabled = true
            },
            new RawMaterial
            {
                PartNumber = "RM-1002",
                Description = "Copper Wire",
                OnHandQty = 250.50m,
                UnitOfMeasure = UnitOfMeasure.KG,
                Enabled = true
            },
            new RawMaterial
            {
                PartNumber = "RM-1003",
                Description = "Cable Harness",
                OnHandQty = 1000m,
                UnitOfMeasure = UnitOfMeasure.M,
                Enabled = true
            },
            new RawMaterial
            {
                PartNumber = "RM-1004",
                Description = "Fastener Kit",
                OnHandQty = 75m,
                UnitOfMeasure = UnitOfMeasure.EA,
                Enabled = true
            }
        };

        db.RawMaterials.AddRange(materials);
        await db.SaveChangesAsync(cancellationToken);

        var wips = new[]
        {
            new Wip
            {
                SerialNumber = "SN-100001",
                WorkOrder = "WO-5001",
                CustomerId = customers[0].Id,
                PartNumber = "FG-2001",
                Operation = Operation.Assembly,
                Status = WipStatus.InProcess,
                Enabled = true
            },
            new Wip
            {
                SerialNumber = "SN-100002",
                WorkOrder = "WO-5001",
                CustomerId = customers[0].Id,
                PartNumber = "FG-2001",
                Operation = Operation.Test,
                Status = WipStatus.OnHold,
                Enabled = true
            },
            new Wip
            {
                SerialNumber = "SN-100003",
                WorkOrder = "WO-5002",
                CustomerId = customers[1].Id,
                PartNumber = "FG-2002",
                Operation = Operation.Packing,
                Status = WipStatus.Completed,
                Enabled = true
            }
        };

        db.Wips.AddRange(wips);
        await db.SaveChangesAsync(cancellationToken);
    }
}
