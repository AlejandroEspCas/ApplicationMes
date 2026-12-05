using System.ComponentModel.DataAnnotations;
using ApplicationMesApi.Models.Enums;

namespace ApplicationMesApi.Models.Dtos;

public sealed record WipDto(
    int Id,
    string SerialNumber,
    string WorkOrder,
    int CustomerId,
    string CustomerName,
    string PartNumber,
    Operation Operation,
    WipStatus Status,
    bool Enabled,
    DateTime Updated,
    string UpdatedBy);

public sealed class WipRequest
{
    [Required]
    [MaxLength(50)]
    public string SerialNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string WorkOrder { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(50)]
    public string PartNumber { get; set; } = string.Empty;

    [EnumDataType(typeof(Operation))]
    public Operation Operation { get; set; }

    [EnumDataType(typeof(WipStatus))]
    public WipStatus Status { get; set; }
}
