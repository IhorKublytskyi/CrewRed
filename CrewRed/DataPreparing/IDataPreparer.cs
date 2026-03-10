namespace CrewRed.DataPreparing;

public interface IDataPreparer
{
    string DefineFwdFlag(bool storeAndFwdFlag);
    DateTime ApplyFormat(DateTime dateTime);
    TimeSpan CalculateTravelingTime(DateTime pickup, DateTime dropOff);
}

