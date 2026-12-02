using System;

public class Clock 
{
    private const int MinutesInHour = 60;
    private const int HoursInDay = 24;
    private const int MinutesInDay = HoursInDay * MinutesInHour;

    private readonly int _totalMinutes;

    public Clock(int hours, int minutes)
    {
        int rawMinutes = hours * MinutesInHour + minutes;
        _totalMinutes = ((rawMinutes % MinutesInDay) + MinutesInDay) % MinutesInDay;
    }

    public int Hours => _totalMinutes / MinutesInHour;

    public int Minutes => _totalMinutes % MinutesInHour;

    public Clock Add(int minutesToAdd) => new Clock(Hours, Minutes + minutesToAdd);

    public Clock Subtract(int minutesToSubtract) => new Clock(Hours, Minutes - minutesToSubtract);

    public bool Equals(Clock? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return _totalMinutes == other._totalMinutes;
    }

    public override bool Equals(object? obj) => Equals(obj as Clock);

    public override int GetHashCode() => _totalMinutes.GetHashCode();

    public static bool operator ==(Clock? left, Clock? right) => Equals(left, right);

    public static bool operator !=(Clock? left, Clock? right) => !Equals(left, right);

    public override string ToString() => $"{Hours:D2}:{Minutes:D2}";
}