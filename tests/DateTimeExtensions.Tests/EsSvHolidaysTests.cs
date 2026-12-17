using System;
using DateTimeExtensions.WorkingDays;
using DateTimeExtensions.WorkingDays.CultureStrategies;
using NUnit.Framework;

namespace DateTimeExtensions.Tests
{
    [TestFixture]
    public class EsSvHolidaysTests
    {
        [Test]
        public void Can_get_strategy()
        {
            var dateTimeCulture = new WorkingDayCultureInfo("es-SV");
            var strategy = dateTimeCulture.LocateHolidayStrategy(dateTimeCulture.Name, null);
            Assert.AreEqual(typeof(ES_SVHolidayStrategy), strategy.GetType());
        }

        [Test]
        [TestCase(2024)]
        [TestCase(2025)]
        [TestCase(2026)]
        public void Independence_day_is_a_holiday(int year)
        {
            var dateTimeCulture = new WorkingDayCultureInfo("es-SV");

            Assert.IsTrue(dateTimeCulture.IsHoliday(new DateTime(year, 9, 15)));
        }

        [Test]
        public void Independence_day_is_in_the_holidays_of_the_year()
        {
            var dateTimeCulture = new WorkingDayCultureInfo("es-SV");

            var holidays = new DateTime(2026, 1, 1).AllYearHolidays(dateTimeCulture);

            Assert.IsTrue(holidays.ContainsKey(new DateTime(2026, 9, 15)));
            Assert.AreEqual("Independence Day", holidays[new DateTime(2026, 9, 15)].CalendarDay.Name);
        }
    }
}
