using CrewRed.TaxiDataParsers;

namespace CrewRed;

internal record TaxiDataDuplicationResult(TaxiData Data, bool IsDuplicate);