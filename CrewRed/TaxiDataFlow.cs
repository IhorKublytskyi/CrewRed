using System.Runtime.CompilerServices;
using CrewRed.DataPreparing;
using CrewRed.DataStoring;
using CrewRed.DuplicationWriters;
using CrewRed.TaxiDataDistinct;
using CrewRed.TaxiDataDistinct.Data.Entities;
using CrewRed.TaxiDataParsers;

namespace CrewRed;

internal static class TaxiDataFlow
{
    public static async IAsyncEnumerable<TaxiData> ParseAsync(this IAsyncEnumerable<string> lines, 
        ITaxiDataParser parser, 
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var asyncEnumerator = lines.GetAsyncEnumerator(cancellationToken);
        
        var headers = await asyncEnumerator.MoveNextAsync() 
            ? asyncEnumerator.Current 
            : throw new InvalidOperationException("No lines to parse.");
        
        parser.Initialize(headers);
        
        while (await asyncEnumerator.MoveNextAsync())
        {
            TaxiData? data;
            
            try
            {
                data = parser.Parse(asyncEnumerator.Current);
            }
            catch (InvalidTaxiDataException)
            {
                continue;
            }
            
            yield return data;
        }
    }
    
    public static async IAsyncEnumerable<TaxiDataDuplicationResult> CheckOnDuplicationsAsync(this IAsyncEnumerable<TaxiData> data, string name,
        ITaxiDataHashSet hashSet, 
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var sourceNameEntity = await hashSet.InitializeAsync(name, cancellationToken);

        await foreach (var item in data.WithCancellation(cancellationToken))
        {
            TaxiDataEntity entity = new TaxiDataEntity
            {
                Pickup = item.Pickup,
                DropOff = item.DropOff,
                PassengerCount = item.PassengerCount,
                SourceNameId = sourceNameEntity.Id
            };

            bool isDuplicate = await hashSet.TryAddAsync(entity, cancellationToken);
            
            yield return new TaxiDataDuplicationResult(item, isDuplicate);
        }

        await hashSet.RemoveAsync(sourceNameEntity, cancellationToken);
    }

    public static async IAsyncEnumerable<TaxiDataDuplicationResult> WriteDuplicatesToFileAsync(
        this IAsyncEnumerable<TaxiDataDuplicationResult> data, 
        string path,
        IDuplicationWriter writer,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var duplicationsResultChunk in data.Chunk(100).WithCancellation(cancellationToken))
        {
            var taxiDataDuplications = duplicationsResultChunk
                .Where(d => d.IsDuplicate)
                .Select(taxiData => new TaxiDataDuplication
                {
                    Pickup = taxiData.Data.Pickup,
                    DropOff = taxiData.Data.DropOff,
                    PassengerCount = taxiData.Data.PassengerCount,
                    TripDistance = taxiData.Data.TripDistance,
                    StoreAndFwdFlag = taxiData.Data.StoreAndFwdFlag,
                    PuLocationId = taxiData.Data.PuLocationId,
                    DoLocationId = taxiData.Data.DoLocationId,
                    FareAmount = taxiData.Data.FareAmount,
                    TipAmount = taxiData.Data.TipAmount
                })
                .ToArray();
            
            await writer.WriteAsync(path, taxiDataDuplications, cancellationToken);
            
            foreach (var duplicationResult in duplicationsResultChunk)
            {
                yield return duplicationResult;
            }
        }
    }

    public static async IAsyncEnumerable<TaxiRideEntity> PrepareAsync(this IAsyncEnumerable<TaxiData> data,
        IDataPreparer preparer,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var item in data.WithCancellation(cancellationToken))
        {
            yield return new TaxiRideEntity
            {
                Pickup = preparer.ApplyFormat(item.Pickup),
                DropOff = preparer.ApplyFormat(item.DropOff),
                TravelingTime = preparer.CalculateTravelingTime(item.Pickup, item.DropOff),
                PassengerCount = item.PassengerCount,
                TripDistance = item.TripDistance,
                StoreAndFwdFlag = preparer.DefineFwdFlag(item.StoreAndFwdFlag),
                PuLocationId = item.PuLocationId,
                DoLocationId = item.DoLocationId,
                FareAmount = item.FareAmount,
                TipAmount = item.TipAmount,
            };
        }
    } 
    
    public static async IAsyncEnumerable<TaxiRideEntity> StoreAsync(this IAsyncEnumerable<TaxiRideEntity> data,
        string path,
        IDataStorage storage,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var source = await storage.InitializeNewFileAsync(path, cancellationToken);

        await foreach (var entities in data.Chunk(100).WithCancellation(cancellationToken))
        {
            foreach (var e in entities)
            {
                e.SourceNameId = source.Id;
                
                yield return e;
            }

            await storage.StoreDataAsync(entities, cancellationToken);
        }
    }
}