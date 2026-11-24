using FarmGame2D.Core;
using NUnit.Framework;

namespace FarmGame2D.Tests
{
    public sealed class LocalDemoGrantTests
    {
        [Test]
        public void EligibleUrl_RequiresLoopbackAndExactGrantToken()
        {
            Assert.That(LocalDemoGrant.IsEligibleLocalDemoUrl(
                "http://127.0.0.1:8765/?demoGrant=golden-carp-10"), Is.True);
            Assert.That(LocalDemoGrant.IsEligibleLocalDemoUrl(
                "http://localhost:8765/?ui=demo&demoGrant=golden-carp-10"), Is.True);
            Assert.That(LocalDemoGrant.IsEligibleLocalDemoUrl(
                "https://example.com/?demoGrant=golden-carp-10"), Is.False);
            Assert.That(LocalDemoGrant.IsEligibleLocalDemoUrl(
                "http://127.0.0.1:8765/?demoGrant=golden-carp-100"), Is.False);
        }

        [Test]
        public void ApplyGoldenCarpGrant_AddsRequestedQuantity()
        {
            var data = GameSaveData.CreateNew(0, 12345);

            LocalDemoGrant.ApplyGoldenCarpGrant(data, 10);

            Assert.That(data.inventory.Count(GameItem.GoldenCarp), Is.EqualTo(10));
        }
    }
}
