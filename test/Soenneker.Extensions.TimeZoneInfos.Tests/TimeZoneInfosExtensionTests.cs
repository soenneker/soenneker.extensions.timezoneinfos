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
}
