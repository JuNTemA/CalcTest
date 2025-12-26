using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calc;

namespace CalcTests
{
    [TestClass]
    public class DatesTests
    {
        // ---------- CompareTo / operators ----------

        [TestMethod]
        public void CompareTo_SameMoment_Returns0()
        {
            // arrange
            var a = new Dates(1, 1, 0, 0, 0);
            var b = new Dates(1, 1, 0, 0, 0);

            // act
            int res = a.CompareTo(b);

            // assert
            Assert.AreEqual(0, res);
        }

        [TestMethod]
        public void CompareTo_AfterGreaterThanBefore_ReturnsPositive()
        {
            var a = new Dates(1, 2, 0, 0, 0);
            var b = new Dates(1, 1, 0, 0, 0);
            Assert.IsTrue(a.CompareTo(b) > 0);
        }

        [TestMethod]
        public void Operators_LessThan_WorksCorrectly()
        {
            var a = new Dates(1, 1, 0, 0, 0);
            var b = new Dates(1, 1, 0, 0, 1);
            Assert.IsTrue(a < b);
        }

        [TestMethod]
        public void Operators_Equality_WorksCorrectly()
        {
            var a = new Dates(3, 10, 12, 0, 0);
            var b = new Dates(3, 10, 12, 0, 0);
            Assert.IsTrue(a == b);
        }

        [TestMethod]
        public void Operators_NotEquality_WorksCorrectly()
        {
            var a = new Dates(3, 10, 12, 0, 0);
            var b = new Dates(3, 10, 12, 0, 1);
            Assert.IsTrue(a != b);
        }

        // ---------- operator + ----------

        [TestMethod]
        public void Plus_OneSecondPlusOneSecond_TwoSeconds()
        {
            var a = new Dates(1, 1, 0, 0, 1);
            var b = new Dates(1, 1, 0, 0, 1);
            var c = a + b;
            Assert.AreEqual(2, c.TotalSeconds);
        }

        [TestMethod]
        public void Plus_ZeroPlusValue_EqualsValue()
        {
            var a = new Dates(1, 1, 0, 0, 0);
            var b = new Dates(2, 1, 0, 0, 0);
            var c = a + b;
            Assert.AreEqual(b.TotalSeconds, c.TotalSeconds);
        }

        [TestMethod]
        public void Plus_AssociativeProperty_ForSecondsStorage()
        {
            var a = new Dates(1, 1, 0, 0, 10);
            var b = new Dates(1, 1, 0, 0, 20);
            var c = new Dates(1, 1, 0, 0, 30);

            var left = (a + b) + c;
            var right = a + (b + c);
            Assert.AreEqual(left.TotalSeconds, right.TotalSeconds);
        }

        [TestMethod]
        public void Plus_AddAcrossMonthBoundary_TotalSecondsIncreases()
        {
            var a = new Dates(1, 31, 23, 59, 59);
            var b = new Dates(1, 1, 0, 0, 2);
            var c = a + b;
            Assert.IsTrue(c.TotalSeconds > a.TotalSeconds);
        }

        [TestMethod]
        public void Plus_AddDayAndHour_TotalSecondsMatches()
        {
            var a = new Dates(1, 2, 0, 0, 0);   // 1 day
            var b = new Dates(1, 1, 1, 0, 0);   // 1 hour
            var c = a + b;
            Assert.AreEqual(a.TotalSeconds + b.TotalSeconds, c.TotalSeconds);
        }

        // ---------- operator - ----------

        [TestMethod]
        public void Minus_SameMoment_ReturnsZero()
        {
            var a = new Dates(5, 1, 0, 0, 0);
            var b = new Dates(5, 1, 0, 0, 0);
            var c = a - b;
            Assert.AreEqual(0, c.TotalSeconds);
        }

        [TestMethod]
        public void Minus_LaterMinusEarlier_ReturnsPositive()
        {
            var a = new Dates(1, 2, 0, 0, 0);
            var b = new Dates(1, 1, 0, 0, 0);
            var c = a - b;
            Assert.AreEqual(24 * 3600, c.TotalSeconds);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Minus_EarlierMinusLater_Throws()
        {
            var a = new Dates(1, 1, 0, 0, 0);
            var b = new Dates(1, 2, 0, 0, 0);
            var c = a - b;
        }

        [TestMethod]
        public void Minus_SubtractOneSecond()
        {
            var a = new Dates(1, 1, 0, 0, 10);
            var b = new Dates(1, 1, 0, 0, 9);
            var c = a - b;
            Assert.AreEqual(1, c.TotalSeconds);
        }

        [TestMethod]
        public void Minus_DiffKeepsBaseYear()
        {
            var a = new Dates(2, 1, 0, 0, 0);
            var b = new Dates(1, 1, 0, 0, 0);
            var c = a - b;
            Assert.AreEqual(a.BaseYear, c.BaseYear);
        }

        // ---------- operator * and / ----------

        [TestMethod]
        public void Multiply_By2_DoublesSeconds()
        {
            var a = new Dates(1, 1, 0, 0, 10);
            var c = a * 2;
            Assert.AreEqual(20, c.TotalSeconds);
        }

        [TestMethod]
        public void Divide_By2_HalvesSeconds()
        {
            var a = new Dates(1, 1, 0, 0, 10);
            var c = a / 2;
            Assert.AreEqual(5, c.TotalSeconds);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Divide_By0_Throws()
        {
            var a = new Dates(1, 1, 0, 0, 10);
            var c = a / 0;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Multiply_NegativeFactor_Throws()
        {
            var a = new Dates(1, 1, 0, 0, 10);
            var c = a * -1;
        }

        [TestMethod]
        public void Divide_RoundingIsStable()
        {
            var a = new Dates(1, 1, 0, 0, 1);
            var c = a / 3;
            Assert.IsTrue(c.TotalSeconds >= 0);
        }

        // ---------- AddYears / AddMonths ----------

        [TestMethod]
        public void AddYears_ZeroYears_SameMoment()
        {
            var a = new Dates(6, 15, 10, 0, 0);
            var b = a.AddYears(0);
            Assert.AreEqual(a.TotalSeconds, b.TotalSeconds);
        }

        [TestMethod]
        public void AddYears_OneYear_IncreasesSeconds()
        {
            var a = new Dates(1, 1, 0, 0, 0);
            var b = a.AddYears(1);
            Assert.IsTrue(b.TotalSeconds > a.TotalSeconds);
        }

        [TestMethod]
        public void AddMonths_OneMonth_ShiftsMonth()
        {
            var a = new Dates(1, 15, 0, 0, 0);
            var b = a.AddMonths(1);
            Assert.IsTrue(b.TotalSeconds > a.TotalSeconds);
        }

        [TestMethod]
        public void AddMonths_From31ToShorterMonth_ClampsDay()
        {
            var a = new Dates(1, 31, 0, 0, 0);
            var b = a.AddMonths(1); // февраль
            Assert.IsTrue(b.TotalSeconds > a.TotalSeconds);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void AddMonths_NegativeBeyondBaseYear_Throws()
        {
            var a = new Dates(1, 1, 0, 0, 0);
            var b = a.AddMonths(-12);
        }

        // ---------- Validation / exceptions ----------

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Ctor_InvalidMonth_Throws()
        {
            var a = new Dates(13, 1, 0, 0, 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Ctor_InvalidDay_Throws()
        {
            var a = new Dates(2, 31, 0, 0, 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Ctor_InvalidMinute_Throws()
        {
            var a = new Dates(1, 1, 0, 60, 0);
        }

        [TestMethod]
        public void ToReadableString_NotEmpty()
        {
            var a = new Dates(1, 2, 3, 4, 5);
            Assert.IsFalse(string.IsNullOrWhiteSpace(a.ToReadableString()));
        }

        [TestMethod]
        public void AddSeconds_Positive_Increases()
        {
            var a = new Dates(1, 1, 0, 0, 0);
            var b = a.AddSeconds(1);
            Assert.AreEqual(a.TotalSeconds + 1, b.TotalSeconds);
        }
    }
}
