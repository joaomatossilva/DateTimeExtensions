using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DateTimeExtensions.Common;

namespace DateTimeExtensions.WorkingDays.CultureStrategies
{
    [Locale("en-IE")]
    public class IrelandHolidayStrategy : HolidayStrategyBase
    {
        public IrelandHolidayStrategy()
        {
            this.InnerObservances.AddHoliday(GlobalHolidays.NewYear);
            this.InnerObservances.AddHoliday(StBrigidsDay);
            this.InnerObservances.AddHoliday(StBrigidsDayOnFriday);
            this.InnerObservances.AddHoliday(GlobalHolidays.StPatricsDay);
            this.InnerObservances.AddHoliday(ChristianHolidays.EasterMonday);
            this.InnerObservances.AddHoliday(new NamedDay("May Day", new NthDayOfWeekAfterDayResolver(1, DayOfWeek.Monday, GlobalHolidays.MayDay.Resolver)));
            this.InnerObservances.AddHoliday(JuneHoliday);
            this.InnerObservances.AddHoliday(AugustHoliday);
            this.InnerObservances.AddHoliday(OctoberHoliday);
            this.InnerObservances.AddHoliday(ChristianHolidays.Christmas);
            this.InnerObservances.AddHoliday(ChristianHolidays.StStephansDay);
        }

        // 1st Monday in February from 2023, or 1 February when that is a Friday - St Brigid's Day
        // (S.I. No. 50/2022, regulations 4 and 5)
        private static NamedDay stBrigidsDay;

        public static NamedDay StBrigidsDay
        {
            get
            {
                return stBrigidsDay ??
                       (stBrigidsDay =
                           new NamedDay("St. Brigid's Day", new YearDependantDayResolver(
                               year => year >= 2023 && new DateTime(year, 2, 1).DayOfWeek != DayOfWeek.Friday,
                               new NthDayOfWeekInMonthDayResolver(1, DayOfWeek.Monday, 2, CountDirection.FromFirst))));
            }
        }

        private static NamedDay stBrigidsDayOnFriday;

        public static NamedDay StBrigidsDayOnFriday
        {
            get
            {
                return stBrigidsDayOnFriday ??
                       (stBrigidsDayOnFriday =
                           new NamedDay("St. Brigid's Day", new YearDependantDayResolver(
                               year => year >= 2023 && new DateTime(year, 2, 1).DayOfWeek == DayOfWeek.Friday,
                               new FixedDayResolver(2, 1))));
            }
        }

        // 1st Monday in June - June NamedDay
        private static NamedDay juneHoliday;

        public static NamedDay JuneHoliday
        {
            get
            {
                return juneHoliday ??
                        (juneHoliday =
                            new NamedDay("June NamedDay", new NthDayOfWeekInMonthDayResolver(1, DayOfWeek.Monday, 6, CountDirection.FromFirst)));
            }
        }

        // 1st Monday in August - August NamedDay
        private static NamedDay augustHoliday;

        public static NamedDay AugustHoliday
        {
            get
            {
                return augustHoliday ??
                       (augustHoliday =
                           new NamedDay("August NamedDay", new NthDayOfWeekInMonthDayResolver(1, DayOfWeek.Monday, 8, CountDirection.FromFirst)));
            }
        }

        // lasy Monday in October - October NamedDay
        private static NamedDay octoberHoliday;

        public static NamedDay OctoberHoliday
        {
            get
            {
                return octoberHoliday ??
                       (octoberHoliday =
                           new NamedDay("October NamedDay", new NthDayOfWeekInMonthDayResolver(1, DayOfWeek.Monday, 10, CountDirection.FromLast)));
            }
        }
    }
}
