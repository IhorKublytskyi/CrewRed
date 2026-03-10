namespace CrewRed.DataStoring;

internal interface IDataStorage
{
    ValueTask<SourceFileEntity> InitializeNewFileAsync(string path, CancellationToken cancellationToken);
    ValueTask StoreDataAsync(TaxiRideEntity[] data, CancellationToken cancellationToken);
}