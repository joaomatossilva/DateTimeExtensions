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
    // Statutory holidays: Ley Orgánica del Trabajo, los Trabajadores y las Trabajadoras (2012), art. 184
    // (1 January, Carnival Monday and Tuesday, Maundy Thursday, Good Friday, 1 May, 24, 25 and 31 December)
    // and Ley de Fiestas Nacionales (1971), art. 1 (19 April, 24 June, 5 July, 24 July, 12 October).
    [Locale("es-VE")]
    public class ES_VEHolidayStrategy : HolidayStrategyBase, IObservancesStrategy
    {
        public ES_VEHolidayStrategy()
        {
            this.InnerObservances.AddHoliday(GlobalHolidays.NewYear);
            this.InnerObservances.AddHoliday(KingsDay);
            this.InnerObservances.AddHoliday(ConstitutionDay);
            this.InnerObservances.AddHoliday(CarnivalMonday);
            this.InnerObservances.AddHoliday(ChristianHolidays.Carnival);
            this.InnerObservances.AddHoliday(ChristianHolidays.MaundyThursday);
            this.InnerObservances.AddHoliday(ChristianHolidays.GoodFriday);
            this.InnerObservances.AddHoliday(DeclarationOfIndependence);
            this.InnerObservances.AddHoliday(SimonBolivarBirthDay);
            this.InnerObservances.AddHoliday(GlobalHolidays.InternationalWorkersDay);
            this.InnerObservances.AddHoliday(BattleOfCarabobo);
            this.InnerObservances.AddHoliday(IndependenceDay);
            this.InnerObservances.AddHoliday(DayOfIndigenousResistance);
            this.InnerObservances.AddHoliday(JoseGregorioHernandezDay);
            this.InnerObservances.AddHoliday(ChristianHolidays.ChristmasEve);
            this.InnerObservances.AddHoliday(ChristianHolidays.Christmas);
            this.InnerObservances.AddHoliday(GlobalHolidays.NewYearsEve);
        }


        // 6 January - Kings Day
        private static NamedDay kingsDay;
        public static NamedDay KingsDay
        {
            get
            {
                if (kingsDay == null)
                {
                    kingsDay = new NamedDay("Kings Day", new FixedDayResolver(6, 1));
                }
                return kingsDay;
            }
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

        //24 July - Simon Bolívar Birthday
        private static NamedDay simonBolivarBithDay;

        public static NamedDay SimonBolivarBirthDay
        {
            get
            {
                if (simonBolivarBithDay == null)
                {
                    simonBolivarBithDay = new NamedDay("Simón Bolívar's Birthday", new FixedDayResolver(7, 24));
                }
                return simonBolivarBithDay;
            }
        }


        //5 July - Independence Day
        private static NamedDay independenceDay;

        public static NamedDay IndependenceDay
        {
            get
            {
                if (independenceDay == null)
                {
                    independenceDay = new NamedDay("Independence Day", new FixedDayResolver(7, 5));
                }
                return independenceDay;
            }
        }

        private static NamedDay joseGregorioHernandezDay;
        public static NamedDay JoseGregorioHernandezDay
        {
            get
            {
                if (joseGregorioHernandezDay == null)
                {
                    joseGregorioHernandezDay = new NamedDay("José Gregorio Hernández's  Day", new FixedDayResolver(10, 26));
                }
                return joseGregorioHernandezDay;
            }
        }

        // Monday before Ash Wednesday - Carnival Monday
        private static NamedDay carnivalMonday;

        public static NamedDay CarnivalMonday
        {
            get
            {
                if (carnivalMonday == null)
                {
                    carnivalMonday = new NamedDay("Carnival Monday", new EasterBasedDayResolver(-48));
                }
                return carnivalMonday;
            }
        }

        // 19 April - Declaration of Independence
        private static NamedDay declarationOfIndependence;

        public static NamedDay DeclarationOfIndependence
        {
            get
            {
                if (declarationOfIndependence == null)
                {
                    declarationOfIndependence = new NamedDay("Declaration of Independence", new FixedDayResolver(4, 19));
                }
                return declarationOfIndependence;
            }
        }

        // 24 June - Battle of Carabobo
        private static NamedDay battleOfCarabobo;

        public static NamedDay BattleOfCarabobo
        {
            get
            {
                if (battleOfCarabobo == null)
                {
                    battleOfCarabobo = new NamedDay("Battle of Carabobo", new FixedDayResolver(6, 24));
                }
                return battleOfCarabobo;
            }
        }

        // 12 October - Day of Indigenous Resistance
        private static NamedDay dayOfIndigenousResistance;

        public static NamedDay DayOfIndigenousResistance
        {
            get
            {
                if (dayOfIndigenousResistance == null)
                {
                    dayOfIndigenousResistance = new NamedDay("Day of Indigenous Resistance", new FixedDayResolver(10, 12));
                }
                return dayOfIndigenousResistance;
            }
        }

    }
}
