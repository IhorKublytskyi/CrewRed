using CrewRed.DataStoring.Data;
using Microsoft.EntityFrameworkCore;

namespace CrewRed.DataStoring;

internal class DataStorage : IDataStorage
{
    private readonly IDbContextFactory<TaxiDataDbContext> _dbContextFactory;

    public DataStorage(IDbContextFactory<TaxiDataDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async ValueTask<SourceFileEntity> InitializeNewFileAsync(string path, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        var sourceNameEntity = new SourceFileEntity
        {
            Path = path
        };
        
        await dbContext.SourceNameEntities.AddAsync(sourceNameEntity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        
        return sourceNameEntity;
    }

    public async ValueTask StoreDataAsync(TaxiRideEntity[] data, CancellationToken cancellationToken)
    {
        await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        await dbContext.TaxiDataEntities.AddRangeAsync(data, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}