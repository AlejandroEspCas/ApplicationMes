using System.Data;
using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Services;

namespace ApplicationMesApi.Repositories;

public interface ICustomerRepository
{
    Task<IReadOnlyList<Customer>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default);

    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Customer?> GetByCodeAsync(string customerCode, CancellationToken cancellationToken = default);

    Task<Customer> CreateAsync(string name, string customerCode, CancellationToken cancellationToken = default);

    Task<Customer?> UpdateAsync(int id, string name, string customerCode, CancellationToken cancellationToken = default);

    Task<Customer?> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default);

    Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class CustomerRepository : ICustomerRepository
{
    private const string GetAllProcedure = "usp_Customer_GetAll";
    private const string GetByIdProcedure = "usp_Customer_GetById";
    private const string GetByCodeProcedure = "usp_Customer_GetByCode";
    private const string CreateProcedure = "usp_Customer_Create";
    private const string UpdateProcedure = "usp_Customer_Update";
    private const string SetEnabledProcedure = "usp_Customer_SetEnabled";
    private const string DeleteProcedure = "usp_Customer_Delete";

    private readonly IStoredProcedureExecutor _executor;
    private readonly ICurrentUserService _currentUser;

    public CustomerRepository(IStoredProcedureExecutor executor, ICurrentUserService currentUser)
    {
        _executor = executor;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default)
    {
        return await _executor.QueryAsync(
            GetAllProcedure,
            new SpParameters().Add("@IncludeDisabled", SqlDbType.Bit, includeDisabled),
            Map,
            cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            GetByIdProcedure,
            new SpParameters().Add("@Id", SqlDbType.Int, id),
            Map,
            cancellationToken);

    public Task<Customer?> GetByCodeAsync(string customerCode, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            GetByCodeProcedure,
            new SpParameters().Add("@CustomerCode", SqlDbType.VarChar, customerCode, 50),
            Map,
            cancellationToken);

    public async Task<Customer> CreateAsync(string name, string customerCode, CancellationToken cancellationToken = default)
    {
        var customer = await _executor.QuerySingleAsync(
            CreateProcedure,
            new SpParameters()
                .Add("@Name", SqlDbType.VarChar, name, 100)
                .Add("@CustomerCode", SqlDbType.VarChar, customerCode, 50)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            Map,
            cancellationToken);

        return customer
            ?? throw new InvalidOperationException("The database did not return the created customer.");
    }

    public Task<Customer?> UpdateAsync(int id, string name, string customerCode, CancellationToken cancellationToken = default) =>
        _executor.QuerySingleAsync(
            UpdateProcedure,
            new SpParameters()
                .Add("@Id", SqlDbType.Int, id)
                .Add("@Name", SqlDbType.VarChar, name, 100)
                .Add("@CustomerCode", SqlDbType.VarChar, customerCode, 50)
                .Add("@UpdatedBy", SqlDbType.VarChar, _currentUser.Username, 100),
            Map,
            cancellationToken);

    public Task<Customer?> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default) =>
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

    private static Customer Map(System.Data.Common.DbDataReader reader) => new()
    {
        Id = reader.GetInt32Value("Id"),
        Name = reader.GetStringValue("Name"),
        CustomerCode = reader.GetStringValue("CustomerCode"),
        Enabled = reader.GetBooleanValue("Enabled"),
        Updated = reader.GetDateTimeValue("Updated"),
        UpdatedBy = reader.GetStringValue("UpdatedBy")
    };
}
