using System;
using System.Collections;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using JudoPayDotNet.Models;
using JudoPayDotNet.Models.Validations;
using NUnit.Framework;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class SaveCardTest : IntegrationTestsBase
    {
        [Test]
        public void SaveCard()
        {
            // Given a standard SaveCard model
            var saveCardModel = GetSaveCardModel();

            // When SaveCards.Create is called
            var response = JudoPayApiBase.SaveCards.Create(saveCardModel).Result;

            // Then a successful PaymentReceiptModel is returned with a card token
            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            var saveCardReceipt = response.Response as PaymentReceiptModel;
            Assert.That(saveCardReceipt, Is.Not.Null);
            Assert.That(saveCardReceipt.CardDetails.CardToken, Is.Not.Null);
        }

        [Test]
        public void SaveCardTwiceWithSameDetailsReturnsSameToken()
        {
            // Given a standard SaveCard model with a specific consumer reference
            var consumerReference = Guid.NewGuid().ToString();
            var saveCardModel = GetSaveCardModel(consumerReference);

            // When SaveCards.Create is called
            var response = JudoPayApiBase.SaveCards.Create(saveCardModel).Result;

            // Then a successful PaymentReceiptModel is returned with a card token
            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            var saveCardReceipt = response.Response as PaymentReceiptModel;
            Assert.That(saveCardReceipt, Is.Not.Null);
            Assert.That(saveCardReceipt.CardDetails.CardToken, Is.Not.Null);

            var firstCardToken = saveCardReceipt.CardDetails.CardToken;

            // And if a second call is made to SaveCards.Create with the same card details and consumer reference
            var secondResponse = JudoPayApiBase.SaveCards.Create(saveCardModel).Result;
            Assert.That(secondResponse, Is.Not.Null);
            var secondSaveCardReceipt = secondResponse.Response as PaymentReceiptModel;
            Assert.That(secondSaveCardReceipt, Is.Not.Null);
            Assert.That(firstCardToken, Is.EqualTo(secondSaveCardReceipt.CardDetails.CardToken));
        }

        [Test]
        public void SaveCardRequiresCv2()
        {
            // Given a SaveCard model with an address with no postCode set
            var saveCardModel = GetSaveCardModel(postCode: null);

            // When SaveCards.Create is called
            var response = JudoPayApiBase.SaveCards.Create(saveCardModel).Result;

            // Then an error is returned
            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.True);

            var fieldErrors = response.Error.ModelErrors;
            Assert.That(fieldErrors, Is.Not.Null);
            Assert.That(fieldErrors.Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(fieldErrors.Any(x => x.Code == (int)JudoModelErrorCode.Postcode_Not_Supplied), Is.True);
        }

        [Test]
        public void SaveCardAndATokenPayment()
        {
            // Given a standard SaveCard model with a specific consumer reference
            var consumerReference = Guid.NewGuid().ToString();
            var saveCardModel = GetSaveCardModel(consumerReference);

            // When SaveCards.Create is called
            var response = JudoPayApiBase.SaveCards.Create(saveCardModel).Result;

            // Then a successful receipt is returned with a card token
            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            var receipt = response.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.Result, Is.EqualTo("Success"));

            // Fetch the card token
            var cardToken = receipt.CardDetails.CardToken;

            // And when a payment is used with the same cardToken and consumerReference
            var firstPaymentWithToken = GetTokenPaymentModel(cardToken, consumerReference, 26);
            // Then the payment is successful
            var firstPaymentResponse = JudoPayApiBase.Payments.Create(firstPaymentWithToken).Result;
            Assert.That(firstPaymentResponse, Is.Not.Null);
            Assert.That(firstPaymentResponse.HasError, Is.False);
            Assert.That(firstPaymentResponse.Response.Result, Is.EqualTo("Success"));

            // And when a second payment is used with the same cardToken and consumerReference
            var secondPaymentWithToken = GetTokenPaymentModel(cardToken, consumerReference, 27);
            // Then that payment is also successful
            var secondPaymentResponse = JudoPayApiBase.Payments.Create(secondPaymentWithToken).Result;
            Assert.That(secondPaymentResponse, Is.Not.Null);
            Assert.That(secondPaymentResponse.HasError, Is.False);
            Assert.That(secondPaymentResponse.Response.Result, Is.EqualTo("Success"));
        }

        [Test, TestCaseSource(typeof(SaveCardTestSource), nameof(SaveCardTestSource.ValidateFailureTestCases))]
        public void ValidateWithoutSuccess(SaveCardModel saveCardModel, JudoModelErrorCode expectedModelErrorCode)
        {
            var saveCardReceiptResult = JudoPayApiBase.SaveCards.Create(saveCardModel).Result;
            Assert.That(saveCardReceiptResult, Is.Not.Null);
            Assert.That(saveCardReceiptResult.HasError, Is.True);
            Assert.That(saveCardReceiptResult.Response, Is.Null);
            Assert.That(saveCardReceiptResult.Error, Is.Not.Null);
            Assert.That(saveCardReceiptResult.Error.Code, Is.EqualTo((int)JudoApiError.General_Model_Error));

            var fieldErrors = saveCardReceiptResult.Error.ModelErrors;
            Assert.That(fieldErrors, Is.Not.Null);
            Assert.That(fieldErrors.Count, Is.GreaterThanOrEqualTo(1));
            Assert.That(fieldErrors.Any(x => x.Code == (int)expectedModelErrorCode), Is.True);
        }

        [Test]
        public async Task TestDocs()
        {
            var client = JudoPayApiThreeDSecure2;

            //Create an instance of the SaveCardModel
            var consumerRef = Guid.NewGuid().ToString();
            var saveCardRequest = new SaveCardModel
            {
                JudoId = Configuration.Judoid,
                YourConsumerReference = consumerRef,
                CardNumber = "4976000000003436",
                ExpiryDate = DefaultCardExpiry
            };

            //Send the request to Judopay
            var response = await client.SaveCards.Create(saveCardRequest);

            if (response.HasError)
            {
                if (response.Error.Code == (int)HttpStatusCode.Forbidden)
                {
                    // Failed to authenticate - check your credentials
                }
                else if (response.Error.ModelErrors != null)
                {
                    // Validation failed on the request, check each list entry for details
                }
                else
                {
                    // Refer to https://docs.judopay.com/Content/Developer%20Tools/Codes.htm#Errors
                    var errorCode = response.Error.Code;
                }
            }
            else if (response.Response is PaymentReceiptModel receipt)
            {
                var receiptId = receipt.ReceiptId;
                Assert.That(receiptId, Is.Not.Null);
                var status = receipt.Result;
                if (receipt.Result == "Success")
                {
                    var cardToken = receipt.CardDetails.CardToken;
                    Assert.That(cardToken, Is.Not.Null);
                }
            }
        }

        [Test, Explicit("Requires API tokens using network tokens")]
        [TestCase(true)]
        [TestCase(false)]
        public async Task DisableNetworkTokenisationReturned(bool disableNetworkTokenisation)
        {
            var saveCardModel = GetSaveCardModel();

            // Given a savecard with the latest Api-Version (6.23+)
            saveCardModel.DisableNetworkTokenisation = disableNetworkTokenisation;
            var response = await JudoPayApiBase.SaveCards.Create(saveCardModel);

            Assert.That(response, Is.Not.Null);
            var receipt = response.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);

            // And the DisableNetworkTokenisation attribute is populated as expected
            Assert.That(receipt.DisableNetworkTokenisation, Is.EqualTo(disableNetworkTokenisation));

            // Also check historic receipts
            System.Threading.Thread.Sleep(1000);
            var historicReceiptResponse = JudoPayApiBase.Transactions.Get(response.Response.ReceiptId).Result;

            Assert.That(historicReceiptResponse, Is.Not.Null);
            Assert.That(historicReceiptResponse.HasError, Is.False);

            var historicReceipt = historicReceiptResponse.Response as PaymentReceiptModel;
            Assert.That(historicReceipt, Is.Not.Null);
            Assert.That(historicReceipt.DisableNetworkTokenisation, Is.EqualTo(disableNetworkTokenisation));
        }

        internal class SaveCardTestSource
        {
            public static IEnumerable ValidateFailureTestCases
            {
                get
                {
                    yield return new TestCaseData(new SaveCardModel
                    {
                        CardNumber = "4976000000003436",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = null
                    }, JudoModelErrorCode.Consumer_Reference_Not_Supplied_1).SetName("ValidateSaveCardMissingConsumerReference");
                    yield return new TestCaseData(new SaveCardModel
                    {
                        CardNumber = "4976000000003436",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = ""
                    }, JudoModelErrorCode.Consumer_Reference_Length_2).SetName("ValidateSaveCardEmptyConsumerReference");
                    yield return new TestCaseData(new SaveCardModel
                    {
                        CardNumber = "4976000000003436",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "123456789012345678901234567890123456789012345678901"
                    }, JudoModelErrorCode.Consumer_Reference_Length_2).SetName("ValidateSaveCardConsumerReferenceTooLong");
                    yield return new TestCaseData(new SaveCardModel
                    {
                        CardNumber = null,
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "UniqueRef"
                    }, JudoModelErrorCode.Card_Number_Not_Supplied).SetName("ValidateSaveCardMissingCardNumber");
                    yield return new TestCaseData(new SaveCardModel
                    {
                        CardNumber = "",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "UniqueRef"
                    }, JudoModelErrorCode.Card_Number_Not_Supplied).SetName("ValidateSaveCardEmptyCardNumber");
                    yield return new TestCaseData(new SaveCardModel
                    {
                        CardNumber = "4976000000003436",
                        ExpiryDate = null,
                        YourConsumerReference = "UniqueRef"
                    }, JudoModelErrorCode.Expiry_Date_Not_Supplied).SetName("ValidateSaveCardMissingExpiryDate");
                    yield return new TestCaseData(new SaveCardModel
                    {
                        CardNumber = "4976000000003436",
                        ExpiryDate = "",
                        YourConsumerReference = "UniqueRef"
                    }, JudoModelErrorCode.Expiry_Date_Not_Valid).SetName("ValidateSaveCardEmptyExpiryDate"); ;
                }
            }
        }

    }
}
