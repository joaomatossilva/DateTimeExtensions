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

using DateTimeExtensions.WorkingDays;
using NUnit.Framework;
using System;
using System.Linq;

namespace DateTimeExtensions.Tests
{
    [TestFixture]
    public class EsVeHolidaysTests
    {
        [Test]
        public void GetObservancesOfYear_VenezuelanCulture_DoesNotThrow()
        {
            var workingDayCultureInfo = new WorkingDayCultureInfo("es-VE");

            for (var year = 1950; year <= 2050; year++)
            {
                Assert.DoesNotThrow(() => workingDayCultureInfo.GetObservancesOfYear(year).ToList(), $"year {year}");
            }
        }

        [Test]
        public void IsHoliday_VenezuelanCulture_StatutoryHolidaysOf2024()
        {
            // Ley Orgánica del Trabajo, los Trabajadores y las Trabajadoras, art. 184,
            // and Ley de Fiestas Nacionales, art. 1
            var workingDayCultureInfo = new WorkingDayCultureInfo("es-VE");

            var statutoryHolidays = new[]
            {
                new DateTime(2024, 1, 1),
                new DateTime(2024, 2, 12),
                new DateTime(2024, 2, 13),
                new DateTime(2024, 3, 28),
                new DateTime(2024, 3, 29),
                new DateTime(2024, 4, 19),
                new DateTime(2024, 5, 1),
                new DateTime(2024, 6, 24),
                new DateTime(2024, 7, 5),
                new DateTime(2024, 7, 24),
                new DateTime(2024, 10, 12),
                new DateTime(2024, 12, 24),
                new DateTime(2024, 12, 25),
                new DateTime(2024, 12, 31),
            };
            foreach (var day in statutoryHolidays)
            {
                Assert.IsTrue(day.IsHoliday(workingDayCultureInfo), day.ToString("yyyy-MM-dd"));
            }
        }

        [Test]
        public void IsHoliday_VenezuelanCulture_JoseGregorioHernandezDayIsOn26October()
        {
            var workingDayCultureInfo = new WorkingDayCultureInfo("es-VE");

            Assert.IsTrue(new DateTime(2024, 10, 26).IsHoliday(workingDayCultureInfo));
        }

        [Test]
        public void IsWorkingDay_VenezuelanCulture_AnsweredWithoutThrowing()
        {
            var workingDayCultureInfo = new WorkingDayCultureInfo("es-VE");

            Assert.IsFalse(new DateTime(2024, 6, 24).IsWorkingDay(workingDayCultureInfo));
            Assert.IsTrue(new DateTime(2024, 2, 6).IsWorkingDay(workingDayCultureInfo));
            Assert.IsTrue(new DateTime(2024, 10, 25).IsWorkingDay(workingDayCultureInfo));
        }
    }
}
