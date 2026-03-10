namespace CrewRed.DataPreparing;

public class DataPreparer : IDataPreparer
{
    public string DefineFwdFlag(bool storeAndFwdFlag)
    {
        return storeAndFwdFlag ? "Yes" : "No";
    }

    public DateTime ApplyFormat(DateTime dateTime)
    {
        return dateTime.ToUniversalTime();
    }

    public TimeSpan CalculateTravelingTime(DateTime pickup, DateTime dropOff)
    {
        return dropOff - pickup;
    }
}