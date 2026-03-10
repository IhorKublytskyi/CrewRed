namespace CrewRed.DuplicationWriters;

public record TaxiDataDuplication
{
    public DateTime Pickup { get; set; }
    public DateTime DropOff { get; set; }
    public int PassengerCount { get; set; }
    public decimal TripDistance { get; set; }
    public bool StoreAndFwdFlag { get; set; }
    public int PuLocationId { get; set; }
    public int DoLocationId { get; set; }
    public decimal FareAmount { get; set; }
    public decimal TipAmount { get; set; }

    public override string ToString()
    {
        const string separator = ",";
        
        return string.Join(separator, Pickup, DropOff, PassengerCount, TripDistance, StoreAndFwdFlag, PuLocationId, DoLocationId, FareAmount, TipAmount);
    }
}