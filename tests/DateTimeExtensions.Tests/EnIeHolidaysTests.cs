using DateTimeExtensions.WorkingDays;
using NUnit.Framework;
using System;
using System.Linq;

namespace DateTimeExtensions.Tests
{
    [TestFixture]
    public class EnIeHolidaysTests
    {
        private readonly WorkingDayCultureInfo ireland = new WorkingDayCultureInfo("en-IE");

        [Test]
        public void holidays_of_2026_match_the_statutory_public_holidays()
        {
            // Organisation of Working Time Act 1997, Second Schedule, and S.I. No. 50/2022
            var expected = new[]
            {
                new DateTime(2026, 1, 1),
                new DateTime(2026, 2, 2),
                new DateTime(2026, 3, 17),
                new DateTime(2026, 4, 6),
                new DateTime(2026, 5, 4),
                new DateTime(2026, 6, 1),
                new DateTime(2026, 8, 3),
                new DateTime(2026, 10, 26),
                new DateTime(2026, 12, 25),
                new DateTime(2026, 12, 26)
            };

            var actual = Enumerable.Range(0, 365)
                .Select(i => new DateTime(2026, 1, 1).AddDays(i))
                .Where(d => d.IsHoliday(ireland))
                .ToArray();

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void battle_of_the_boyne_is_not_a_holiday()
        {
            Assert.IsFalse(new DateTime(2027, 7, 12).IsHoliday(ireland));
            Assert.IsTrue(new DateTime(2027, 7, 12).IsWorkingDay(ireland));
        }

        [Test]
        public void st_brigids_day_is_1_february_when_that_is_a_friday()
        {
            Assert.IsTrue(new DateTime(2030, 2, 1).IsHoliday(ireland));
            Assert.IsFalse(new DateTime(2030, 2, 4).IsHoliday(ireland));
        }

        [Test]
        public void st_brigids_day_starts_in_2023()
        {
            Assert.IsFalse(new DateTime(2022, 2, 7).IsHoliday(ireland));
            Assert.IsTrue(new DateTime(2023, 2, 6).IsHoliday(ireland));
        }
    }
}
