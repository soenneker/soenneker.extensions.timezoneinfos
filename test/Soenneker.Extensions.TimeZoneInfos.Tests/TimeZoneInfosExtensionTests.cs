using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.TimeZoneInfos.Tests;

public sealed class TimeZoneInfosExtensionTests : UnitTest
{
    [Test]
    [Arguments("AMERICA/NEW_YORK", "ET")]
    [Arguments("america/chicago", "CT")]
    [Arguments("America/Denver", "MT")]
    [Arguments("America/Los_Angeles", "PT")]
    [Arguments("eastern standard time", "ET")]
    [Arguments("Central Standard Time", "CT")]
    [Arguments("Mountain Standard Time", "MT")]
    [Arguments("Pacific Standard Time", "PT")]
    [Arguments("America/Phoenix", "Unknown")]
    public async System.Threading.Tasks.Task Maps_known_ids_case_insensitively(string id, string expected)
    {
        var zone = System.TimeZoneInfo.CreateCustomTimeZone(id, System.TimeSpan.Zero, id, id);
        await Assert.That(zone.ToSimpleAbbreviation()).IsEqualTo(expected);
    }

    [Test]
    public async System.Threading.Tasks.Task Resolves_gap_and_earlier_fold_instant()
    {
        var zone = System.TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        var gap = zone.ResolveLocalBoundaryToUtc(new System.DateTime(2026, 3, 8, 2, 30, 0));
        var fold = zone.ResolveLocalBoundaryToUtc(new System.DateTime(2026, 11, 1, 1, 30, 0));
        await Assert.That(gap).IsEqualTo(new System.DateTime(2026, 3, 8, 7, 0, 0, System.DateTimeKind.Utc));
        await Assert.That(fold).IsEqualTo(new System.DateTime(2026, 11, 1, 5, 30, 0, System.DateTimeKind.Utc));
    }
}
