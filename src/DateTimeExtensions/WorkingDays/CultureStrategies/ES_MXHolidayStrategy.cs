#region License

// 
// Copyright (c) 2011-2012, João Matos Silva <kappy@acydburne.com.pt>
// 
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//   http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
// 

#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DateTimeExtensions.Common;

namespace DateTimeExtensions.WorkingDays.CultureStrategies
{
    [Locale("es-MX")]
    public class ES_MXHolidayStrategy : HolidayStrategyBase, IObservancesStrategy
    {
        public ES_MXHolidayStrategy()
        {
            this.InnerObservances.AddHoliday(GlobalHolidays.NewYear);
            this.InnerObservances.AddHoliday(ConstitutionDay);
            this.InnerObservances.AddHoliday(BenitoJuarezBirthDay);
            this.InnerObservances.AddHoliday(GlobalHolidays.InternationalWorkersDay);
            this.InnerObservances.AddHoliday(IndependenceDay);
            this.InnerObservances.AddHoliday(RevolutionDay);
            this.InnerObservances.AddHoliday(ChangeOfFederalGovernment);
            this.InnerObservances.AddHoliday(ChangeOfFederalGovernmentFrom2024);
            this.InnerObservances.AddHoliday(ChristianHolidays.Christmas);
        }

        protected override IDictionary<DateTime, Observance> BuildObservancesMap(int year)
        {
            IDictionary<DateTime, Observance> holidayMap = new Dictionary<DateTime, Observance>();
            foreach (var innerHoliday in InnerObservances)
            {
                var date = innerHoliday.CalendarDay.GetInstance(year);
                if (date.HasValue)
                {
                    //if the holiday is a saturday, the holiday is observed on previous friday
                    if (date.Value.DayOfWeek == DayOfWeek.Saturday)
                    {
                        var observedDate = date.Value.AddDays(-1);
                        holidayMap.Add(
                            observedDate,
                            new Observance(new NamedDay(innerHoliday.CalendarDay.Name, new FixedDayResolver(observedDate.Month, observedDate.Day)), true));
                    }
                    holidayMap.Add(date.Value, innerHoliday);
                    //if the holiday is a sunday, the holiday is observed on next monday
                    if (date.Value.DayOfWeek == DayOfWeek.Sunday)
                    {
                        var observedDate = date.Value.AddDays(1);
                        holidayMap.Add(
                            observedDate,
                            new Observance(new NamedDay(innerHoliday.CalendarDay.Name, new FixedDayResolver(observedDate.Month, observedDate.Day)), true));
                    }
                }
            }
            return holidayMap;
        }

        //First Monday of February - Constitution Day
        private static NamedDay constitutionDay;

        public static NamedDay ConstitutionDay
        {
            get
            {
                if (constitutionDay == null)
                {
                    constitutionDay = new NamedDay("Constitution Day", new NthDayOfWeekInMonthDayResolver(1, DayOfWeek.Monday, 2, CountDirection.FromFirst));
                }
                return constitutionDay;
            }
        }

        //Third Monday of March - Benito Juarez Birthday
        private static NamedDay benitoJuarezBirthDay;

        public static NamedDay BenitoJuarezBirthDay
        {
            get
            {
                if (benitoJuarezBirthDay == null)
                {
                    benitoJuarezBirthDay = new NamedDay("Benito Juarez Birthday", new NthDayOfWeekInMonthDayResolver(3, DayOfWeek.Monday, 3, CountDirection.FromFirst));
                }
                return benitoJuarezBirthDay;
            }
        }

        //16 September - Independence Day
        private static NamedDay independenceDay;

        public static NamedDay IndependenceDay
        {
            get
            {
                if (independenceDay == null)
                {
                    independenceDay = new NamedDay("Independence Day", new FixedDayResolver(9, 16));
                }
                return independenceDay;
            }
        }

        //Third Monday of November - Revolution Day
        private static NamedDay revolutionDay;

        public static NamedDay RevolutionDay
        {
            get
            {
                if (revolutionDay == null)
                {
                    revolutionDay = new NamedDay("Revolution Day", new NthDayOfWeekInMonthDayResolver(3, DayOfWeek.Monday, 11, CountDirection.FromFirst));
                }
                return revolutionDay;
            }
        }

        //1 December (Every 6 years from year 2000 and on)- Change of Federal Government
        private static NamedDay changeOfFederalGovernment;

        // Ley Federal del Trabajo, art. 74 VII: the day the federal executive power is handed over,
        // every six years. It was 1 December until 2018 and is 1 October from 2024
        // (reform published in the Diario Oficial de la Federación on 30 September 2024).
        public static NamedDay ChangeOfFederalGovernment
        {
            get
            {
                if (changeOfFederalGovernment == null)
                {
                    changeOfFederalGovernment =
                        new NamedDay(
                            "National Day",
                            new YearDependantDayResolver(
                                year => year >= 2000 && year < 2024 && Math.Abs(year - 2000)%6 == 0,
                                new FixedDayResolver(12, 1)));
                }
                return changeOfFederalGovernment;
            }
        }

        private static NamedDay changeOfFederalGovernmentFrom2024;

        public static NamedDay ChangeOfFederalGovernmentFrom2024
        {
            get
            {
                if (changeOfFederalGovernmentFrom2024 == null)
                {
                    changeOfFederalGovernmentFrom2024 =
                        new NamedDay(
                            "National Day",
                            new YearDependantDayResolver(
                                year => year >= 2024 && (year - 2024)%6 == 0,
                                new FixedDayResolver(10, 1)));
                }
                return changeOfFederalGovernmentFrom2024;
            }
        }
    }
}
