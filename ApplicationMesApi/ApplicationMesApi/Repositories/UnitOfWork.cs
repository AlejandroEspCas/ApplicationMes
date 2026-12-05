using ApplicationMesApi.Services;
using Microsoft.EntityFrameworkCore.Storage;

namespace ApplicationMesApi.Repositories;

public interface IUnitOfWork
{
    ICustomerRepository Customers { get; }

    IRawMaterialRepository RawMaterials { get; }

    IWipRepository Wips { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly Data.MesDbContext _db;
    private readonly IStoredProcedureExecutor _executor;
    private readonly ICurrentUserService _currentUser;

    private ICustomerRepository? _customers;
    private IRawMaterialRepository? _rawMaterials;
    private IWipRepository? _wips;

    public UnitOfWork(
        Data.MesDbContext db,
        IStoredProcedureExecutor executor,
        ICurrentUserService currentUser)
    {
        _db = db;
        _executor = executor;
        _currentUser = currentUser;
    }

    public ICustomerRepository Customers =>
        _customers ??= new CustomerRepository(_executor, _currentUser);

    public IRawMaterialRepository RawMaterials =>
        _rawMaterials ??= new RawMaterialRepository(_executor, _currentUser);

    public IWipRepository Wips =>
        _wips ??= new WipRepository(_executor, _currentUser);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        _db.Database.BeginTransactionAsync(cancellationToken);
}
