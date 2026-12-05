namespace ApplicationMesApi.Models.Entities;

public sealed class WipRawMaterial
{
    public int Id { get; set; }

    public int WipId { get; set; }

    public Wip? Wip { get; set; }

    public int RawMaterialId { get; set; }

    public RawMaterial? RawMaterial { get; set; }

    public decimal QuantityUsed { get; set; }
}
