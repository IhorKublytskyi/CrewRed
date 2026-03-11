namespace CrewRed.TaxiDataDistinct.Data.Entities;

public class TaxiDataEntity
{
    public int Id { get; set; }
    public int SourceNameId { get; set; }
    public DateTime Pickup { get; set; }
    public DateTime DropOff { get; set; }
    public int PassengerCount { get; set; }
    public SourceNameEntity SourceNameEntity { get; set; }
}