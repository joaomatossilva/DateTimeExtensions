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
    // Holidays of Northern Ireland. The culture en-IE is the Republic of Ireland, see IrelandHolidayStrategy.
    public class EN_IEHolidayStrategy : EN_GBHolidayStrategy, IObservancesStrategy
    {
        public EN_IEHolidayStrategy()
        {
            this.InnerObservances.AddHoliday(GlobalHolidays.BoxingDay);
            this.InnerObservances.AddHoliday(BattleOfTheBoyneDay);
        }

        private static NamedDay battleOfTheBoyneDay;

        public static NamedDay BattleOfTheBoyneDay
        {
            get
            {
                if (battleOfTheBoyneDay == null)
                {
                    battleOfTheBoyneDay = new NamedDay("Battle of the Boyne", new FixedDayResolver(7, 12));
                }
                return battleOfTheBoyneDay;
            }
        }
    }
}
