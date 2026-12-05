using ApplicationMesApi.Models.Dtos;
using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Repositories;

namespace ApplicationMesApi.Services;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default);

    Task<CustomerDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<CustomerDto> CreateAsync(CustomerRequest request, CancellationToken cancellationToken = default);

    Task<CustomerDto> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken = default);

    Task<CustomerDto> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default)
    {
        var customers = await _unitOfWork.Customers.GetAllAsync(includeDisabled, cancellationToken);
        return customers.Select(Map).ToList();
    }

    public async Task<CustomerDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Customer {id} was not found.");

        return Map(customer);
    }

    public async Task<CustomerDto> CreateAsync(CustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customerCode = request.CustomerCode.Trim();

        if (await _unitOfWork.Customers.GetByCodeAsync(customerCode, cancellationToken) is not null)
        {
            throw new ConflictException($"A customer with code '{customerCode}' already exists.");
        }

        var customer = await _unitOfWork.Customers.CreateAsync(
            request.Name.Trim(),
            customerCode,
            cancellationToken);

        return Map(customer);
    }

    public async Task<CustomerDto> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Customer {id} was not found.");

        var customerCode = request.CustomerCode.Trim();
        var existing = await _unitOfWork.Customers.GetByCodeAsync(customerCode, cancellationToken);

        if (existing is not null && existing.Id != id)
        {
            throw new ConflictException($"A customer with code '{customerCode}' already exists.");
        }

        var updated = await _unitOfWork.Customers.UpdateAsync(
            customer.Id,
            request.Name.Trim(),
            customerCode,
            cancellationToken)
            ?? throw new NotFoundException($"Customer {id} was not found.");

        return Map(updated);
    }

    public async Task<CustomerDto> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default)
    {
        _ = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Customer {id} was not found.");

        var updated = await _unitOfWork.Customers.SetEnabledAsync(id, enabled, cancellationToken)
            ?? throw new NotFoundException($"Customer {id} was not found.");

        return Map(updated);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Customer {id} was not found.");

        if (!customer.Enabled)
        {
            return;
        }

        await _unitOfWork.Customers.SoftDeleteAsync(id, cancellationToken);
    }

    private static CustomerDto Map(Customer customer) =>
        new(customer.Id, customer.Name, customer.CustomerCode, customer.Enabled, customer.Updated, customer.UpdatedBy);
}
