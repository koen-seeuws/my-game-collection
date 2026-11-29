using System.Globalization;

namespace MyGameCollection.Presentation.Contracts;

/// <summary>When something came out: a year, optionally with a month, optionally with a day.</summary>
public readonly record struct ReleaseDateDto(int Year, int? Month = null, int? Day = null) : IComparable<ReleaseDateDto>
{
    public static ReleaseDateDto FromDate(DateOnly date) => new(date.Year, date.Month, date.Day);

    /// <summary>Earlier first; a date only known by its year comes before the dates in that year.</summary>
    public int CompareTo(ReleaseDateDto other) =>
        (Year, Month ?? 0, Day ?? 0).CompareTo((other.Year, other.Month ?? 0, other.Day ?? 0));

    /// <summary>As precise as known, e.g. "14 Sep 2001", "Sep 2001" or "2001".</summary>
    public override string ToString() => (Month, Day) switch
    {
        ({ } month, { } day) => new DateOnly(Year, month, day).ToString("d MMM yyyy", CultureInfo.CurrentCulture),
        ({ } month, null) => new DateOnly(Year, month, 1).ToString("MMM yyyy", CultureInfo.CurrentCulture),
        _ => Year.ToString(CultureInfo.InvariantCulture)
    };
}
