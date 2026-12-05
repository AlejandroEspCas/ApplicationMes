namespace ApplicationMesApi.Models.Entities;

public sealed class Customer : IAuditable
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CustomerCode { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;

    public DateTime Updated { get; set; }

    public string UpdatedBy { get; set; } = string.Empty;

    public ICollection<Wip> Wips { get; set; } = new List<Wip>();
}
