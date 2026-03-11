using CrewRed.TaxiDataDistinct.Data.Entities;

namespace CrewRed.TaxiDataDistinct;

public interface ITaxiDataHashSet
{
    ValueTask<bool> TryAddAsync(TaxiDataEntity data, CancellationToken cancellationToken);
    ValueTask<SourceNameEntity> InitializeAsync(string name, CancellationToken cancellationToken);
    ValueTask RemoveAsync(SourceNameEntity sourceNameEntity, CancellationToken cancellationToken);
}