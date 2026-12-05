using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Models.Enums;
using ApplicationMesApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ApplicationMesApi.Data;

public sealed class MesDbContext : DbContext
{
    private static readonly ValueConverter<WipStatus, string> WipStatusConverter = new(
        status => status.ToDatabaseValue(),
        value => DatabaseEnumMapping.ParseWipStatus(value));

    private readonly ICurrentUserService _currentUserService;

    public MesDbContext(DbContextOptions<MesDbContext> options, ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<RawMaterial> RawMaterials => Set<RawMaterial>();

    public DbSet<Wip> Wips => Set<Wip>();

    public DbSet<WipRawMaterial> WipRawMaterials => Set<WipRawMaterial>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureCustomer(modelBuilder);
        ConfigureRawMaterial(modelBuilder);
        ConfigureWip(modelBuilder);
        ConfigureWipRawMaterial(modelBuilder);
    }

    public override int SaveChanges()
    {
        ApplyAuditInformation();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(cancellationToken);
    }

    private static void ConfigureCustomer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customer", table =>
            {
                table.HasCheckConstraint("CK_Customer_Name_NotBlank", "LEN(LTRIM(RTRIM([Name]))) > 0");
                table.HasCheckConstraint("CK_Customer_CustomerCode_NotBlank", "LEN(LTRIM(RTRIM([CustomerCode]))) > 0");
                table.HasCheckConstraint("CK_Customer_UpdatedBy_NotBlank", "LEN(LTRIM(RTRIM([UpdatedBy]))) > 0");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).UseIdentityColumn();
            entity.Property(e => e.Name).HasColumnType("varchar(100)").IsRequired();
            entity.Property(e => e.CustomerCode).HasColumnType("varchar(50)").IsRequired();
            entity.HasIndex(e => e.CustomerCode).IsUnique();
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Enabled);
            entity.HasIndex(e => e.Updated);
            entity.Property(e => e.Enabled).HasDefaultValue(true).IsRequired();
            entity.Property(e => e.Updated).HasColumnType("datetime").HasDefaultValueSql("GETDATE()").IsRequired();
            entity.Property(e => e.UpdatedBy).HasColumnType("varchar(100)").IsRequired();
        });
    }

    private static void ConfigureRawMaterial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RawMaterial>(entity =>
        {
            entity.ToTable("RawMaterial", table =>
            {
                table.HasCheckConstraint("CK_RawMaterial_UnitOfMeasure", "[UnitOfMeasure] IN ('EA','KG','M')");
                table.HasCheckConstraint("CK_RawMaterial_OnHandQty", "[OnHandQty] >= 0");
                table.HasCheckConstraint("CK_RawMaterial_PartNumber_NotBlank", "LEN(LTRIM(RTRIM([PartNumber]))) > 0");
                table.HasCheckConstraint("CK_RawMaterial_Description_NotBlank", "LEN(LTRIM(RTRIM([Description]))) > 0");
                table.HasCheckConstraint("CK_RawMaterial_UpdatedBy_NotBlank", "LEN(LTRIM(RTRIM([UpdatedBy]))) > 0");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).UseIdentityColumn();
            entity.Property(e => e.PartNumber).HasColumnType("varchar(50)").IsRequired();
            entity.HasIndex(e => e.PartNumber).IsUnique();
            entity.HasIndex(e => e.Enabled);
            entity.HasIndex(e => e.Updated);
            entity.Property(e => e.Description).HasColumnType("varchar(200)").IsRequired();
            entity.Property(e => e.OnHandQty).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.UnitOfMeasure).HasConversion<string>().HasColumnType("varchar(10)").IsRequired();
            entity.Property(e => e.Enabled).HasDefaultValue(true).IsRequired();
            entity.Property(e => e.Updated).HasColumnType("datetime").HasDefaultValueSql("GETDATE()").IsRequired();
            entity.Property(e => e.UpdatedBy).HasColumnType("varchar(100)").IsRequired();
        });
    }

    private static void ConfigureWip(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wip>(entity =>
        {
            entity.ToTable("WIP", table =>
            {
                table.HasCheckConstraint("CK_WIP_Operation", "[Operation] IN ('Assembly','Test','Packing')");
                table.HasCheckConstraint("CK_WIP_Status", "[Status] IN ('In Process','On Hold','Completed')");
                table.HasCheckConstraint("CK_WIP_SerialNumber_NotBlank", "LEN(LTRIM(RTRIM([SerialNumber]))) > 0");
                table.HasCheckConstraint("CK_WIP_WorkOrder_NotBlank", "LEN(LTRIM(RTRIM([WorkOrder]))) > 0");
                table.HasCheckConstraint("CK_WIP_PartNumber_NotBlank", "LEN(LTRIM(RTRIM([PartNumber]))) > 0");
                table.HasCheckConstraint("CK_WIP_UpdatedBy_NotBlank", "LEN(LTRIM(RTRIM([UpdatedBy]))) > 0");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).UseIdentityColumn();
            entity.Property(e => e.SerialNumber).HasColumnType("varchar(50)").IsRequired();
            entity.HasIndex(e => e.SerialNumber).IsUnique();
            entity.Property(e => e.WorkOrder).HasColumnType("varchar(50)").IsRequired();
            entity.Property(e => e.CustomerId).IsRequired();
            entity.Property(e => e.PartNumber).HasColumnType("varchar(50)").IsRequired();
            entity.HasIndex(e => e.WorkOrder);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.Operation);
            entity.HasIndex(e => e.Enabled);
            entity.HasIndex(e => e.Updated);
            entity.Property(e => e.Operation).HasConversion<string>().HasColumnType("varchar(20)").IsRequired();
            entity.Property(e => e.Status).HasConversion(WipStatusConverter).HasColumnType("varchar(20)").IsRequired();
            entity.Property(e => e.Enabled).HasDefaultValue(true).IsRequired();
            entity.Property(e => e.Updated).HasColumnType("datetime").HasDefaultValueSql("GETDATE()").IsRequired();
            entity.Property(e => e.UpdatedBy).HasColumnType("varchar(100)").IsRequired();

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Wips)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureWipRawMaterial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WipRawMaterial>(entity =>
        {
            entity.ToTable("WIPRawMaterial", table =>
                table.HasCheckConstraint("CK_WIPRawMaterial_QuantityUsed", "[QuantityUsed] > 0"));

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).UseIdentityColumn();
            entity.Property(e => e.WipId).IsRequired();
            entity.Property(e => e.RawMaterialId).IsRequired();
            entity.Property(e => e.QuantityUsed).HasColumnType("decimal(10,2)").IsRequired();
            entity.HasIndex(e => new { e.WipId, e.RawMaterialId }).IsUnique();

            entity.HasOne(e => e.Wip)
                .WithMany(w => w.WipRawMaterials)
                .HasForeignKey(e => e.WipId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.RawMaterial)
                .WithMany(r => r.WipRawMaterials)
                .HasForeignKey(e => e.RawMaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ApplyAuditInformation()
    {
        var now = DateTime.UtcNow;
        var username = _currentUserService.Username;

        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Entity.Updated = now;
                entry.Entity.UpdatedBy = username;
            }
        }
    }
}
