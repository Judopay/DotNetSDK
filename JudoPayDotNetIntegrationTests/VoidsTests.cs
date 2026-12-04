using System.Collections;
using System.Linq;
using JudoPayDotNet.Models;
using JudoPayDotNet.Models.Validations;
using NUnit.Framework;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class VoidsTests : IntegrationTestsBase
    {
        [Test, TestCaseSource(typeof(VoidsTestSource), nameof(VoidsTestSource.ValidateFailureTestCases))]
        public void ValidateWithoutSuccess(VoidModel voidModel, JudoModelErrorCode expectedModelErrorCode)
        {
            var voidReceiptResult = JudoPayApiBase.Voids.Create(voidModel).Result;

            Assert.That(voidReceiptResult, Is.Not.Null);
            Assert.That(voidReceiptResult.HasError, Is.True);
            Assert.That(voidReceiptResult.Response, Is.Null);
            Assert.That(voidReceiptResult.Error, Is.Not.Null);
            Assert.That((int)JudoApiError.General_Model_Error, Is.EqualTo(voidReceiptResult.Error.Code));

            var fieldErrors = voidReceiptResult.Error.ModelErrors;
            Assert.That(fieldErrors, Is.Not.Null);
            Assert.That(fieldErrors.Count >= 1, Is.True);
            Assert.That(fieldErrors.Any(x => x.Code == (int)expectedModelErrorCode), Is.True);
        }

        internal class VoidsTestSource
        {
            public static IEnumerable ValidateFailureTestCases
            {
                get
                {
                    yield return new TestCaseData(new VoidModel
                    {
                        Amount = 1.20m
                    }, JudoModelErrorCode.ReceiptId_Not_Supplied).SetName("ValidateVoidMissingReceiptId"); // No ReceiptId_Not_Supplied as ReceiptId will be set to 0 as it is not null
                    yield return new TestCaseData(new VoidModel
                    {
                        ReceiptId = "-1",
                        Amount = 1.20m
                    }, JudoModelErrorCode.ReceiptId_Is_Invalid).SetName("ValidateVoidInvalidReceiptId");
                    yield return new TestCaseData(new VoidModel
                    {
                        ReceiptId = "685187481842388992",
                        Amount = 0m
                    }, JudoModelErrorCode.Amount_Greater_Than_0).SetName("ValidateVoidZeroAmount");
                    yield return new TestCaseData(new VoidModel
                    {
                        ReceiptId = "685187481842388992",
                        Amount = -1m
                    }, JudoModelErrorCode.Amount_Greater_Than_0).SetName("ValidateNegativeAmount");
                }
            }
        }
    }
}
