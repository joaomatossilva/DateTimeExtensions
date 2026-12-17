using System;
using DateTimeExtensions.WorkingDays;
using NUnit.Framework;

namespace DateTimeExtensions.Tests
{
    [TestFixture]
    public class AllSaintsDayTests
    {
        // All Saints' Day in Finland and Sweden is the Saturday between 31 October and 6 November
        [Test]
        [TestCase("fi-FI", 2015)]
        [TestCase("fi-FI", 2020)]
        [TestCase("fi-FI", 2026)]
        [TestCase("sv-SE", 2015)]
        [TestCase("sv-SE", 2020)]
        [TestCase("sv-SE", 2026)]
        public void All_saints_day_is_october_31_when_that_is_a_saturday(string culture, int year)
        {
            var dateTimeCulture = new WorkingDayCultureInfo(culture);

            Assert.IsTrue(dateTimeCulture.IsHoliday(new DateTime(year, 10, 31)));
            Assert.IsFalse(dateTimeCulture.IsHoliday(new DateTime(year, 11, 7)));
        }

        [Test]
        [TestCase("fi-FI", 2024, 11, 2)]
        [TestCase("fi-FI", 2025, 11, 1)]
        [TestCase("fi-FI", 2027, 11, 6)]
        [TestCase("sv-SE", 2024, 11, 2)]
        [TestCase("sv-SE", 2025, 11, 1)]
        [TestCase("sv-SE", 2027, 11, 6)]
        public void All_saints_day_is_the_saturday_between_october_31_and_november_6(string culture, int year, int month, int day)
        {
            var dateTimeCulture = new WorkingDayCultureInfo(culture);

            Assert.IsTrue(dateTimeCulture.IsHoliday(new DateTime(year, month, day)));
        }
    }
}
