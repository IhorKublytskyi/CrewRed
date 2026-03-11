using Cocona;
using Cocona.Builder;
using CrewRed;
using CrewRed.CsvReaders;
using CrewRed.DataPreparing;
using CrewRed.DataStoring;
using CrewRed.DuplicationWriters;
using CrewRed.TaxiDataDistinct;
using CrewRed.TaxiDataParsers;
using Microsoft.Extensions.Configuration;

CoconaAppBuilder builder = CoconaApp.CreateBuilder();

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Services.AddCsvReader();
builder.Services.AddTaxiDataParser();
builder.AddTaxiDataHashSet();
builder.Services.AddDuplicationWriters();
builder.Services.AddDataPreparer();
builder.AddTaxiDataStorage();

var app = builder.Build();

app.AddCommand(async (
    string sourcePath, 
    string duplicatesPath,
    ICsvReader reader, 
    ITaxiDataParser parser, 
    ITaxiDataHashSet taxiDataHashSet,
    IDuplicationWriter duplicationWriter,
    IDataPreparer preparer,
    IDataStorage dataStorage,
    CoconaAppContext ctx) =>
{
    CancellationToken cancellationToken = ctx.CancellationToken;
    
    int totalCount = await reader
        .ReadAllLinesAsync(sourcePath, cancellationToken)
        .ParseAsync(parser, cancellationToken)
        .CheckOnDuplicationsAsync(sourcePath, taxiDataHashSet, cancellationToken)
        .WriteDuplicatesToFileAsync(duplicatesPath, duplicationWriter, cancellationToken)
        .Where(d => d.IsDuplicate is false)
        .Select(d => d.Data)
        .PrepareAsync(preparer, cancellationToken)
        .StoreAsync(sourcePath, dataStorage, cancellationToken)
        .CountAsync(cancellationToken);

    Console.WriteLine($"Total count of unique records: {totalCount}");
}).WithFilter(new GlobalExceptionHandler());

await app.RunAsync();