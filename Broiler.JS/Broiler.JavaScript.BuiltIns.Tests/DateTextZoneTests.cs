using System;
using System.Globalization;

namespace Broiler.JavaScript.BuiltIns.Tests;

// The date texts outside the Date Time String Format, which the shared library's web dialect reads as V8 does. In
// UTC a text whose zone is passed over looks right, so each case runs in zones on both sides of it. The expected
// values are V8's (Node.js 22.22), other than where a comment says otherwise. The collection runs alone.
[Collection(nameof(NewYorkZoneCollection))]
public sealed class DateTextZoneTests : IDisposable
{
    public static TheoryData<string> Zones => ["Europe/Berlin", "America/New_York", "Asia/Kolkata", "UTC"];

    private static void SetZone(string zone)
    {
        Environment.SetEnvironmentVariable("TZ", zone);
        TestCultureInitializer.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById(zone));
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("TZ", "UTC");
        TestCultureInitializer.SetLocalTimeZone(TimeZoneInfo.Utc);
    }

    // The value of each expression, one per line, so that one realm answers a whole table.
    private static void Same(string zone, params (string Text, string Expected)[] cases)
    {
        SetZone(zone);
        foreach (var (text, expected) in cases)
            Assert.Equal($"{zone}: {text} = {expected}", $"{zone}: {text} = " + SharedDateAlgorithmTests.Eval($"String(Date.parse(\"{text}\"))"));
    }

    [Theory]
    [MemberData(nameof(Zones))]
    public void A_stated_zone_is_read_in_every_local_zone(string zone) => Same(zone,
        ("Wed Oct 10 20:19:24 +0000 2018", "1539202764000"),
        ("Wed Oct 10 20:19:24 -0700 2018", "1539227964000"),
        ("Wed Oct 10 20:19:24 UTC 2018", "1539202764000"),
        ("Jan 1, 2027 12:00:00 EST", "1798822800000"),
        ("Jan 1, 2027 12:00:00 PST", "1798833600000"),
        ("Jul 4, 2020 8:19 PM EDT", "1593908340000"),
        ("Fri, 01 Jan 2027 12:00:00 -0500", "1798822800000"),
        ("Fri, 01 Jan 2027 12:00:00 EST", "1798822800000"),
        ("Fri, 01 Jan 2027 12:00:00 GMT +0100", "1798801200000"),
        ("Fri Jan 01 2027 12:00:00 GMT", "1798804800000"),
        ("2027-01-01 12:00:00 EST", "1798822800000"),
        ("2027/01/01 12:00:00 +0100", "1798801200000"));

    // A word after the clock that is no zone V8 knows makes the text no date, where it was passed over and the text
    // read as local time.
    [Theory]
    [MemberData(nameof(Zones))]
    public void An_unknown_zone_is_no_date(string zone) => Same(zone,
        ("Jan 1, 2027 12:00:00 CET", "NaN"),
        ("Jan 1, 2027 12:00:00 JST", "NaN"),
        ("Jan 1, 2027 at 12:00:00 GMT+0100", "NaN"));

    // This engine's own reading of a clock alone, which V8 refuses: GMT was passed over, and GMT+0000 was not.
    [Theory]
    [MemberData(nameof(Zones))]
    public void A_clock_alone_keeps_its_GMT(string zone)
    {
        SetZone(zone);
        Assert.Equal("72000000", SharedDateAlgorithmTests.Eval("String(((Date.parse('20:00:00 GMT') % 864e5) + 864e5) % 864e5)"));
    }

    [Theory]
    [InlineData("Europe/Berlin", "1798801200000")]
    [InlineData("America/New_York", "1798822800000")]
    public void A_text_without_a_zone_is_local_time(string zone, string noon) => Same(zone,
        ("Jan 1, 2027 12:00:00", noon),
        ("Fri Jan 01 2027 12:00", noon),
        ("1 January 2027 12:00 PM", noon),
        ("2027-1-1 12:00", noon),
        ("1/1/2027 12:00", noon));

    // The renderings read back, in the years V8's do not too (ECMA-262 21.4.3.2). toString's is held to the minute:
    // an offset before standard time has seconds (Berlin's is 0:53:28), which GMT+0053 cannot write.
    [Theory]
    [MemberData(nameof(Zones))]
    public void Renderings_read_back(string zone)
    {
        SetZone(zone);
        Assert.Equal("", SharedDateAlgorithmTests.Eval(
            "var bad = []; for (var y of [-271820, -1000, -1, 0, 1, 50, 99, 100, 999, 2027, 9999, 10000, 275759]) {" +
            " var d = new Date(0); d.setUTCFullYear(y, 5, 15);" +
            " for (var s of [d.toUTCString(), d.toISOString()]) if (Date.parse(s) !== d.getTime()) bad.push(s);" +
            " if (!(Math.abs(Date.parse(String(d)) - d.getTime()) < 6e4)) bad.push(String(d)); } bad.join()"));
    }

    // The host's culture decides nothing the web dialect reads; what that refuses, the culture still reads (SJL-D-17).
    [Fact]
    public void The_culture_reads_only_what_the_web_dialect_refuses()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            Same("Europe/Berlin",
                ("1/2/2020 1:30 PM", "1577968200000"),
                ("01.02.2020 13:30", "1577968200000"),
                ("15.01.2027", "1799967600000"));
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }
}
