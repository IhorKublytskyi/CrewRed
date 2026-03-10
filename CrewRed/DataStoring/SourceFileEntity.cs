namespace CrewRed.DataStoring;

public class SourceFileEntity
{
    public int Id { get; set; } 
    public string Path { get; set; }
    public ICollection<TaxiRideEntity> TaxiDataEntities { get; set; } = [];
}