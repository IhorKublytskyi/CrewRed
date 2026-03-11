using CrewRed.TaxiDataDistinct.Data;
using CrewRed.TaxiDataDistinct.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrewRed.TaxiDataDistinct;

internal class TaxiDataHashSet : ITaxiDataHashSet
{
    private readonly IDbContextFactory<TaxiDataHashSetDbContext> _dbContextFactory;

    public TaxiDataHashSet(IDbContextFactory<TaxiDataHashSetDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }
    
    public async ValueTask<bool> TryAddAsync(TaxiDataEntity data, CancellationToken cancellationToken)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        try
        {
            await db.AddAsync(data, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }

    public async ValueTask<SourceNameEntity> InitializeAsync(string name, CancellationToken cancellationToken)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var sourceNameEntity = new SourceNameEntity { Name = name };
        
        await db.AddAsync(sourceNameEntity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        
        return sourceNameEntity;
    }

    public async ValueTask RemoveAsync(SourceNameEntity sourceNameEntity, CancellationToken cancellationToken)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.SourceNameEntities
            .Where(x => x.Id == sourceNameEntity.Id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}