using System.Linq;
using GoF2Remake.Data;
using GoF2Remake.UI;
using NUnit.Framework;

namespace GoF2Remake.Tests
{
    public class BeamRangeDisplayTests : SandboxTest
    {
        [TestCase(207, "1500 m")]
        [TestCase(208, "6000 m")]
        [TestCase(222, "2000 m")]
        [TestCase(223, "1000 m")]
        public void RangeLabelUsesOriginalDisplayUnitsWithoutChangingTargetingData(int item, string expected)
        {
            int targetingRange = Db.Item(item).Attr(53);
            Assert.IsTrue(ItemInfo.ItemStats(Db.Item(item)).Any(row => row.value == expected));
            Assert.AreEqual(targetingRange, Db.Item(item).Attr(53));
        }

        [TestCase(68)]
        [TestCase(69)]
        [TestCase(70)]
        [TestCase(194)]
        public void StandardTractorsShowOneBeamWithoutATractorRangeLimit(int item)
        {
            var rows = ItemInfo.ItemStats(Db.Item(item));
            Assert.Contains((Localization.Extra("statTractorCount", "Beam count"), "1"), rows);
            Assert.Contains((Localization.Get(151), Localization.Extra("statTractorUnlimited", "Unlimited")), rows);
            Assert.Contains((Localization.Extra("statTractorPullSpeed", "Pull speed"), "500 m/s"), rows);
        }

        [TestCase(8, 0, -1, "8", "1500 m")]
        [TestCase(8, 0, 0, "8", "Unlimited")]
        [TestCase(1, 0, 50000, "1", "2500 m")]
        [TestCase(20, 0, 50000, "8", "2500 m")]
        [TestCase(1, 1, 50000, "1", "2500 m")]
        public void AutomaticTractorsShowEffectiveBeamCountAndPickupRange(int count, int noLock, int range,
            string expectedCount, string expectedRange)
        {
            var item = new ItemData
            {
                categoryId = 13,
                attrKeys = range >= 0 ? new[] { 122, 137, 123 } : new[] { 122, 137 },
                attrValues = range >= 0 ? new[] { count, noLock, range } : new[] { count, noLock },
            };
            var rows = ItemInfo.ItemStats(item);
            Assert.Contains((Localization.Extra("statTractorCount", "Beam count"), expectedCount), rows);
            Assert.Contains((Localization.Get(151), expectedRange == "Unlimited" ? Localization.Extra("statTractorUnlimited", "Unlimited") : expectedRange), rows);
        }

        [TestCase(750, "750 m/s")]
        [TestCase(0, "1 m/s")]
        public void TractorPullSpeedShowsEffectiveValue(int speed, string expectedSpeed)
        {
            int speedAttr = Modding.ItemStats.IdOf("tractorPullSpeed");
            Assert.AreEqual(Flight.CombatRadar.TractorPullSpeedAttr, speedAttr);
            var item = new ItemData
            {
                categoryId = 13,
                attrKeys = new[] { speedAttr },
                attrValues = new[] { speed },
            };
            Assert.Contains((Localization.Extra("statTractorPullSpeed", "Pull speed"), expectedSpeed), ItemInfo.ItemStats(item));
        }

        // Plasma collectors (attr 51) go through the same x 0.1 in the original (ListItemWindow::set). (Not the PE Proton:
        // its 27500 is the Android table's, the Default Economy's is 40000.)
        [TestCase(199, "5000 m")]
        [TestCase(200, "6000 m")]
        public void CollectorRangeUsesTheSameScale(int item, string expected)
        {
            Assert.IsTrue(ItemInfo.ItemStats(Db.Item(item)).Any(row => row.value == expected));
        }
    }
}
