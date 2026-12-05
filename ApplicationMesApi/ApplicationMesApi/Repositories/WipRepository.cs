using System.Data;
using System.Data.Common;
using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Models.Enums;
using ApplicationMesApi.Services;

namespace ApplicationMesApi.Repositories;

public interface IWipRepository
{
    Task<IReadOnlyList<Wip>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default);

    Task<Wip?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Wip?> GetBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken = default);

    Task<Wip> CreateAsync(
        string serialNumber,
        string workOrder,
        int customerId,
        string partNumber,
        Operation operation,
        WipStatus status,
        CancellationToken cancellationToken = default);

    Task<Wip?> UpdateAsync(
        int id,
        string serialNumber,
        string workOrder,
        int customerId,
        string partNumber,
        Operation operation,
        WipStatus status,
        CancellationToken cancellationToken = default);

    Task<Wip?> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default);

    Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WipRawMaterial>> GetMaterialsAsync(int wipId, CancellationToken cancellationToken = default);

    Task<WipRawMaterial?> GetMaterialAsync(int wipId, int assignmentId, CancellationToken cancellationToken = default);

    Task<WipRawMaterial> AssignMaterialAsync(
        int wipId,
        int rawMaterialId,
        decimal quantityUsed,
        CancellationToken cancellationToken = default);

    Task RemoveMaterialAsync(int wipId, int assignmentId, CancellationToken cancellationToken = default);
}

public sealed class WipRepository : IWipRepository
{
    private const string GetAllProcedure = "usp_Wip_GetAll";
    private const string GetByIdProcedure = "usp_Wip_GetById";
    private const string GetBySerialNumberProcedure = "usp_Wip_GetBySerialNumber";
    private const string CreateProcedure = "usp_Wip_Create";
    private const string UpdateProcedure = "usp_Wip_Update";
    private const string SetEnabledProcedure = "usp_Wip_SetEnabled";
    private const string DeleteProcedure = "usp_Wip_Delete";
    private const string GetMaterialsProcedure = "usp_WipMaterial_GetAll";
    private const string GetMaterialProcedure = "usp_WipMaterial_GetById";
    private const string AssignMaterialProcedure = "usp_WipMaterial_Assign";
    private const string RemoveMaterialProcedure = "usp_WipMaterial_Remove";

    private readonly IStoredProcedureExecutor _executor;
    private readonly ICurrentUserService _currentUser;

    public WipRepository(IStoredProcedureExecutor executor, ICurrentUserService currentUser)
    {
        _executor = executor;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<Wip>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default)
    {
        return await _executor.QueryAsync(
            GetAllProcedure,
            new SpParameters().Add("@IncludeDisabled", SqlDbType.Bit, includeDisabled),
            MapWip,
            cancellationToken);
    }

    public Task<Wip?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            GetByIdProcedure,
            new SpParameters().Add("@Id", SqlDbType.Int, id),
            MapWip,
            cancellationToken);

    public Task<Wip?> GetBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            GetBySerialNumberProcedure,
            new SpParameters().Add("@SerialNumber", SqlDbType.VarChar, serialNumber, 50),
            MapWip,
            cancellationToken);

    public async Task<Wip> CreateAsync(
        string serialNumber,
        string workOrder,
        int customerId,
        string partNumber,
        Operation operation,
        WipStatus status,
        CancellationToken cancellationToken = default)
    {
        var wip = await _executor.QuerySingleAsync(
            CreateProcedure,
            new SpParameters()
                .Add("@SerialNumber", SqlDbType.VarChar, serialNumber, 50)
                .Add("@WorkOrder", SqlDbType.VarChar, workOrder, 50)
                .Add("@CustomerId", SqlDbType.Int, customerId)
                .Add("@PartNumber", SqlDbType.VarChar, partNumber, 50)
                .Add("@Operation", SqlDbType.VarChar, operation.ToDatabaseValue(), 20)
                .Add("@Status", SqlDbType.VarChar, status.ToDatabaseValue(), 20)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            MapWip,
            cancellationToken);

        return wip
            ?? throw new InvalidOperationException("The database did not return the created WIP.");
    }

    public Task<Wip?> UpdateAsync(
        int id,
        string serialNumber,
        string workOrder,
        int customerId,
        string partNumber,
        Operation operation,
        WipStatus status,
        CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            UpdateProcedure,
            new SpParameters()
                .Add("@Id", SqlDbType.Int, id)
                .Add("@SerialNumber", SqlDbType.VarChar, serialNumber, 50)
                .Add("@WorkOrder", SqlDbType.VarChar, workOrder, 50)
                .Add("@CustomerId", SqlDbType.Int, customerId)
                .Add("@PartNumber", SqlDbType.VarChar, partNumber, 50)
                .Add("@Operation", SqlDbType.VarChar, operation.ToDatabaseValue(), 20)
                .Add("@Status", SqlDbType.VarChar, status.ToDatabaseValue(), 20)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            MapWip,
            cancellationToken);

    public Task<Wip?> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            SetEnabledProcedure,
            new SpParameters()
                .Add("@Id", SqlDbType.Int, id)
                .Add("@Enabled", SqlDbType.Bit, enabled)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            MapWip,
            cancellationToken);

    public Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _executor.ExecuteAsync(
            DeleteProcedure,
            new SpParameters()
                .Add("@Id", SqlDbType.Int, id)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            cancellationToken);

    public async Task<IReadOnlyList<WipRawMaterial>> GetMaterialsAsync(int wipId, CancellationToken cancellationToken = default)
    {
        return await _executor.QueryAsync(
            GetMaterialsProcedure,
            new SpParameters().Add("@WipId", SqlDbType.Int, wipId),
            MapAssignment,
            cancellationToken);
    }

    public Task<WipRawMaterial?> GetMaterialAsync(int wipId, int assignmentId, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            GetMaterialProcedure,
            new SpParameters()
                .Add("@WipId", SqlDbType.Int, wipId)
                .Add("@AssignmentId", SqlDbType.Int, assignmentId),
            MapAssignment,
            cancellationToken);

    public async Task<WipRawMaterial> AssignMaterialAsync(
        int wipId,
        int rawMaterialId,
        decimal quantityUsed,
        CancellationToken cancellationToken = default)
    {
        var assignment = await _executor.QuerySingleAsync(
            AssignMaterialProcedure,
            new SpParameters()
                .Add("@WipId", SqlDbType.Int, wipId)
                .Add("@RawMaterialId", SqlDbType.Int, rawMaterialId)
                .Add("@QuantityUsed", SqlDbType.Decimal, quantityUsed)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            MapAssignment,
            cancellationToken);

        return assignment
            ?? throw new InvalidOperationException("The database did not return the created material assignment.");
    }

    public Task RemoveMaterialAsync(int wipId, int assignmentId, CancellationToken cancellationToken = default) =>
        _executor.ExecuteAsync(
            RemoveMaterialProcedure,
            new SpParameters()
                .Add("@WipId", SqlDbType.Int, wipId)
                .Add("@AssignmentId", SqlDbType.Int, assignmentId)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            cancellationToken);

    private static Wip MapWip(DbDataReader reader)
    {
        var customerId = reader.GetInt32Value("CustomerId");

        return new Wip
        {
            Id = reader.GetInt32Value("Id"),
            SerialNumber = reader.GetStringValue("SerialNumber"),
            WorkOrder = reader.GetStringValue("WorkOrder"),
            CustomerId = customerId,
            PartNumber = reader.GetStringValue("PartNumber"),
            Operation = DatabaseEnumMapping.ParseOperation(reader.GetStringValue("Operation")),
            Status = DatabaseEnumMapping.ParseWipStatus(reader.GetStringValue("Status")),
            Enabled = reader.GetBooleanValue("Enabled"),
            Updated = reader.GetDateTimeValue("Updated"),
            UpdatedBy = reader.GetStringValue("UpdatedBy"),
            Customer = new Customer
            {
                Id = customerId,
                Name = reader.GetStringValue("CustomerName")
            }
        };
    }

    private static WipRawMaterial MapAssignment(DbDataReader reader)
    {
        var rawMaterialId = reader.GetInt32Value("RawMaterialId");

        return new WipRawMaterial
        {
            Id = reader.GetInt32Value("Id"),
            WipId = reader.GetInt32Value("WipId"),
            RawMaterialId = rawMaterialId,
            QuantityUsed = reader.GetDecimalValue("QuantityUsed"),
            RawMaterial = new RawMaterial
            {
                Id = rawMaterialId,
                PartNumber = reader.GetStringValue("PartNumber"),
                Description = reader.GetStringValue("Description"),
                UnitOfMeasure = DatabaseEnumMapping.ParseUnitOfMeasure(reader.GetStringValue("UnitOfMeasure")),
                OnHandQty = reader.GetDecimalValue("OnHandQty")
            }
        };
    }
}
