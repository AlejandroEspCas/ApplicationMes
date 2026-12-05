using System.ComponentModel.DataAnnotations;
using ApplicationMesApi.Models.Enums;

namespace ApplicationMesApi.Models.Dtos;

public sealed record RawMaterialDto(
    int Id,
    string PartNumber,
    string Description,
    decimal OnHandQty,
    UnitOfMeasure UnitOfMeasure,
    bool Enabled,
    DateTime Updated,
    string UpdatedBy);

public sealed class RawMaterialRequest
{
    [Required]
    [MaxLength(50)]
    public string PartNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal OnHandQty { get; set; }

    [EnumDataType(typeof(UnitOfMeasure))]
    public UnitOfMeasure UnitOfMeasure { get; set; }
}
