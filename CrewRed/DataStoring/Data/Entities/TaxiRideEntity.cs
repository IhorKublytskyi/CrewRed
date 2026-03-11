namespace CrewRed.DataStoring;

public class TaxiRideEntity
{
    public int Id { get; set; }
    public int SourceNameId { get; set; }
    public DateTime Pickup { get; set; }
    public DateTime DropOff { get; set; }
    public TimeSpan TravelingTime { get; set; }
    public int PassengerCount { get; set; }
    public decimal TripDistance { get; set; }
    public string StoreAndFwdFlag { get; set; }
    public int PuLocationId { get; set; }
    public int DoLocationId { get; set; }
    public decimal FareAmount { get; set; }
    public decimal TipAmount { get; set; }
    public SourceFileEntity SourceFileEntity { get; set; }
}