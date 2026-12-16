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

namespace DateTimeExtensions.Tests
{
    [TestFixture]
    public class EsMxHolidaysTests
    {
        [Test]
        public void IsHoliday_ChangeOfFederalGovernmentUntil2018_IsOnFirstOfDecember()
        {
            var workingDayCultureInfo = new WorkingDayCultureInfo("es-MX");

            Assert.IsTrue(new DateTime(2012, 12, 1).IsHoliday(workingDayCultureInfo));
            Assert.IsTrue(new DateTime(2018, 12, 1).IsHoliday(workingDayCultureInfo));
        }

        [Test]
        public void IsHoliday_ChangeOfFederalGovernmentFrom2024_IsOnFirstOfOctober()
        {
            // Ley Federal del Trabajo, art. 74 VII, as reformed in the DOF of 30 September 2024
            var workingDayCultureInfo = new WorkingDayCultureInfo("es-MX");

            Assert.IsTrue(new DateTime(2024, 10, 1).IsHoliday(workingDayCultureInfo));
            Assert.IsTrue(new DateTime(2030, 10, 1).IsHoliday(workingDayCultureInfo));
            Assert.IsFalse(new DateTime(2025, 10, 1).IsHoliday(workingDayCultureInfo));

            // 1 December 2024 was a Sunday: no longer a holiday, nor observed on Monday 2 December
            Assert.IsFalse(new DateTime(2024, 12, 2).IsHoliday(workingDayCultureInfo));
            Assert.IsFalse(new DateTime(2030, 12, 2).IsHoliday(workingDayCultureInfo));
        }
    }
}
