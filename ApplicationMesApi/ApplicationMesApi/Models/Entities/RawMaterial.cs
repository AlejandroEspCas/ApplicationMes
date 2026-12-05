using ApplicationMesApi.Models.Enums;

namespace ApplicationMesApi.Models.Entities;

public sealed class RawMaterial : IAuditable
{
    public int Id { get; set; }

    public string PartNumber { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal OnHandQty { get; set; }

    public UnitOfMeasure UnitOfMeasure { get; set; }

    public bool Enabled { get; set; } = true;

    public DateTime Updated { get; set; }

    public string UpdatedBy { get; set; } = string.Empty;

    public ICollection<WipRawMaterial> WipRawMaterials { get; set; } = new List<WipRawMaterial>();
}
