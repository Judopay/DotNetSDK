using System.Collections;
using System.Linq;
using JudoPayDotNet.Models;
using JudoPayDotNet.Models.Validations;
using NUnit.Framework;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class RefundsTests : IntegrationTestsBase
    {
        [Test]
        public void ASimplePaymentAndRefund()
        {
            var paymentWithCard = GetCardPaymentModel();
            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            var refund = new RefundModel
            {
                Amount = paymentWithCard.Amount,
                ReceiptId = response.Response.ReceiptId,
               
            };

            response = JudoPayApiBase.Refunds.Create(refund).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            var receipt = response.Response as PaymentReceiptModel;

            Assert.That(receipt, Is.Not.Null);

            Assert.That(receipt.Result, Is.EqualTo("Success"));
            Assert.That(receipt.Type, Is.EqualTo("Refund"));
            Assert.That(receipt.Amount, Is.EqualTo(paymentWithCard.Amount));
        }

        [Test]
        public void PaymentAndRefundWithoutAmount()
        {
            var paymentWithCard = GetCardPaymentModel();
            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            var refund = new RefundModel
            {
                ReceiptId = response.Response.ReceiptId,
            };

            response = JudoPayApiBase.Refunds.Create(refund).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            var receipt = response.Response as PaymentReceiptModel;

            Assert.That(receipt, Is.Not.Null);

            Assert.That(receipt.Result, Is.EqualTo("Success"));
            Assert.That(receipt.Type, Is.EqualTo("Refund"));
            Assert.That(receipt.Amount, Is.EqualTo(paymentWithCard.Amount));
        }

        [Test]
        public void APreAuthTwoCollectionsAndTwoRefunds()
        {
            var paymentWithCard = GetCardPaymentModel("432438862");

            var preAuthResponse = JudoPayApiBase.PreAuths.Create(paymentWithCard).Result;

            Assert.That(preAuthResponse, Is.Not.Null);
            Assert.That(preAuthResponse.HasError, Is.False);
            Assert.That(preAuthResponse.Response.Result, Is.EqualTo("Success"));

            var collection = new CollectionModel
            {
                Amount = 24,
                ReceiptId = preAuthResponse.Response.ReceiptId,
                
            };

            var collection1Response = JudoPayApiBase.Collections.Create(collection).Result;

            Assert.That(collection1Response, Is.Not.Null);
            Assert.That(collection1Response.HasError, Is.False);

            var receipt = collection1Response.Response as PaymentReceiptModel;

            Assert.That(receipt, Is.Not.Null);

            Assert.That(receipt.Result, Is.EqualTo("Success"));
            Assert.That(receipt.Type, Is.EqualTo("Collection"));

            collection = new CollectionModel
            {
                Amount = 1,
                ReceiptId = preAuthResponse.Response.ReceiptId,
                
            };

            var collection2Response = JudoPayApiBase.Collections.Create(collection).Result;

            Assert.That(collection2Response, Is.Not.Null);
            Assert.That(collection2Response.HasError, Is.False);

            receipt = collection2Response.Response as PaymentReceiptModel;

            Assert.That(receipt, Is.Not.Null);

            Assert.That(receipt.Result, Is.EqualTo("Success"));
            Assert.That(receipt.Type, Is.EqualTo("Collection"));

            var refund = new RefundModel
            {
                Amount = 24,
                ReceiptId = collection1Response.Response.ReceiptId,
                
            };

            var response = JudoPayApiBase.Refunds.Create(refund).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            receipt = response.Response as PaymentReceiptModel;

            Assert.That(receipt, Is.Not.Null);

            Assert.That(receipt.Result, Is.EqualTo("Success"));
            Assert.That(receipt.Type, Is.EqualTo("Refund"));

            refund = new RefundModel
            {
                Amount = 1,
                ReceiptId = collection2Response.Response.ReceiptId,
                
            };

            response = JudoPayApiBase.Refunds.Create(refund).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            receipt = response.Response as PaymentReceiptModel;

            Assert.That(receipt, Is.Not.Null);

            Assert.That(receipt.Result, Is.EqualTo("Success"));
            Assert.That(receipt.Type, Is.EqualTo("Refund"));
        }

        [Test, TestCaseSource(typeof(RefundsTestSource), nameof(RefundsTestSource.ValidateFailureTestCases))]
        public void ValidateWithoutSuccess(RefundModel refundModel, JudoModelErrorCode expectedModelErrorCode)
        {
            var collectionReceiptResult = JudoPayApiBase.Refunds.Create(refundModel).Result;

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

        internal class RefundsTestSource
        {
            public static IEnumerable ValidateFailureTestCases
            {
                get
                {
                    yield return new TestCaseData(new RefundModel
                    {
                        Amount = 1.20m
                    }, JudoModelErrorCode.ReceiptId_Not_Supplied).SetName("ValidateRefundMissingReceiptId"); // No ReceiptId_Not_Supplied as ReceiptId will be set to 0 as it is not null
                    yield return new TestCaseData(new RefundModel
                    {
                        ReceiptId = "-1",
                        Amount = 1.20m
                    }, JudoModelErrorCode.ReceiptId_Is_Invalid).SetName("ValidateRefundInvalidReceiptId"); ;
                    yield return new TestCaseData(new RefundModel
                    {
                        ReceiptId = "685187481842388992",
                        Amount = 0m
                    }, JudoModelErrorCode.Amount_Greater_Than_0).SetName("ValidateRefundZeroAmount");
                    yield return new TestCaseData(new RefundModel
                    {
                        ReceiptId = "685187481842388992",
                        Amount = -1m
                    }, JudoModelErrorCode.Amount_Greater_Than_0).SetName("ValidateRefundNegativeAmount");
                }
            }
        }
    }
}
