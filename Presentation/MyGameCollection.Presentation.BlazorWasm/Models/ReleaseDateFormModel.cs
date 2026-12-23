using System.ComponentModel.DataAnnotations;

namespace MyGameCollection.Presentation.BlazorWasm.Models;

/// <summary>
/// The release date fields of the game and console forms: a year, optionally with a month, optionally with a day,
/// so a release only known by its year can still be entered.
/// </summary>
public abstract class ReleaseDateFormModel : IValidatableObject
{
    [Display(Name = "Release year")]
    [Range(CollectionItemLimits.MinReleaseYear, CollectionItemLimits.MaxReleaseYear)]
    public int? ReleaseYear { get; set; }

    /// <summary>Clearing the month clears the day too, which means nothing without it.</summary>
    [Range(1, 12)]
    public int? ReleaseMonth
    {
        get;
        set
        {
            field = value;
            if (value is null)
                ReleaseDay = null;
        }
    }

    [Display(Name = "Day")]
    [Range(1, 31)]
    public int? ReleaseDay { get; set; }

    /// <summary>The fields as one release date; empty without a year.</summary>
    public ReleaseDateDto? ReleaseDate
    {
        get => ReleaseYear is { } year ? new ReleaseDateDto(year, ReleaseMonth, ReleaseDay) : null;
        set => (ReleaseYear, ReleaseMonth, ReleaseDay) = (value?.Year, value?.Month, value?.Day);
    }

    /// <summary>Checks the fields together: a month or day needs a year, and the day has to exist.</summary>
    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReleaseYear is null && (ReleaseMonth is not null || ReleaseDay is not null))
            yield return new ValidationResult("Enter the release year as well.", [nameof(ReleaseYear)]);
        else if (ReleaseDateProblem is { } problem && ReleaseYear is >= CollectionItemLimits.MinReleaseYear and <= CollectionItemLimits.MaxReleaseYear)
            yield return new ValidationResult(problem, [ReleaseMonth is null ? nameof(ReleaseMonth) : nameof(ReleaseDay)]);
    }

    /// <summary>Why the fields don't make a release date (the same check as the server's); empty when they do.</summary>
    private string? ReleaseDateProblem => ReleaseDate is not { } date ? null
        : date.Month is < 1 or > 12 ? "The release month must be between 1 and 12."
        : date.Day is not null && date.Month is null ? "Enter the release month as well as the day."
        : date.Day is < 1 || date.Day > DateTime.DaysInMonth(date.Year, date.Month ?? 1) ? "That day does not exist in the release month."
        : null;
}
