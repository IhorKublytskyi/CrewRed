namespace CrewRed.DuplicationWriters;

public class DuplicationWriter : IDuplicationWriter
{
    public async ValueTask WriteAsync(string path, TaxiDataDuplication[] data, CancellationToken cancellationToken)
    {
        if (File.Exists(path) is false)
        {
            await CreateFileWithHeadersAsync(path, cancellationToken);
        }

        var content = data.Select(d => d.ToString());
        
        await File.AppendAllLinesAsync(path, content, cancellationToken );
    }
    
    private async ValueTask CreateFileWithHeadersAsync(string path, CancellationToken cancellationToken)
    {
        const string headers = "tpep_pickup_datetime,tpep_dropoff_datetime,passenger_count,trip_distance,store_and_fwd_flag,PULocationID,DOLocationID,fare_amount,tip_amount";
        
        await File.WriteAllTextAsync(path, headers, cancellationToken);
    }
}