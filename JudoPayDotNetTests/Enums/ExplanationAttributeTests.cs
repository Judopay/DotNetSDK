using JudoPayDotNet.Enums;
using JudoPayDotNet.Models;
using NUnit.Framework;

namespace JudoPayDotNetTests.Enums
{
    [TestFixture]
    public class ExplanationAttributeTests
    {
        [Test]
        public void GetExplanation()
        {
            const PaymentErrorCodesPublic type = PaymentErrorCodesPublic.PaymentDeclined;

            var explanation = EnumUtils.GetEnumExplanation(type);

            Assert.That(explanation, Is.EqualTo("The payment has been declined by the card's issuing bank."));
        }
    }
}