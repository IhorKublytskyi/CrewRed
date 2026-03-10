namespace CrewRed.TaxiDataParsers;

public interface ITaxiDataParser
{
    void Initialize(string headers);
    TaxiData Parse(string line);
}