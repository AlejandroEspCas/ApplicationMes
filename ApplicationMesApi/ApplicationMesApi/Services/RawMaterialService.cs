using ApplicationMesApi.Models.Dtos;
using ApplicationMesApi.Models.Entities;
using ApplicationMesApi.Repositories;

namespace ApplicationMesApi.Services;

public interface IRawMaterialService
{
    Task<IReadOnlyList<RawMaterialDto>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default);

    Task<RawMaterialDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<RawMaterialDto> CreateAsync(RawMaterialRequest request, CancellationToken cancellationToken = default);

    Task<RawMaterialDto> UpdateAsync(int id, RawMaterialRequest request, CancellationToken cancellationToken = default);

    Task<RawMaterialDto> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class RawMaterialService : IRawMaterialService
{
    private readonly IUnitOfWork _unitOfWork;

    public RawMaterialService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<RawMaterialDto>> GetAllAsync(bool includeDisabled, CancellationToken cancellationToken = default)
    {
        var materials = await _unitOfWork.RawMaterials.GetAllAsync(includeDisabled, cancellationToken);
        return materials.Select(Map).ToList();
    }

    public async Task<RawMaterialDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var material = await _unitOfWork.RawMaterials.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Raw material {id} was not found.");

        return Map(material);
    }

    public async Task<RawMaterialDto> CreateAsync(RawMaterialRequest request, CancellationToken cancellationToken = default)
    {
        var partNumber = request.PartNumber.Trim();

        if (await _unitOfWork.RawMaterials.GetByPartNumberAsync(partNumber, cancellationToken) is not null)
        {
            throw new ConflictException($"A raw material with part number '{partNumber}' already exists.");
        }

        if (request.OnHandQty < 0)
        {
            throw new BusinessRuleException("On-hand quantity cannot be negative.");
        }

        var material = await _unitOfWork.RawMaterials.CreateAsync(
            partNumber,
            request.Description.Trim(),
            request.OnHandQty,
            request.UnitOfMeasure,
            cancellationToken);

        return Map(material);
    }

    public async Task<RawMaterialDto> UpdateAsync(int id, RawMaterialRequest request, CancellationToken cancellationToken = default)
    {
        var material = await _unitOfWork.RawMaterials.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Raw material {id} was not found.");

        var partNumber = request.PartNumber.Trim();
        var existing = await _unitOfWork.RawMaterials.GetByPartNumberAsync(partNumber, cancellationToken);

        if (existing is not null && existing.Id != id)
        {
            throw new ConflictException($"A raw material with part number '{partNumber}' already exists.");
        }

        if (request.OnHandQty < 0)
        {
            throw new BusinessRuleException("On-hand quantity cannot be negative.");
        }

        var updated = await _unitOfWork.RawMaterials.UpdateAsync(
            material.Id,
            partNumber,
            request.Description.Trim(),
            request.OnHandQty,
            request.UnitOfMeasure,
            cancellationToken)
            ?? throw new NotFoundException($"Raw material {id} was not found.");

        return Map(updated);
    }

    public async Task<RawMaterialDto> SetEnabledAsync(int id, bool enabled, CancellationToken cancellationToken = default)
    {
        _ = await _unitOfWork.RawMaterials.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Raw material {id} was not found.");

        var updated = await _unitOfWork.RawMaterials.SetEnabledAsync(id, enabled, cancellationToken)
            ?? throw new NotFoundException($"Raw material {id} was not found.");

        return Map(updated);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var material = await _unitOfWork.RawMaterials.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Raw material {id} was not found.");

        if (!material.Enabled)
        {
            return;
        }

        await _unitOfWork.RawMaterials.SoftDeleteAsync(id, cancellationToken);
    }

    private static RawMaterialDto Map(RawMaterial material) =>
        new(
            material.Id,
            material.PartNumber,
            material.Description,
            material.OnHandQty,
            material.UnitOfMeasure,
            material.Enabled,
            material.Updated,
            material.UpdatedBy);
}
