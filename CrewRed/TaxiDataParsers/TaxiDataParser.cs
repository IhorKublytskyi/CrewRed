using System.Globalization;

namespace CrewRed.TaxiDataParsers;

internal class TaxiDataParser : ITaxiDataParser
{
    private readonly Dictionary<string, int> _headers = [];
   
    public void Initialize(string headers)
    {
        var headerArray = headers.Split(',');
        for (int i = 0; i < headerArray.Length; i++)
        {
            _headers[headerArray[i]] = i;
        }
    }

    public TaxiData Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            throw new InvalidTaxiDataException("Line is empty or whitespace.");
        
        var values = line.Split(',');
        
        if(values is null || values.Length < _headers.Count)
            throw new InvalidTaxiDataException("Not enough values in the line.");
        
        if (!DateTime.TryParse(values[_headers["tpep_pickup_datetime"]], CultureInfo.InvariantCulture, DateTimeStyles.None, out var pickup))
            throw new InvalidTaxiDataException($"Invalid pickup datetime: {values[_headers["tpep_pickup_datetime"]]}");
        
        if (!DateTime.TryParse(values[_headers["tpep_dropoff_datetime"]], CultureInfo.InvariantCulture, DateTimeStyles.None, out var dropOff))
            throw new InvalidTaxiDataException($"Invalid dropoff datetime: {values[_headers["tpep_dropoff_datetime"]]}");
        
        if (!int.TryParse(values[_headers["passenger_count"]], out var passengerCount))
            throw new InvalidTaxiDataException($"Invalid passenger count: {values[_headers["passenger_count"]]}");
        
        if (!decimal.TryParse(values[_headers["trip_distance"]], NumberStyles.Float, CultureInfo.InvariantCulture, out var tripDistance))
            throw new InvalidTaxiDataException($"Invalid trip distance: {values[_headers["trip_distance"]]}");
        
        if (!int.TryParse(values[_headers["PULocationID"]], out var puLocationId))
            throw new InvalidTaxiDataException($"Invalid PU location ID: {values[_headers["PULocationID"]]}");
        
        if (!int.TryParse(values[_headers["DOLocationID"]], out var doLocationId))
            throw new InvalidTaxiDataException($"Invalid DO location ID: {values[_headers["DOLocationID"]]}");
        
        if (!decimal.TryParse(values[_headers["fare_amount"]], NumberStyles.Float, CultureInfo.InvariantCulture, out var fareAmount))
            throw new InvalidTaxiDataException($"Invalid fare amount: {values[_headers["fare_amount"]]}");
        
        if (!decimal.TryParse(values[_headers["tip_amount"]], NumberStyles.Float, CultureInfo.InvariantCulture, out var tipAmount))
            throw new InvalidTaxiDataException($"Invalid tip amount: {values[_headers["tip_amount"]]}");
        
        return new TaxiData
        {
            Pickup = pickup,
            DropOff = dropOff,
            PassengerCount = passengerCount,
            TripDistance = tripDistance,
            StoreAndFwdFlag = values[_headers["store_and_fwd_flag"]] == "Y",
            PuLocationId = puLocationId,
            DoLocationId = doLocationId,
            FareAmount = fareAmount,
            TipAmount = tipAmount
        };
    }
}