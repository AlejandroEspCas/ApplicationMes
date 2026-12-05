using System.ComponentModel.DataAnnotations;
using ApplicationMesApi.Models.Enums;

namespace ApplicationMesApi.Models.Dtos;

public sealed record WipMaterialDto(
    int Id,
    int WipId,
    int RawMaterialId,
    string PartNumber,
    string Description,
    decimal QuantityUsed,
    UnitOfMeasure UnitOfMeasure,
    decimal OnHandQty);

public sealed class AssignMaterialRequest
{
    [Range(1, int.MaxValue)]
    public int RawMaterialId { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal QuantityUsed { get; set; }
}
