using ApplicationMesApi.Models.Enums;

namespace ApplicationMesApi.Models.Entities;

public sealed class Wip : IAuditable
{
    public int Id { get; set; }

    public string SerialNumber { get; set; } = string.Empty;

    public string WorkOrder { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public string PartNumber { get; set; } = string.Empty;

    public Operation Operation { get; set; }

    public WipStatus Status { get; set; }

    public bool Enabled { get; set; } = true;

    public DateTime Updated { get; set; }

    public string UpdatedBy { get; set; } = string.Empty;

    public ICollection<WipRawMaterial> WipRawMaterials { get; set; } = new List<WipRawMaterial>();
}
