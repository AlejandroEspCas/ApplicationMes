namespace ApplicationMesApi.Models.Entities;

public interface IAuditable
{
    DateTime Updated { get; set; }

    string UpdatedBy { get; set; }
}
