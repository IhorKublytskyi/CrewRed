namespace CrewRed.TaxiDataParsers;

public class InvalidTaxiDataException : Exception
{
    public InvalidTaxiDataException(string message) : base(message)
    {
    }
}
