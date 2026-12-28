"""Tests of the date reference's local time, and of SplitMix64, which the generators draw from.

They stood in test_date_population.py until 2026-12-27, when the generator of the reference arms' population retired
with the arms (milestone SJL-16). What they test is still used: dateref.py's LocalTime, UTC and TimeZoneString are the
reference of the shared corpus, and its generators draw from the same SplitMix64.
"""

from __future__ import annotations

from pathlib import Path
import sys
import unittest
from zoneinfo import ZoneInfo

CONFORMANCE_DIR = Path(__file__).resolve().parents[1]
if str(CONFORMANCE_DIR) not in sys.path:
    sys.path.insert(0, str(CONFORMANCE_DIR))

import dateref as D  # noqa: E402
from generate_number_vectors import splitmix64  # noqa: E402

DAY = 86_400_000
HOUR = 3_600_000
MINUTE = 60_000


def wall(year: int, month: int, day: int, hour: int = 0, minute: int = 0) -> int:
    return D.epoch_days(year, month, day) * DAY + hour * HOUR + minute * MINUTE


class SplitMix64Tests(unittest.TestCase):
    def test_the_published_reference_outputs(self) -> None:
        stream = splitmix64(1234567)
        self.assertEqual([next(stream) for _ in range(5)],
                         [6457827717110365317, 3203168211198807973, 9817491932198370423,
                          4593380528125082431, 16408922859458223821])


class ReferenceLocalTimeTests(unittest.TestCase):
    NEW_YORK = ZoneInfo("America/New_York")
    LORD_HOWE = ZoneInfo("Australia/Lord_Howe")

    def test_local_time_reads_the_offset_at_the_instant(self) -> None:
        self.assertEqual(-5 * HOUR, D.local_time(wall(2021, 1, 1), self.NEW_YORK) - wall(2021, 1, 1))
        self.assertEqual(-4 * HOUR, D.local_time(wall(2021, 3, 14, 7), self.NEW_YORK) - wall(2021, 3, 14, 7))
        self.assertEqual(-5 * HOUR, D.local_time(wall(2021, 3, 14, 7) - 1, self.NEW_YORK) - (wall(2021, 3, 14, 7) - 1))

    def test_utc_reads_a_skipped_time_at_the_offset_before_and_a_repeated_one_at_its_earlier_instant(self) -> None:
        # Correspondence row L3: 02:30 on 2021-03-14 is skipped, 01:30 on 2021-11-07 repeated.
        self.assertEqual(wall(2021, 3, 14, 7, 30), D.utc(wall(2021, 3, 14, 2, 30), self.NEW_YORK))
        self.assertEqual(wall(2021, 11, 7, 5, 30), D.utc(wall(2021, 11, 7, 1, 30), self.NEW_YORK))
        self.assertEqual(wall(2021, 3, 14, 7, 30), D.utc(wall(2021, 3, 14, 3, 30), self.NEW_YORK))

    def test_a_thirty_minute_transition(self) -> None:
        # Lord Howe moves from +10:30 to +11:00 at 02:00 local on 2021-10-03: 02:15 is skipped.
        self.assertEqual(wall(2021, 10, 2, 15, 45), D.utc(wall(2021, 10, 3, 2, 15), self.LORD_HOWE))

    def test_past_year_9999_the_rules_repeat_every_400_years(self) -> None:
        self.assertEqual(-4 * HOUR, D.local_time(wall(10000, 7, 1), self.NEW_YORK) - wall(10000, 7, 1))
        self.assertEqual(-5 * HOUR, D.local_time(wall(100000, 1, 1), self.NEW_YORK) - wall(100000, 1, 1))

    def test_before_year_1_the_earliest_offset(self) -> None:
        self.assertEqual(-17_762_000, D.local_time(wall(-1, 1, 1), self.NEW_YORK) - wall(-1, 1, 1))
        self.assertEqual(wall(-1, 1, 1) + 17_762_000, D.utc(wall(-1, 1, 1), self.NEW_YORK))

    def test_utc_over_recorded_offsets_agrees_with_zoneinfo(self) -> None:
        def offset_at(instant: int) -> int:
            return D.zone_offset_ms(self.NEW_YORK, instant)

        for local in (wall(2021, 3, 14, 2, 30), wall(2021, 11, 7, 1, 30), wall(2021, 6, 1, 12), wall(1883, 11, 18, 12, 2)):
            self.assertEqual(D.utc(local, self.NEW_YORK), D.utc_over(local, offset_at), local)

    def test_time_zone_string(self) -> None:
        self.assertEqual("+0000", D.time_zone_string(0, None))
        self.assertEqual("-0456 (LMT)", D.time_zone_string(-17_762_000, "LMT"))
        self.assertEqual("+2359 (x)", D.time_zone_string(86_340_000, "x"))

    def test_the_strict_reading_of_a_day_past_its_month(self) -> None:
        self.assertIsNotNone(D.parse_format("2021-02-30"))
        self.assertIsNone(D.parse_format("2021-02-30", strict_days=True))
        self.assertIsNotNone(D.parse_format("2020-02-29T00:00Z", strict_days=True))


if __name__ == "__main__":
    unittest.main()
