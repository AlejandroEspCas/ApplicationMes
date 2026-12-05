using System.ComponentModel.DataAnnotations;

namespace ApplicationMesApi.Models.Dtos;

public sealed record CustomerDto(
    int Id,
    string Name,
    string CustomerCode,
    bool Enabled,
    DateTime Updated,
    string UpdatedBy);

public sealed class CustomerRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string CustomerCode { get; set; } = string.Empty;
}

public sealed class SetEnabledRequest
{
    public bool Enabled { get; set; }
}
