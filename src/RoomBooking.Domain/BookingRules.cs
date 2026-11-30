using System.Globalization;

namespace RoomBooking.Domain;

/// <summary>The rules a new booking must satisfy.</summary>
/// <remarks>All times are office-local; no time zone conversion happens here.</remarks>
public static class BookingRules
{
    public static readonly TimeOnly OpeningTime = new(9, 0);
    public static readonly TimeOnly ClosingTime = new(19, 0);
    public static readonly TimeSpan MinimumDuration = TimeSpan.FromMinutes(15);
    /// <summary>Minimum free time between two bookings of the same room; a gap of exactly this length is allowed.</summary>
    public static readonly TimeSpan MinimumGap = TimeSpan.FromMinutes(10);

    public const int TitleMaxLength = 200;
    public const int OrganizerMaxLength = 100;

    /// <summary>Checks a new booking against the rules.</summary>
    /// <param name="request">The booking to check.</param>
    /// <param name="existingBookings">
    /// Bookings that already exist. The caller must pass every booking of the same room that intersects
    /// <see cref="WithMinimumGap"/>(<c>request.Start</c>, <c>request.End</c>), so that both overlaps and bookings
    /// less than <see cref="MinimumGap"/> away are found. Other bookings (other rooms, or farther away than the gap)
    /// are ignored, so the caller may pass more than needed.
    /// </param>
    /// <returns>Every broken rule; an empty list means the booking is valid.</returns>
    public static IReadOnlyList<BookingError> Validate(BookingRequest request, IEnumerable<Booking> existingBookings)
    {
        var errors = new List<BookingError>();

        CheckText(request.Title, "A topic", TitleMaxLength,
            BookingErrorCode.TitleRequired, BookingErrorCode.TitleTooLong, errors);
        CheckText(request.Organizer, "The organizer's name", OrganizerMaxLength,
            BookingErrorCode.OrganizerRequired, BookingErrorCode.OrganizerTooLong, errors);

        var timeErrors = CheckTimes(request.Start, request.End);
        errors.AddRange(timeErrors);

        // Overlap and the gap only make sense for an interval that is valid on its own.
        if (timeErrors.Count == 0)
        {
            var sameRoom = existingBookings
                .Where(b => b.RoomId == request.RoomId)
                .OrderBy(b => b.Start)
                .ToList();

            var conflict = sameRoom.FirstOrDefault(b => Overlaps(request.Start, request.End, b.Start, b.End));

            if (conflict is not null)
            {
                errors.Add(new BookingError(BookingErrorCode.Overlap, Invariant(
                    $"The room is already booked from {conflict.Start:HH:mm} to {conflict.End:HH:mm} (\"{conflict.Title}\").")));
            }
            else
            {
                // At most one conflict error: the gap is checked only when nothing overlaps.
                var (gapStart, gapEnd) = WithMinimumGap(request.Start, request.End);
                var tooClose = sameRoom.FirstOrDefault(b => Overlaps(gapStart, gapEnd, b.Start, b.End));

                if (tooClose is not null)
                {
                    errors.Add(new BookingError(BookingErrorCode.GapTooShort, Invariant(
                        $"The room is booked from {tooClose.Start:HH:mm} to {tooClose.End:HH:mm} (\"{tooClose.Title}\"); bookings of the same room need at least {MinimumGap.TotalMinutes:0} minutes between them.")));
                }
            }
        }

        return errors;
    }

    /// <summary>
    /// Whether two half-open intervals [aStart, aEnd) and [bStart, bEnd) overlap.
    /// Back-to-back intervals (one ends exactly when the other starts) do not overlap.
    /// </summary>
    public static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd) =>
        aStart < bEnd && bStart < aEnd;

    /// <summary>
    /// The interval [start, end) widened by <see cref="MinimumGap"/> on both sides.
    /// Safe for any <see cref="DateTime"/>, including unvalidated input at the edges of the range:
    /// the result is clamped to <see cref="DateTime.MinValue"/> and <see cref="DateTime.MaxValue"/>.
    /// </summary>
    public static (DateTime Start, DateTime End) WithMinimumGap(DateTime start, DateTime end) => (
        // Compare distances to the bounds, not shifted times: shifting a time past a bound throws.
        start - DateTime.MinValue < MinimumGap ? DateTime.MinValue : start - MinimumGap,
        DateTime.MaxValue - end < MinimumGap ? DateTime.MaxValue : end + MinimumGap);

    private static void CheckText(string? value, string what, int maxLength,
        BookingErrorCode requiredCode, BookingErrorCode tooLongCode, List<BookingError> errors)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add(new BookingError(requiredCode, $"{what} is required."));
        }
        else if (value.Trim().Length > maxLength)
        {
            errors.Add(new BookingError(tooLongCode, $"{what} must be at most {maxLength} characters long."));
        }
    }

    private static List<BookingError> CheckTimes(DateTime start, DateTime end)
    {
        var errors = new List<BookingError>();

        if (start >= end)
        {
            errors.Add(new BookingError(BookingErrorCode.StartNotBeforeEnd,
                "The start time must be before the end time."));
            return errors;
        }

        if (end - start < MinimumDuration)
        {
            errors.Add(new BookingError(BookingErrorCode.TooShort,
                Invariant($"A booking must last at least {MinimumDuration.TotalMinutes:0} minutes.")));
        }

        if (start.Date != end.Date)
        {
            errors.Add(new BookingError(BookingErrorCode.SpansMultipleDays,
                "A booking must start and end on the same day."));
        }
        else if (TimeOnly.FromDateTime(start) < OpeningTime || TimeOnly.FromDateTime(end) > ClosingTime)
        {
            errors.Add(new BookingError(BookingErrorCode.OutsideWorkingHours,
                Invariant($"Bookings are only allowed during working hours, {OpeningTime:HH:mm}–{ClosingTime:HH:mm}.")));
        }

        return errors;
    }

    // Messages must not depend on the server culture (e.g. its time separator).
    private static string Invariant(FormattableString message) => message.ToString(CultureInfo.InvariantCulture);
}
