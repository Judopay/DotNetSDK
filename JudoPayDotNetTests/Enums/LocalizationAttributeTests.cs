using JudoPayDotNet.Enums;
using JudoPayDotNet.Models;
using NUnit.Framework;

namespace JudoPayDotNetTests.Enums
{
    [TestFixture]
    public class LocalizationAttributeTests
    {
        [Test]
        public void GetDescription()
        {
            const CardType type = CardType.MASTERCARD_DEBIT;

            var description = EnumUtils.GetEnumDescription(type);

            Assert.That(description, Is.EqualTo("MCI DEBIT"));
        }

        [Test]
        public void GetValueFromDescription()
        {
            const string description = "MCI DEBIT";

            var type = EnumUtils.GetValueFromDescription<CardType>(description);

            Assert.That(type, Is.EqualTo(CardType.MASTERCARD_DEBIT));
        }
    }
}