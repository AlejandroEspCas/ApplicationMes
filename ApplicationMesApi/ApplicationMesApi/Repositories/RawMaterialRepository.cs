using System.Data;
using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Models.Enums;
using ApplicationMesApi.Services;

namespace ApplicationMesApi.Repositories;

public interface IRawMaterialRepository
{
    Task<IReadOnlyList<RawMaterial>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default);

    Task<RawMaterial?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<RawMaterial?> GetByPartNumberAsync(string partNumber, CancellationToken cancellationToken = default);

    Task<RawMaterial> CreateAsync(
        string partNumber,
        string description,
        decimal onHandQty,
        UnitOfMeasure unitOfMeasure,
        CancellationToken cancellationToken = default);

    Task<RawMaterial?> UpdateAsync(
        int id,
        string partNumber,
        string description,
        decimal onHandQty,
        UnitOfMeasure unitOfMeasure,
        CancellationToken cancellationToken = default);

    Task<RawMaterial?> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default);

    Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class RawMaterialRepository : IRawMaterialRepository
{
    private const string GetAllProcedure = "usp_RawMaterial_GetAll";
    private const string GetByIdProcedure = "usp_RawMaterial_GetById";
    private const string GetByPartNumberProcedure = "usp_RawMaterial_GetByPartNumber";
    private const string CreateProcedure = "usp_RawMaterial_Create";
    private const string UpdateProcedure = "usp_RawMaterial_Update";
    private const string SetEnabledProcedure = "usp_RawMaterial_SetEnabled";
    private const string DeleteProcedure = "usp_RawMaterial_Delete";

    private readonly IStoredProcedureExecutor _executor;
    private readonly ICurrentUserService _currentUser;

    public RawMaterialRepository(IStoredProcedureExecutor executor, ICurrentUserService currentUser)
    {
        _executor = executor;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<RawMaterial>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default)
    {
        return await _executor.QueryAsync(
            GetAllProcedure,
            new SpParameters().Add("@IncludeDisabled", SqlDbType.Bit, includeDisabled),
            Map,
            cancellationToken);
    }

    public Task<RawMaterial?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            GetByIdProcedure,
            new SpParameters().Add("@Id", SqlDbType.Int, id),
            Map,
            cancellationToken);

    public Task<RawMaterial?> GetByPartNumberAsync(string partNumber, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            GetByPartNumberProcedure,
            new SpParameters().Add("@PartNumber", SqlDbType.VarChar, partNumber, 50),
            Map,
            cancellationToken);

    public async Task<RawMaterial> CreateAsync(
        string partNumber,
        string description,
        decimal onHandQty,
        UnitOfMeasure unitOfMeasure,
        CancellationToken cancellationToken = default)
    {
        var material = await _executor.QuerySingleAsync(
            CreateProcedure,
            new SpParameters()
                .Add("@PartNumber", SqlDbType.VarChar, partNumber, 50)
                .Add("@Description", SqlDbType.VarChar, description, 200)
                .Add("@OnHandQty", SqlDbType.Decimal, onHandQty)
                .Add("@UnitOfMeasure", SqlDbType.VarChar, unitOfMeasure.ToDatabaseValue(), 10)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            Map,
            cancellationToken);

        return material
            ?? throw new InvalidOperationException("The database did not return the created raw material.");
    }

    public Task<RawMaterial?> UpdateAsync(
        int id,
        string partNumber,
        string description,
        decimal onHandQty,
        UnitOfMeasure unitOfMeasure,
        CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            UpdateProcedure,
            new SpParameters()
                .Add("@Id", SqlDbType.Int, id)
                .Add("@PartNumber", SqlDbType.VarChar, partNumber, 50)
                .Add("@Description", SqlDbType.VarChar, description, 200)
                .Add("@OnHandQty", SqlDbType.Decimal, onHandQty)
                .Add("@UnitOfMeasure", SqlDbType.VarChar, unitOfMeasure.ToDatabaseValue(), 10)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            Map,
            cancellationToken);

    public Task<RawMaterial?> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            SetEnabledProcedure,
            new SpParameters()
                .Add("@Id", SqlDbType.Int, id)
                .Add("@Enabled", SqlDbType.Bit, enabled)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            Map,
            cancellationToken);

    public Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _executor.ExecuteAsync(
            DeleteProcedure,
            new SpParameters()
                .Add("@Id", SqlDbType.Int, id)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            cancellationToken);

    private static RawMaterial Map(System.Data.Common.DbDataReader reader) => new()
    {
        Id = reader.GetInt32Value("Id"),
        PartNumber = reader.GetStringValue("PartNumber"),
        Description = reader.GetStringValue("Description"),
        OnHandQty = reader.GetDecimalValue("OnHandQty"),
        UnitOfMeasure = DatabaseEnumMapping.ParseUnitOfMeasure(reader.GetStringValue("UnitOfMeasure")),
        Enabled = reader.GetBooleanValue("Enabled"),
        Updated = reader.GetDateTimeValue("Updated"),
        UpdatedBy = reader.GetStringValue("UpdatedBy")
    };
}
