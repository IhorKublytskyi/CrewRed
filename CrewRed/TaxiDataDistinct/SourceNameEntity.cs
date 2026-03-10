namespace CrewRed.TaxiDataDistinct;

public class SourceNameEntity
{
    public int Id { get; set; } 
    public string Name { get; set; }
    public ICollection<TaxiDataEntity> TaxiDataEntities { get; set; } = [];
}