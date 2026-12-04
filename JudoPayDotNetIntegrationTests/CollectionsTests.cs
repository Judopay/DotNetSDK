using JudoPayDotNet.Models;
using JudoPayDotNet.Models.Validations;
using NUnit.Framework;
using System.Collections;
using System.Linq;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class CollectionsTests : IntegrationTestsBase
    {
        [Test, TestCaseSource(typeof(CollectionsTestSource), nameof(CollectionsTestSource.ValidateFailureTestCases))]
        public void ValidateWithoutSuccess(CollectionModel collectionModel, JudoModelErrorCode expectedModelErrorCode)
        {
            var collectionReceiptResult = JudoPayApiBase.Collections.Create(collectionModel).Result;

            Assert.That(collectionReceiptResult, Is.Not.Null);
            Assert.That(collectionReceiptResult.HasError, Is.True);
            Assert.That(collectionReceiptResult.Response, Is.Null);
            Assert.That(collectionReceiptResult.Error, Is.Not.Null);
            Assert.That(collectionReceiptResult.Error.Code, Is.EqualTo((int)JudoApiError.General_Model_Error));

            var fieldErrors = collectionReceiptResult.Error.ModelErrors;
            Assert.That(fieldErrors, Is.Not.Null);
            Assert.That(fieldErrors.Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(fieldErrors.Any(x => x.Code == (int)expectedModelErrorCode), Is.True);
        }

        internal class CollectionsTestSource
        {
            public static IEnumerable ValidateFailureTestCases
            {
                get
                {
                    yield return new TestCaseData(new CollectionModel
                    {
                        Amount = 1.20m
                    }, JudoModelErrorCode.ReceiptId_Not_Supplied).SetName("ValidateCollectionMissingReceiptId"); // No ReceiptId_Not_Supplied as ReceiptId will be set to 0 as it is not null
                    yield return new TestCaseData(new CollectionModel
                    {
                        ReceiptId = "-1",
                        Amount = 1.20m
                    }, JudoModelErrorCode.ReceiptId_Is_Invalid).SetName("ValidateCollectionInvalidReceiptId"); ;
                    yield return new TestCaseData(new CollectionModel
                    {
                        ReceiptId = "685187481842388992",
                        Amount = 0m
                    }, JudoModelErrorCode.Amount_Greater_Than_0).SetName("ValidateCollectionZeroAmount");
                    yield return new TestCaseData(new CollectionModel
                    {
                        ReceiptId = "685187481842388992",
                        Amount = -1m
                    }, JudoModelErrorCode.Amount_Greater_Than_0).SetName("ValidateCollectionNegativeAmount");
                }
            }
        }
    }
}
