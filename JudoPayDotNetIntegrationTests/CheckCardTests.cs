using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JudoPayDotNet.Models;
using JudoPayDotNet.Models.Validations;
using NUnit.Framework;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class CheckCardTests : IntegrationTestsBase
    {
        [Test]
        public async Task CheckCard()
        {
            var checkCardModel = GetCheckCardModel();

            var response = await JudoPayApiBase.CheckCards.Create(checkCardModel);

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That("Success", Is.EqualTo(response.Response.Result));

            var receipt = response.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.Type, Is.EqualTo("CheckCard"));
        }

        [Test]
        public async Task CheckCardAndATokenPayment()
        {
            var checkCardModel = GetCheckCardModel();

            var response = await JudoPayApiBase.CheckCards.Create(checkCardModel);

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            var receipt = response.Response as PaymentReceiptModel;

            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.Result, Is.EqualTo("Success"));

            // Fetch the card token
            var cardToken = receipt.CardDetails.CardToken;
            var consumerReference = receipt.Consumer.YourConsumerReference;
            var paymentWithToken = GetTokenPaymentModel(cardToken, consumerReference, 27);

            response = await JudoPayApiBase.Payments.Create(paymentWithToken);

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));
        }

        [Test, TestCaseSource(typeof(RegisterCheckCardTestSource), nameof(RegisterCheckCardTestSource.ValidateFailureTestCases))]
        public void ValidateWithoutSuccess(CheckCardModel checkCardModel, JudoModelErrorCode expectedModelErrorCode)
        {
            var checkCardReceiptResult = JudoPayApiBase.CheckCards.Create(checkCardModel).Result;
            Assert.That(checkCardReceiptResult, Is.Not.Null);
            Assert.That(checkCardReceiptResult.HasError, Is.True);
            Assert.That(checkCardReceiptResult.Response, Is.Null);
            Assert.That(checkCardReceiptResult.Error, Is.Not.Null);
            Assert.That(checkCardReceiptResult.Error.Code, Is.EqualTo((int)JudoApiError.General_Model_Error));

            var fieldErrors = checkCardReceiptResult.Error.ModelErrors;
            Assert.That(fieldErrors, Is.Not.Null);
            Assert.That(fieldErrors.Count >= 1, Is.True);
            Assert.That(fieldErrors.Any(x => x.Code == (int)expectedModelErrorCode), Is.True);
        }

        [Test]
        public async Task PrimaryAccountDetailsCheckCard()
        {
            var checkCardModel = GetCheckCardModel();
            // Given a RegisterCardModel with PrimaryAccountDetails
            checkCardModel.PrimaryAccountDetails = new PrimaryAccountDetailsModel
            {
                Name = "Doe",
                AccountNumber = "1234567",
                DateOfBirth = "2000-12-31",
                PostCode = "EC2A 4DP"
            };

            var response = await JudoPayApiBase.CheckCards.Create(checkCardModel);

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));
        }

        [Test]
        public async Task ThreeDSecureMpiCheckCard()
        {
            var checkCardModel = GetCheckCardModel();
            // Given a CheckCardModel with ThreeDSecureMpiModel
            var threeDSecureMpi = new ThreeDSecureMpiModel
            {
                DsTransId = "539c3e09-ee16-404b-9eee-96941e9e012e",
                Cavv = "AAkBAgOViQAAAABkgmJXdAoPFww=",
                Eci = "05",
                ThreeDSecureVersion = "2.1.0"
            };
            checkCardModel.ThreeDSecureMpi = threeDSecureMpi;

            var response = await JudoPayApiBase.CheckCards.Create(checkCardModel);

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            var receipt = response.Response as PaymentReceiptModel;
            Assert.That(receipt?.ThreeDSecure, Is.Not.Null);
            Assert.That(receipt.ThreeDSecure.Eci, Is.EqualTo(threeDSecureMpi.Eci));
        }

        [Test, Explicit("Requires API tokens using network tokens")]
        [TestCase(true)]
        [TestCase(false)]
        public async Task DisableNetworkTokenisationReturned(bool disableNetworkTokenisation)
        {
            var checkCard = GetCheckCardModel();
            // Given a checkcard with the latest Api-Version (6.23+)
            checkCard.DisableNetworkTokenisation = disableNetworkTokenisation;
            var response = await JudoPayApiBase.CheckCards.Create(checkCard);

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

        [Test]
        public async Task CheckCardYourPaymentMetaData()
        {
            var checkCardModel = GetCheckCardModel();

            var yourPaymentMetaData = new Dictionary<string, object>
            {
                { "string", "value1" },
                { "integer", 123 },
                { "boolean", true }
            };
            checkCardModel.YourPaymentMetaData = yourPaymentMetaData;

            var response = await JudoPayApiBase.CheckCards.Create(checkCardModel);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);

            var receipt = response.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.YourPaymentMetaData, Is.EqualTo(yourPaymentMetaData));
        }

        internal class RegisterCheckCardTestSource
        {
            public static IEnumerable ValidateFailureTestCases
            {
                get
                {
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardNumber = "4976000000003436",
                        CV2 = "452",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = null,
                        YourPaymentReference = "UniqueRef"
                    }, JudoModelErrorCode.Consumer_Reference_Not_Supplied_1).SetName("ValidateRegisterCheckCardMissingConsumerReference");
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardNumber = "4976000000003436",
                        CV2 = "452",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "",
                        YourPaymentReference = "UniqueRef"
                    }, JudoModelErrorCode.Consumer_Reference_Not_Supplied_1).SetName("ValidateRegisterCheckCardEmptyConsumerReference");
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardNumber = "4976000000003436",
                        CV2 = "452",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "123456789012345678901234567890123456789012345678901",
                        YourPaymentReference = "UniqueRef"
                    }, JudoModelErrorCode.Consumer_Reference_Length_2).SetName("ValidateRegisterCheckCardConsumerReferenceTooLong");
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardNumber = null,
                        CV2 = "452",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "UniqueRef",
                        YourPaymentReference = "UniqueRef"
                    }, JudoModelErrorCode.Card_Number_Not_Supplied).SetName("ValidateRegisterCheckCardMissingCardNumber");
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardNumber = "",
                        CV2 = "452",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "UniqueRef",
                        YourPaymentReference = "UniqueRef"
                    }, JudoModelErrorCode.Card_Number_Not_Supplied).SetName("ValidateRegisterCheckCardEmptyCardNumber");
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardNumber = "4976000000003436",
                        CV2 = "452",
                        ExpiryDate = null,
                        YourConsumerReference = "UniqueRef",
                        YourPaymentReference = "UniqueRef"
                    }, JudoModelErrorCode.Expiry_Date_Not_Supplied).SetName("ValidateRegisterCheckCardMissingExpiryDate");
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardNumber = "4976000000003436",
                        CV2 = "452",
                        ExpiryDate = "",
                        YourConsumerReference = "UniqueRef",
                        YourPaymentReference = "UniqueRef"
                    }, JudoModelErrorCode.Expiry_Date_Not_Valid).SetName("ValidateRegisterCheckCardEmptyExpiryDate");
                }
            }
        }

    }
}
