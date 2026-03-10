namespace CrewRed.CsvReaders;

public interface ICsvReader
{
    IAsyncEnumerable<string> ReadAllLinesAsync(string filePath, CancellationToken cancellationToken); 
}