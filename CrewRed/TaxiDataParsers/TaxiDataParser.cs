using System.Globalization;

namespace CrewRed.TaxiDataParsers;

internal class TaxiDataParser : ITaxiDataParser
{
    private readonly Dictionary<string, int> _headers = [];

    private int _pickupIndex;
    private int _dropOffIndex;
    private int _passengerCountIndex;
    private int _tripDistanceIndex;
    private int _storeAndFwdFlagIndex;
    private int _puLocationIdIndex;
    private int _doLocationIdIndex;
    private int _fareAmountIndex;
    private int _tipAmountIndex;

    public void Initialize(string headers)
    {
        var headerArray = headers.Split(',');

        for (var i = 0; i < headerArray.Length; i++) _headers[headerArray[i]] = i;
        
        _pickupIndex = _headers["tpep_pickup_datetime"];
        _dropOffIndex = _headers["tpep_dropoff_datetime"];
        _passengerCountIndex = _headers["passenger_count"];
        _tripDistanceIndex = _headers["trip_distance"];
        _storeAndFwdFlagIndex = _headers["store_and_fwd_flag"];
        _puLocationIdIndex = _headers["PULocationID"];
        _doLocationIdIndex = _headers["DOLocationID"];
        _fareAmountIndex = _headers["fare_amount"];
        _tipAmountIndex = _headers["tip_amount"];
    }

    public TaxiData Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            throw new InvalidTaxiDataException("Line is empty or whitespace.");

        var values = line.Split(',');

        if (values.Length <= _tipAmountIndex)
            throw new InvalidTaxiDataException("Not enough values in the line.");

        var pickup = ParseDateTime(values[_pickupIndex], "pickup_datetime");
        var dropOff = ParseDateTime(values[_dropOffIndex], "dropoff_datetime");
        var passengerCount = ParseInt(values[_passengerCountIndex], "passenger_count");
        var tripDistance = ParseDecimal(values[_tripDistanceIndex], "trip_distance");
        var puLocationId = ParseInt(values[_puLocationIdIndex], "PULocationID");
        var doLocationId = ParseInt(values[_doLocationIdIndex], "DOLocationID");
        var fareAmount = ParseDecimal(values[_fareAmountIndex], "fare_amount");
        var tipAmount = ParseDecimal(values[_tipAmountIndex], "tip_amount"); 

        return new TaxiData
        {
            Pickup = pickup,
            DropOff = dropOff,
            PassengerCount = passengerCount,
            TripDistance = tripDistance,
            StoreAndFwdFlag = values[_storeAndFwdFlagIndex] == "Y",
            PuLocationId = puLocationId,
            DoLocationId = doLocationId,
            FareAmount = fareAmount,
            TipAmount = tipAmount
        };
    }

    private static int ParseInt(string value, string fieldName)
    {
        if (int.TryParse(value, out int result))
            return result;

        throw new InvalidTaxiDataException($"Invalid {fieldName}: {value}");
    }

    private static decimal ParseDecimal(string value, string fieldName)
    {
        if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal result))
            return result;

        throw new InvalidTaxiDataException($"Invalid {fieldName}: {value}");
    }

    private static DateTime ParseDateTime(string value, string fieldName)
    {
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            return result;

        throw new InvalidTaxiDataException($"Invalid {fieldName}: {value}");
    }
}