using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Broiler.ECMAScript.Generation.Intl;
using Broiler.ECMAScript.Runners;
using Xunit;

namespace Broiler.ECMAScript.Generation.Tests;

/// <summary>
/// The completeness test of the milestone's exit clause 3, read per embedding (decision JSD-0082, decision D5):
/// every locale of each list has every table its group carries - its own main data, or its CLDR parent's, and its
/// language's supplemental rules where CLDR states them - with decision D34's keys for every locale of Broiler.JS's
/// list, so that none falls back to <c>:</c> and one-digit hours for want of a key.
/// </summary>
public sealed class IntlCompletenessTests
{
    /// <summary>The tables of the main-data group, each holding lines keyed by a main-data locale.</summary>
    private static readonly string[] MainTables = ["NumberLocales", "Currencies", "Units", "ListPatterns", "RelativeTimes", "DisplayNames", "DateLocales"];

    /// <summary>The supplemental tables and the CLDR file and object each covers the languages of.</summary>
    private static readonly (string Table, string File, string Object)[] SupplementalTables =
    [
        ("Plurals", "plurals.json", "plurals-type-cardinal"),
        ("Ordinals", "ordinals.json", "plurals-type-ordinal"),
        ("PluralRanges", "pluralRanges.json", "plurals"),
        ("DayPeriods", "dayPeriods.json", "dayPeriodRuleSet"),
    ];

    /// <summary>The number keys every main-data locale holds: its symbols and patterns, and decision D34's clock data.</summary>
    private static readonly string[] NumberKeys =
    [
        "defaultNumberingSystem", "symbols.decimal", "symbols.group", "symbols.minusSign", "symbols.percentSign",
        "decimal.standard", "percent.standard", "currency.standard", "symbols.timeSeparator", "duration.hm", "duration.hms", "duration.ms",
    ];

    /// <summary>The date keys every main-data locale holds.</summary>
    private static readonly string[] DateKeys =
    [
        "months.format.wide.1", "days.format.wide.sun", "dateFormats.short", "timeFormats.short", "dateTime.medium", "atTime.medium",
        "zone.gmtFormat", "zone.regionFormat", "field.year",
    ];

    private static readonly Lazy<IntlTables> BroilerJs = new(static () => IntlDataHome.GenerateBroilerJs(IntlDataHome.Current));

    private static readonly Lazy<IntlTables> BroilerVm = new(static () => IntlDataHome.GenerateBroilerVm(IntlDataHome.Current));

    [Fact]
    public void Every_locale_of_Broiler_JS_s_list_has_every_table_its_group_carries()
    {
        var list = IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerJsList);
        Assert.Empty(Violations(BroilerJs.Value, list, rootResolvesToDefault: false));
    }

    [Fact]
    public void Every_locale_of_Broiler_VM_s_list_has_every_table_its_group_carries()
    {
        // Broiler.VM resolves a locale its data lacks, und among them, to its default locale, en-US (decision D7),
        // so its list carries no root data and und is held to nothing.
        var list = IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerVmList);
        Assert.Empty(Violations(BroilerVm.Value, list, rootResolvesToDefault: true));
    }

    /// <summary>The control: one locale's number lines removed, and one supplemental language's rules, are each reported.</summary>
    [Fact]
    public void A_locale_without_a_table_is_reported()
    {
        var list = IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerJsList);
        var tables = BroilerJs.Value;

        var numbers = Without(tables, "NumberLocales", static line => line.StartsWith("fr|", StringComparison.Ordinal));
        Assert.Contains("fr has no NumberLocales line", Violations(numbers, list, rootResolvesToDefault: false));
        Assert.Contains("fr-FR has no NumberLocales line through fr", Violations(numbers, list, rootResolvesToDefault: false));

        var clock = Without(tables, "NumberLocales", static line => line.StartsWith("lt|duration.hms|", StringComparison.Ordinal));
        Assert.Contains("lt has no NumberLocales key duration.hms", Violations(clock, list, rootResolvesToDefault: false));

        var plurals = Without(tables, "Plurals", static line => line.StartsWith("cy|", StringComparison.Ordinal));
        Assert.Contains("Plurals lacks cy, whose rules CLDR states", Violations(plurals, list, rootResolvesToDefault: false));

        // A default-content locale whose language has no main data in the list reaches only und, which is reported.
        var text = File.ReadAllText(IntlDataHome.ListPath(IntlDataHome.Current, IntlDataHome.BroilerJsList));
        var withKaGe = IntlLocaleList.Parse(text.Replace("locale jbo main\n", "locale jbo main\nlocale ka-GE\n", StringComparison.Ordinal));
        Assert.Contains("ka-GE", withKaGe.Locales);
        Assert.Contains("ka-GE reads its data through no main-data locale of its list", Violations(tables, withKaGe, rootResolvesToDefault: false));
    }

    /// <summary>
    /// Decision D34's data, as the decision states it for Broiler.JS's list: two-digit hours for <c>af</c> and
    /// <c>lt</c> (row U14), and <c>.</c> as the clock's separator for <c>da</c>, <c>en-DK</c>, <c>id</c> and
    /// <c>si</c> (row U13); and decision D21's symbols: root's for <c>arab</c>, and a locale's own where CLDR's XML
    /// states them and its <c>numbers.json</c> does not.
    /// </summary>
    [Fact]
    public void Decision_D34_s_and_D21_s_data_are_what_the_decisions_state()
    {
        var numbers = Lines(BroilerJs.Value["NumberLocales"]);
        var list = IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerJsList);

        Assert.Equal(["af", "lt"], list.MainDataLocales.Where(locale => numbers.Contains(locale + "|duration.hms|hh:mm:ss")));
        Assert.Equal(["da", "en-DK", "id", "si"], list.MainDataLocales.Where(locale => numbers.Contains(locale + "|symbols.timeSeparator|.")));

        Assert.Contains("und|symbols@arab.decimal|\\u066B", numbers);
        Assert.Contains("und|symbols@arab.group|\\u066C", numbers);
        Assert.Contains("und|symbols@arab.minusSign|\\u061C-", numbers);
        Assert.DoesNotContain(numbers, static line => line.StartsWith("und|symbols@beng.", StringComparison.Ordinal));

        // A LOCALE'S OWN, from common/main/<locale>.xml, which cldr-json's numbers.json leaves out: ko's minus sign,
        // sv's group and minus sign, ur's decimal separator, and nb's clock separator through its parent no.
        Assert.Contains("ko|symbols@arab.minusSign|\\u200F-", numbers);
        Assert.Contains("sv|symbols@arab.group|\\u00A0", numbers);
        Assert.Contains("sv|symbols@arab.minusSign|\\u061C\\u2212", numbers);
        Assert.Contains("ur|symbols@arab.decimal|\\u060C", numbers);
        Assert.Contains("nb|symbols@arab.timeSeparator|.", numbers);

        // fr's own arab minus sign is draft "unconfirmed", below the level cldr-json carries, so root's applies;
        // its plus sign is "contributed" and is fr's.
        Assert.DoesNotContain(numbers, static line => line.StartsWith("fr|symbols@arab.minusSign|", StringComparison.Ordinal));
        Assert.Contains("fr|symbols@arab.plusSign|\\u200F+", numbers);

        // Broiler.VM's tables carry the latn symbols alone (decision D21), and the latn currency patterns.
        Assert.DoesNotContain(Lines(BroilerVm.Value["NumberLocales"]), static line => line.Contains('@', StringComparison.Ordinal));
    }

    /// <summary>
    /// Every plural form of a currency's name (the owner's decision of 2026-11-08, "Keep + fix library first", row N4): in
    /// Broiler.JS's tables each currency line carries thirteen fields, the last four CLDR 48.2.0's <c>zero</c>, <c>two</c>,
    /// <c>few</c> and <c>many</c> names from the locale's <c>currencies.json</c>, empty where it gives none; Broiler.VM's lines
    /// keep their nine fields, which rule N28's digest also holds.
    /// </summary>
    [Fact]
    public void Every_plural_form_of_a_currency_s_name_is_CLDR_s_and_Broiler_VM_s_lines_keep_nine_fields()
    {
        var archive = IntlDataHome.CldrFiles(IntlDataHome.Current, IntlDataHome.ReadCldrPin(IntlDataHome.Current));
        var lines = Lines(BroilerJs.Value["Currencies"]);
        var byKey = lines.Select(static line => line.Split('|')).ToDictionary(static f => f[0] + "|" + f[1], StringComparer.Ordinal);
        Assert.All(byKey.Values, static fields => Assert.Equal(13, fields.Length));

        var list = IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerJsList);
        var checkedForms = 0;
        foreach (var locale in list.MainDataLocales)
        {
            using var json = JsonDocument.Parse(archive["cldr-48.2.0/json/cldr-numbers-full/main/" + locale + "/currencies.json"]);
            foreach (var currency in json.RootElement.GetProperty("main").GetProperty(locale).GetProperty("numbers").GetProperty("currencies").EnumerateObject())
            {
                var fields = byKey[locale + "|" + currency.Name];
                string Cldr(string name) => currency.Value.TryGetProperty(name, out var value) ? CldrTableGenerator.Escape(value.GetString()!) : string.Empty;
                Assert.Equal(
                    [Cldr("displayName-count-zero"), Cldr("displayName-count-two"), Cldr("displayName-count-few"), Cldr("displayName-count-many")],
                    fields[9..]);
                checkedForms += fields[9..].Count(static f => f.Length != 0);
            }
        }

        Assert.True(checkedForms > 1000, checkedForms + " forms beyond one and other");
        Assert.Contains("cs|USD|US$|$|americk\\u00FD dolar|americk\\u00FDch dolar\\u016F|americk\\u00FD dolar|LS|SS|||americk\\u00E9 dolary|americk\\u00E9ho dolaru", lines);
        Assert.Contains("lt|USD|USD|$|JAV doleris|JAV doleri\\u0173|JAV doleris|LL|SS|||JAV doleriai|JAV dolerio", lines);
        Assert.Contains("sl|USD|$|$|ameri\\u0161ki dolar|ameri\\u0161kih dolarjev|ameri\\u0161ki dolar|SS|SS||ameri\\u0161ka dolarja|ameri\\u0161ki dolarji|", lines);

        Assert.All(Lines(BroilerVm.Value["Currencies"]), static line => Assert.Equal(9, line.Split('|').Length));
        Assert.DoesNotContain("zero, two, few and many", BroilerVm.Value["Currencies"].Summary, StringComparison.Ordinal);
    }

    /// <summary>
    /// The calendar preference table (the owner's decision of 2026-11-09, "Keep + fix library first", and the ruling of that day,
    /// "Add file, same tarball"): Broiler.JS's tables carry every region of CLDR 48.2.0's <c>calendarPreferenceData.json</c>, in
    /// CLDR's order, each name as the BCP 47 <c>ca</c> type <c>bcp47/calendar.json</c> gives it; Broiler.VM's carry no such table,
    /// so its options read no file the pin adds for it.
    /// </summary>
    [Fact]
    public void The_calendar_preferences_are_CLDR_s_as_BCP_47_types_and_Broiler_VM_s_tables_carry_none()
    {
        var archive = IntlDataHome.CldrFiles(IntlDataHome.Current, IntlDataHome.ReadCldrPin(IntlDataHome.Current));
        using var json = JsonDocument.Parse(archive["cldr-48.2.0/json/cldr-core/supplemental/calendarPreferenceData.json"]);
        var cldr = json.RootElement.GetProperty("supplemental").GetProperty("calendarPreferenceData").EnumerateObject()
            .ToDictionary(static region => region.Name, static region => region.Value.EnumerateArray().Select(static name => name.GetString()!).ToList(), StringComparer.Ordinal);
        var lines = Lines(BroilerJs.Value["CalendarPreferences"]);

        Assert.Equal(52, cldr.Count);
        Assert.Equal(cldr.Keys.Order(StringComparer.Ordinal), lines.Select(static line => line.Split('|')[0]));
        foreach (var line in lines)
        {
            var fields = line.Split('|');
            Assert.Equal(2, fields.Length);
            Assert.Equal(cldr[fields[0]].Select(static name => name == "gregorian" ? "gregory" : name), fields[1].Split(' '));
        }

        Assert.Contains("IR|persian gregory islamic islamic-civil islamic-tbla", lines);
        Assert.Contains("TH|buddhist gregory", lines);
        Assert.Contains("001|gregory", lines);
        Assert.DoesNotContain(lines, static line => line.Contains("gregorian", StringComparison.Ordinal));

        Assert.DoesNotContain(BroilerVm.Value.Tables, static table => table.Name == "CalendarPreferences");
        Assert.Equal(IntlCalendarPreferences.None, new IntlGeneratorOptions(IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerJsList)).CalendarPreferences);
        Assert.Equal(IntlCalendarPreferences.Regions, IntlDataHome.BroilerJsOptions(IntlDataHome.Current).CalendarPreferences);
        Assert.Equal(IntlCalendarPreferences.None, IntlDataHome.BroilerVmOptions(IntlDataHome.Current).CalendarPreferences);
        Assert.DoesNotContain(IntlCldrPin.Parse(IntlDataHome.BroilerVmPinLines(IntlDataHome.Current)).Entries,
            static entry => entry.Name.EndsWith("/calendarPreferenceData.json", StringComparison.Ordinal));
    }

    /// <summary>
    /// Each numbering system's own currency patterns (row N3c): root's for <c>arab</c>, its accounting pattern the standard
    /// one; a locale's own; the parent's (<c>no</c>'s for <c>nb</c>); and for every system a locale's <c>numbers.json</c>
    /// carries, the two patterns that file resolves.
    /// </summary>
    [Fact]
    public void A_numbering_system_s_own_currency_patterns_are_CLDR_s()
    {
        var numbers = Lines(BroilerJs.Value["NumberLocales"]);
        Assert.Contains("und|currency@arab.standard|#,##0.00\\u00A0\\u00A4", numbers);
        Assert.Contains("und|currency@arab.accounting|#,##0.00\\u00A0\\u00A4", numbers);
        Assert.Contains("fa|currency@arabext.standard|\\u200E\\u00A4#,##0.00", numbers);
        Assert.Contains("zh|currency@arab.accounting|\\u00A4#,##0.00", numbers);
        Assert.Contains("nb|currency@thai.accounting|\\u00A4\\u00A0#,##0.00", numbers);
        Assert.DoesNotContain(numbers, static line => line.StartsWith("en|currency@", StringComparison.Ordinal));

        var table = numbers.Select(static line => line.Split('|', 3)).ToDictionary(static f => f[0] + "|" + f[1], static f => f[2], StringComparer.Ordinal);
        var archive = IntlDataHome.CldrFiles(IntlDataHome.Current, IntlDataHome.ReadCldrPin(IntlDataHome.Current));
        var compared = 0;

        foreach (var locale in IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerJsList).MainDataLocales)
        {
            using var json = JsonDocument.Parse(archive["cldr-48.2.0/json/cldr-numbers-full/main/" + locale + "/numbers.json"]);
            var data = json.RootElement.GetProperty("main").GetProperty(locale).GetProperty("numbers");

            foreach (var formats in data.EnumerateObject().Where(static property => property.Name.StartsWith("currencyFormats-numberSystem-", StringComparison.Ordinal)))
            {
                var system = formats.Name["currencyFormats-numberSystem-".Length..];

                foreach (var kind in system == "latn" ? [] : new[] { "standard", "accounting" })
                {
                    var key = "|currency@" + system + "." + kind;
                    var read = table.GetValueOrDefault(locale + key) ?? table.GetValueOrDefault("und" + key) ?? table[locale + "|currency." + kind];
                    Assert.Equal(CldrTableGenerator.Escape(formats.Value.GetProperty(kind).GetString()!), read);
                    compared++;
                }
            }
        }

        Assert.True(compared >= 6, "no locale's numbers.json carries another system's currency patterns");
    }

    /// <summary>
    /// Decision D21 for every main-data locale of Broiler.JS's list: each symbol of each numbering system other than
    /// <c>latn</c> that CLDR states for the locale, its parent chain or root - read as a formatter reads the table:
    /// the locale's own <c>symbols@</c> line, else <c>und</c>'s, else the locale's <c>latn</c> symbol - is CLDR
    /// 48.2.0's, as its <c>common/main</c> XML resolves it: the first value up the chain to root that is not the
    /// inheritance marker, an <c>alt</c> form or below draft <c>contributed</c>, else, where root aliases the system,
    /// the locale's <c>latn</c> symbol. The systems <c>numbers.json</c> carries are held to the XML the same way.
    /// </summary>
    [Fact]
    public void Every_locale_s_numbering_system_symbols_are_CLDR_s()
    {
        Assert.Empty(SymbolViolations(BroilerJs.Value));
    }

    /// <summary>The control: one locale's own symbol removed is reported, with CLDR's value and the one the table now gives.</summary>
    [Fact]
    public void A_locale_s_own_symbol_missing_is_reported()
    {
        var without = Without(BroilerJs.Value, "NumberLocales", static line => line.StartsWith("ko|symbols@arab.minusSign|", StringComparison.Ordinal));
        Assert.Contains("ko symbols@arab.minusSign: CLDR \\u200F-, the table \\u061C-", SymbolViolations(without));
    }

    /// <summary>Every symbol of Broiler.JS's list whose value the number table, read as a formatter reads it, does not give as CLDR's XML resolves it.</summary>
    private static List<string> SymbolViolations(IntlTables tables)
    {
        var archive = IntlDataHome.CldrFiles(IntlDataHome.Current, IntlDataHome.ReadCldrPin(IntlDataHome.Current));
        var list = IntlDataHome.ReadList(IntlDataHome.Current, IntlDataHome.BroilerJsList);
        var parents = Parents();
        var table = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        foreach (var line in Lines(tables["NumberLocales"]))
        {
            var fields = line.Split('|', 3);
            if (!table.TryGetValue(fields[0], out var keys))
                table[fields[0]] = keys = new Dictionary<string, string>(StringComparer.Ordinal);
            keys[fields[1]] = fields[2];
        }

        var stated = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>(StringComparer.Ordinal);
        Dictionary<string, Dictionary<string, string>> Stated(string tag)
        {
            if (stated.TryGetValue(tag, out var known))
                return known;

            var systems = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
            using var reader = XmlReader.Create(new MemoryStream(archive["cldr-48.2.0/common/main/" + tag.Replace('-', '_') + ".xml"]), new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore });
            var document = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
            foreach (var symbols in document.Root!.Elements("numbers").Elements("symbols"))
            {
                var system = (string?)symbols.Attribute("numberSystem");
                if (system is null or "latn" || symbols.Elements("alias").Any())
                    continue;
                var values = systems.TryGetValue(system, out var some) ? some : systems[system] = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var symbol in symbols.Elements())
                {
                    if (symbol.Attribute("alt") is null && symbol.Value != "↑↑↑" && (string?)symbol.Attribute("draft") is not ("unconfirmed" or "provisional"))
                        values[symbol.Name.LocalName] = symbol.Value;
                }
            }

            return stated[tag] = systems;
        }

        var violations = new List<string>();
        foreach (var locale in list.MainDataLocales)
        {
            var chain = new List<string>();
            for (var tag = locale; tag != "und"; tag = parents.TryGetValue(tag, out var parent) ? parent : tag.Contains('-', StringComparison.Ordinal) ? tag[..tag.LastIndexOf('-')] : "und")
                chain.Add(tag);
            chain.Add("root");

            using var json = JsonDocument.Parse(archive["cldr-48.2.0/json/cldr-numbers-full/main/" + locale + "/numbers.json"]);
            var numbers = json.RootElement.GetProperty("main").GetProperty(locale).GetProperty("numbers");
            var latn = numbers.GetProperty("symbols-numberSystem-latn").EnumerateObject()
                .Where(static symbol => !symbol.Name.Contains("-alt-", StringComparison.Ordinal))
                .ToDictionary(static symbol => symbol.Name, static symbol => symbol.Value.GetString()!, StringComparer.Ordinal);
            var systems = chain.SelectMany(tag => Stated(tag).Keys)
                .Concat(numbers.EnumerateObject().Select(static property => property.Name).Where(static name => name.StartsWith("symbols-numberSystem-", StringComparison.Ordinal)).Select(static name => name["symbols-numberSystem-".Length..]))
                .Where(static system => system != "latn")
                .ToHashSet(StringComparer.Ordinal);

            foreach (var system in systems.Order(StringComparer.Ordinal))
            {
                var names = chain.SelectMany(tag => Stated(tag).TryGetValue(system, out var values) ? values.Keys.ToList() : new List<string>()).Concat(latn.Keys).ToHashSet(StringComparer.Ordinal);
                foreach (var name in names.Order(StringComparer.Ordinal))
                {
                    var cldr = chain.Select(tag => Stated(tag).TryGetValue(system, out var values) && values.TryGetValue(name, out var value) ? value : null).FirstOrDefault(static value => value is not null)
                        ?? latn.GetValueOrDefault(name);
                    var key = "symbols@" + system + "." + name;
                    var written = table[locale].GetValueOrDefault(key) ?? table["und"].GetValueOrDefault(key) ?? table[locale].GetValueOrDefault("symbols." + name);
                    var expected = cldr is null ? null : CldrTableGenerator.Escape(cldr);
                    if (!string.Equals(expected, written, StringComparison.Ordinal))
                        violations.Add(locale + " " + key + ": CLDR " + (expected ?? "none") + ", the table " + (written ?? "none"));
                }
            }
        }

        return violations;
    }

    /// <summary>Every way <paramref name="tables"/> fail the completeness reading for <paramref name="list"/>.</summary>
    private static List<string> Violations(IntlTables tables, IntlLocaleList list, bool rootResolvesToDefault)
    {
        var violations = new List<string>();
        var main = list.MainDataLocales.ToHashSet(StringComparer.Ordinal);
        var lines = MainTables.ToDictionary(static name => name, name => Lines(tables[name]), StringComparer.Ordinal);
        var parents = Parents();

        // EACH MAIN-DATA LOCALE has lines in every main table, and the keys the formatters read.
        foreach (var locale in main)
        {
            foreach (var table in MainTables)
            {
                if (!lines[table].Any(line => line.StartsWith(locale + "|", StringComparison.Ordinal)))
                    violations.Add(locale + " has no " + table + " line");
            }

            foreach (var key in NumberKeys)
            {
                if (!lines["NumberLocales"].Any(line => line.StartsWith(locale + "|" + key + "|", StringComparison.Ordinal)))
                    violations.Add(locale + " has no NumberLocales key " + key);
            }

            foreach (var key in DateKeys)
            {
                if (!lines["DateLocales"].Any(line => line.StartsWith(locale + "|" + key + "|", StringComparison.Ordinal)))
                    violations.Add(locale + " has no DateLocales key " + key);
            }
        }

        // EVERY OTHER LOCALE reads its data through its CLDR parent: parentLocales.json's, or the tag truncated. One
        // that reaches root only by truncation - a default-content locale whose language has no main data in the list
        // - reads und's data, which is no locale's of its own, so it is reported; parentLocales.json naming root as the
        // locale's own parent is what makes und its data.
        foreach (var locale in list.Locales.Where(tag => !main.Contains(tag)))
        {
            if (locale == "und" && rootResolvesToDefault)
                continue;

            var parent = locale;
            while (!main.Contains(parent) && parent != "und")
                parent = parents.TryGetValue(parent, out var stated) ? stated : parent.Contains('-', StringComparison.Ordinal) ? parent[..parent.LastIndexOf('-')] : "und";

            var rootIsItsParent = parents.TryGetValue(locale, out var own) && own == "und";
            if (!main.Contains(parent) || (parent == "und" && locale != "und" && !rootIsItsParent))
            {
                violations.Add(locale + " reads its data through no main-data locale of its list");
                continue;
            }

            foreach (var table in MainTables)
            {
                if (!lines[table].Any(line => line.StartsWith(parent + "|", StringComparison.Ordinal)))
                    violations.Add(locale + " has no " + table + " line through " + parent);
            }
        }

        // THE SUPPLEMENTAL TABLES cover every language CLDR states rules for, or the list's languages.
        var archive = IntlDataHome.CldrFiles(IntlDataHome.Current, IntlDataHome.ReadCldrPin(IntlDataHome.Current));
        foreach (var (table, file, name) in SupplementalTables)
        {
            using var document = JsonDocument.Parse(archive["cldr-48.2.0/json/cldr-core/supplemental/" + file]);
            var stated = document.RootElement.GetProperty("supplemental").GetProperty(name).EnumerateObject().Select(static language => language.Name).ToHashSet(StringComparer.Ordinal);
            var written = Lines(tables[table]).Select(static line => line[..line.IndexOf('|', StringComparison.Ordinal)]).ToHashSet(StringComparer.Ordinal);
            var wanted = list.EverySupplementalLanguage ? stated : list.SupplementalLanguages.ToHashSet(StringComparer.Ordinal);

            foreach (var language in wanted.Except(written).Order(StringComparer.Ordinal))
                violations.Add(table + " lacks " + language + (stated.Contains(language) ? ", whose rules CLDR states" : ", whose rules CLDR does not state"));
            foreach (var language in written.Except(wanted).Order(StringComparer.Ordinal))
                violations.Add(table + " holds " + language + ", which the list does not name");

            // Every language of the list whose cardinal rules CLDR states has them written.
            if (table == "Plurals")
            {
                foreach (var language in list.Locales.Select(static tag => tag.Split('-')[0]).Distinct().Where(stated.Contains).Where(language => wanted.Contains(language) || list.EverySupplementalLanguage))
                {
                    if (!written.Contains(language))
                        violations.Add(language + " has no Plurals line");
                }
            }
        }

        return violations;
    }

    /// <summary>CLDR 48.2.0's parent locales, from <c>parentLocales.json</c>.</summary>
    private static Dictionary<string, string> Parents()
    {
        var archive = IntlDataHome.CldrFiles(IntlDataHome.Current, IntlDataHome.ReadCldrPin(IntlDataHome.Current));
        using var document = JsonDocument.Parse(archive["cldr-48.2.0/json/cldr-core/supplemental/parentLocales.json"]);
        return document.RootElement.GetProperty("supplemental").GetProperty("parentLocales").GetProperty("parentLocale")
            .EnumerateObject().ToDictionary(static entry => entry.Name, static entry => entry.Value.GetString()!, StringComparer.Ordinal);
    }

    private static List<string> Lines(IntlGeneratedTable table) => [.. Encoding.ASCII.GetString(table.Data.Span).Split('\n')];

    private static IntlTables Without(IntlTables tables, string name, Func<string, bool> removed)
    {
        var table = tables[name];
        var kept = Encoding.ASCII.GetBytes(string.Join('\n', Lines(table).Where(line => !removed(line))));
        return new IntlTables(tables.CldrVersion, tables.UcaVersion, tables.Tables.Select(each => each.Name == name ? each with { Data = kept } : each).ToList(), tables.AbsentFiles);
    }
}
