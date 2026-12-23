using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.TimeZoneInfos;

/// <summary>
/// A collection of helpful TimeZoneInfo extension methods
/// </summary>
public static class TimeZoneInfosExtension
{
    /// <summary>
    /// Converts a TimeZoneInfo to its corresponding simple abbreviation.
    /// </summary>
    /// <param name="timeZone">The TimeZoneInfo instance.</param>
    /// <returns>The abbreviation (e.g., "ET", "CT", "MT", "PT"), or "Unknown" if the time zone is not recognized.</returns>
    [Pure, MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToSimpleAbbreviation(this System.TimeZoneInfo timeZone)
    {
        string id = timeZone.Id;
        return id.Length switch
        {
            14 when id.Equals("America/Denver", StringComparison.OrdinalIgnoreCase) => "MT",
            15 when id.Equals("America/Chicago", StringComparison.OrdinalIgnoreCase) => "CT",
            16 when id.Equals("America/New_York", StringComparison.OrdinalIgnoreCase) => "ET",
            19 when id.Equals("America/Los_Angeles", StringComparison.OrdinalIgnoreCase) => "PT",
            21 when id.Equals("Eastern Standard Time", StringComparison.OrdinalIgnoreCase) => "ET",
            21 when id.Equals("Central Standard Time", StringComparison.OrdinalIgnoreCase) => "CT",
            21 when id.Equals("Pacific Standard Time", StringComparison.OrdinalIgnoreCase) => "PT",
            22 when id.Equals("Mountain Standard Time", StringComparison.OrdinalIgnoreCase) => "MT",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Resolves a local wall-clock boundary to UTC. Advances through gaps one minute at a time
    /// and selects the earlier UTC instant when the clock repeats.
    /// </summary>
    public static System.DateTime ResolveLocalBoundaryToUtc(this TimeZoneInfo timeZone, System.DateTime boundary)
    {
        boundary = System.DateTime.SpecifyKind(boundary, DateTimeKind.Unspecified);
        while (timeZone.IsInvalidTime(boundary))
            boundary = boundary.AddMinutes(1);

        if (!timeZone.IsAmbiguousTime(boundary))
            return TimeZoneInfo.ConvertTimeToUtc(boundary, timeZone);

        System.TimeSpan[] offsets = timeZone.GetAmbiguousTimeOffsets(boundary);
        long ticks = boundary.Ticks - Math.Max(offsets[0].Ticks, offsets[1].Ticks);
        return new System.DateTime(Math.Clamp(ticks, 0, System.DateTime.MaxValue.Ticks), DateTimeKind.Utc);
    }
}
