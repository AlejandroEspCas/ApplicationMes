using ApplicationMesApi.Models.Dtos;
using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Repositories;

namespace ApplicationMesApi.Services;

public interface IWipService
{
    Task<IReadOnlyList<WipDto>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default);

    Task<WipDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<WipDto> CreateAsync(WipRequest request, CancellationToken cancellationToken = default);

    Task<WipDto> UpdateAsync(int id, WipRequest request, CancellationToken cancellationToken = default);

    Task<WipDto> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WipMaterialDto>> GetMaterialsAsync(int wipId, CancellationToken cancellationToken = default);

    Task<WipMaterialDto> AssignMaterialAsync(int wipId, AssignMaterialRequest request, CancellationToken cancellationToken = default);

    Task RemoveMaterialAsync(int wipId, int assignmentId, CancellationToken cancellationToken = default);
}

public sealed class WipService : IWipService
{
    private readonly IUnitOfWork _unitOfWork;

    public WipService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<WipDto>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default)
    {
        var wips = await _unitOfWork.Wips.GetAllAsync(includeDisabled, cancellationToken);
        return wips.Select(Map).ToList();
    }

    public async Task<WipDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var wip = await _unitOfWork.Wips.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"WIP {id} was not found.");

        return Map(wip);
    }

    public async Task<WipDto> CreateAsync(WipRequest request, CancellationToken cancellationToken = default)
    {
        var serialNumber = request.SerialNumber.Trim();

        if (await _unitOfWork.Wips.GetBySerialNumberAsync(serialNumber, cancellationToken) is not null)
        {
            throw new ConflictException($"A WIP with serial number '{serialNumber}' already exists.");
        }

        await EnsureCustomerExistsAsync(request.CustomerId, cancellationToken);

        var wip = await _unitOfWork.Wips.CreateAsync(
            serialNumber,
            request.WorkOrder.Trim(),
            request.CustomerId,
            request.PartNumber.Trim(),
            request.Operation,
            request.Status,
            cancellationToken);

        return Map(wip);
    }

    public async Task<WipDto> UpdateAsync(int id, WipRequest request, CancellationToken cancellationToken = default)
    {
        var wip = await _unitOfWork.Wips.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"WIP {id} was not found.");

        var serialNumber = request.SerialNumber.Trim();
        var existing = await _unitOfWork.Wips.GetBySerialNumberAsync(serialNumber, cancellationToken);

        if (existing is not null && existing.Id != id)
        {
            throw new ConflictException($"A WIP with serial number '{serialNumber}' already exists.");
        }

        await EnsureCustomerExistsAsync(request.CustomerId, cancellationToken);

        var updated = await _unitOfWork.Wips.UpdateAsync(
            wip.Id,
            serialNumber,
            request.WorkOrder.Trim(),
            request.CustomerId,
            request.PartNumber.Trim(),
            request.Operation,
            request.Status,
            cancellationToken)
            ?? throw new NotFoundException($"WIP {id} was not found.");

        return Map(updated);
    }

    public async Task<WipDto> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default)
    {
        _ = await _unitOfWork.Wips.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"WIP {id} was not found.");

        var updated = await _unitOfWork.Wips.SetEnabledAsync(id, enabled, cancellationToken)
            ?? throw new NotFoundException($"WIP {id} was not found.");

        return Map(updated);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var wip = await _unitOfWork.Wips.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"WIP {id} was not found.");

        if (!wip.Enabled)
        {
            return;
        }

        await _unitOfWork.Wips.SoftDeleteAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<WipMaterialDto>> GetMaterialsAsync(int wipId, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Wips.GetByIdAsync(wipId, cancellationToken) is null)
        {
            throw new NotFoundException($"WIP {wipId} was not found.");
        }

        var materials = await _unitOfWork.Wips.GetMaterialsAsync(wipId, cancellationToken);
        return materials
            .Where(material => material.RawMaterial is not null)
            .Select(material => MapMaterial(material))
            .ToList();
    }

    public async Task<WipMaterialDto> AssignMaterialAsync(int wipId, AssignMaterialRequest request, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var wip = await _unitOfWork.Wips.GetByIdAsync(wipId, cancellationToken)
                ?? throw new NotFoundException($"WIP {wipId} was not found.");

            if (!wip.Enabled)
            {
                throw new BusinessRuleException("Cannot assign materials to a disabled WIP.");
            }

            var material = await _unitOfWork.RawMaterials.GetByIdAsync(request.RawMaterialId, cancellationToken)
                ?? throw new NotFoundException($"Raw material {request.RawMaterialId} was not found.");

            if (!material.Enabled)
            {
                throw new BusinessRuleException($"Raw material '{material.PartNumber}' is disabled and cannot be assigned.");
            }

            var quantityUsed = Math.Round(request.QuantityUsed, 2, MidpointRounding.AwayFromZero);

            if (quantityUsed <= 0)
            {
                throw new BusinessRuleException("Quantity used must be greater than zero.");
            }

            if (quantityUsed > material.OnHandQty)
            {
                throw new BusinessRuleException(
                    $"Insufficient inventory for '{material.PartNumber}'. On hand: {material.OnHandQty:0.##} {material.UnitOfMeasure}, requested: {quantityUsed:0.##}.");
            }

            var assignment = await _unitOfWork.Wips.AssignMaterialAsync(
                wipId,
                material.Id,
                quantityUsed,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return MapMaterial(assignment);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task RemoveMaterialAsync(int wipId, int assignmentId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            _ = await _unitOfWork.Wips.GetMaterialAsync(wipId, assignmentId, cancellationToken)
                ?? throw new NotFoundException($"Assignment {assignmentId} was not found for WIP {wipId}.");

            await _unitOfWork.Wips.RemoveMaterialAsync(wipId, assignmentId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task EnsureCustomerExistsAsync(int customerId, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(customerId, cancellationToken);

        if (customer is null)
        {
            throw new BusinessRuleException($"Customer {customerId} does not exist.");
        }
    }

    private static WipDto Map(Wip wip) =>
        new(
            wip.Id,
            wip.SerialNumber,
            wip.WorkOrder,
            wip.CustomerId,
            wip.Customer?.Name ?? string.Empty,
            wip.PartNumber,
            wip.Operation,
            wip.Status,
            wip.Enabled,
            wip.Updated,
            wip.UpdatedBy);

    private static WipMaterialDto MapMaterial(WipRawMaterial assignment)
    {
        var material = assignment.RawMaterial
            ?? throw new InvalidOperationException("The material assignment is missing its raw material.");

        return new WipMaterialDto(
            assignment.Id,
            assignment.WipId,
            assignment.RawMaterialId,
            material.PartNumber,
            material.Description,
            assignment.QuantityUsed,
            material.UnitOfMeasure,
            material.OnHandQty);
    }
}
