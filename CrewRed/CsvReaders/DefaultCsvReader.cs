namespace CrewRed.CsvReaders;

internal class DefaultCsvReader : ICsvReader
{
    public IAsyncEnumerable<string> ReadAllLinesAsync(string filePath, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("The file path cannot be null, empty, or whitespace.", nameof(filePath));
        }

        if(File.Exists(filePath) is false)
        {
            throw new FileNotFoundException($"The file '{filePath}' was not found.");
        }

        if (filePath.EndsWith(".csv") is false)
        {
            throw new InvalidDataException($"The file '{filePath}' is not a valid CSV file.");
        }
        
        return File.ReadLinesAsync(filePath, cancellationToken);
    }
}