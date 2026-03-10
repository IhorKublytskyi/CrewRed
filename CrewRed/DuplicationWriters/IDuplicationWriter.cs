namespace CrewRed.DuplicationWriters;

public interface IDuplicationWriter
{
    ValueTask WriteAsync(string path, TaxiDataDuplication[] data, CancellationToken cancellationToken);
}