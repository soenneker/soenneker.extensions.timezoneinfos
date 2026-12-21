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
}
