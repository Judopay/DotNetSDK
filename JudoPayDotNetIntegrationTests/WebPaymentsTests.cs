using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JudoPayDotNet;
using JudoPayDotNet.Enums;
using JudoPayDotNet.Models;
using JudoPayDotNet.Models.Validations;
using NUnit.Framework;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class WebPaymentsTests : IntegrationTestsBase
    {
        [Test]
        public void PaymentCreate()
        {
            var request = GetWebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.Payments.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            Assert.That(result.Response.Reference, Is.Not.Null);
            Assert.That(result.Response.PostUrl, Is.Not.Null);
        }

        [Test]
        public void ThreeDSecurePaymentCreate()
        {
            var request = Get3ds2WebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.Payments.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            Assert.That(result.Response.Reference, Is.Not.Null);
            Assert.That(result.Response.PostUrl, Is.Not.Null);
        }

        [Test]
        public void PreAuthCreate()
        {
            var request = GetWebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.PreAuths.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            Assert.That(result.Response.Reference, Is.Not.Null);
            Assert.That(result.Response.PostUrl, Is.Not.Null);
        }

        [Test]
        public void CheckCardCreate()
        {
            var request = GetWebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.CheckCards.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            Assert.That(result.Response.Reference, Is.Not.Null);
            Assert.That(result.Response.PostUrl, Is.Not.Null);
        }

        [Test]
        public void GetWebPaymentByReference()
        {
            var request = Get3ds2WebPaymentRequestModel();
            var yourMetaData = new Dictionary<string, object>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };
            request.YourPaymentMetaData = yourMetaData;
            request.HideBillingInfo = true;
            request.HideReviewInfo = true;
            request.PrimaryAccountDetails = new PrimaryAccountDetailsModel
            {
                Name = "Smith",
                AccountNumber = "12345678",
                PostCode = "AB1 2CD",
                DateOfBirth = "1980-01-01"
            };

            var createResult = JudoPayApiElevated.WebPayments.Payments.Create(request).Result;

            Assert.That(createResult, Is.Not.Null);
            Assert.That(createResult.HasError, Is.False);

            var createResponse = createResult.Response;
            Assert.That(createResponse, Is.Not.Null);
            Assert.That(createResponse.Reference, Is.Not.Null);
            Assert.That(createResponse.PostUrl, Is.Not.Null);

            var getResult = JudoPayApiElevated.WebPayments.Transactions.Get(createResponse.Reference).Result;

            Assert.That(getResult, Is.Not.Null);
            Assert.That(getResult.HasError, Is.False);
            Assert.That(getResult.Response, Is.Not.Null);

            var getResponse = getResult.Response;

            Assert.That(createResponse.Reference, Is.EqualTo(getResponse.Reference));
            Assert.That(request.JudoId, Is.EqualTo(getResponse.JudoId));
            Assert.That(request.Amount, Is.EqualTo(getResponse.Amount));
            Assert.That(request.Currency, Is.EqualTo(getResponse.Currency));
            Assert.That(request.CardAddress.CardHolderName, Is.EqualTo(getResponse.CardAddress.CardHolderName));
            Assert.That(request.CardAddress.Address1, Is.EqualTo(getResponse.CardAddress.Address1));
            Assert.That(request.CardAddress.Address2, Is.EqualTo(getResponse.CardAddress.Address2));
            Assert.That(request.CardAddress.Address2, Is.EqualTo(getResponse.CardAddress.Address2));
            Assert.That(request.CardAddress.Town, Is.EqualTo(getResponse.CardAddress.Town));
            Assert.That(request.CardAddress.PostCode, Is.EqualTo(getResponse.CardAddress.PostCode));
            Assert.That(request.CardAddress.CountryCode, Is.EqualTo(getResponse.CardAddress.CountryCode));
            Assert.That(request.CardAddress.State, Is.EqualTo(getResponse.CardAddress.State));
            Assert.That(getResponse.ExpiryDate, Is.Not.Null); // ExpiryDate is rounded to nearest millisecond from request
            Assert.That(request.CancelUrl, Is.EqualTo(getResponse.PaymentCancelUrl));
            Assert.That(request.SuccessUrl, Is.EqualTo(getResponse.PaymentSuccessUrl));
            Assert.That(request.YourConsumerReference, Is.EqualTo(getResponse.YourConsumerReference));
            Assert.That(request.YourPaymentReference, Is.EqualTo(getResponse.YourPaymentReference));
            Assert.That(request.YourPaymentMetaData, Is.EqualTo(getResponse.YourPaymentMetaData));
            Assert.That(WebPaymentOperation.Payment, Is.EqualTo(getResponse.WebPaymentOperation));
            Assert.That(request.IsPayByLink, Is.EqualTo(getResponse.IsPayByLink));
            Assert.That(request.MobileNumber, Is.EqualTo(getResponse.MobileNumber));
            Assert.That(request.PhoneCountryCode, Is.EqualTo(getResponse.PhoneCountryCode));
            Assert.That(request.EmailAddress, Is.EqualTo(getResponse.EmailAddress));
            Assert.That(getResponse.HideBillingInfo, Is.Null); // Not returned in response, but used by WebPayments
            Assert.That(getResponse.HideReviewInfo, Is.Null); // Not returned in response, but used by WebPayments
            Assert.That(getResponse.ThreeDSecure, Is.Null); // Not currently returned on response
            Assert.That(getResponse.PrimaryAccountDetails, Is.Null);
            Assert.That(getResponse.CompanyName, Is.Not.Null);
            Assert.That(getResponse.AllowedCardTypes, Is.Not.Null);
            Assert.That(getResponse.Response, Is.Not.Null);
            Assert.That(createResponse.Reference, Is.EqualTo(getResponse.Response.Reference));
            Assert.That(WebPaymentStatus.Open, Is.EqualTo(getResponse.Status));
            Assert.That(TransactionType.PAYMENT, Is.EqualTo(getResponse.TransactionType));
            Assert.That(getResponse.Receipt, Is.Null);
            Assert.That(0, Is.EqualTo(getResponse.NoOfAuthAttempts));
        }

        [Test]
        public async Task CreatePaymentSessionThenPayWithReference()
        {
            var request = GetWebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.Payments.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            Assert.That(result.Response.Reference, Is.Not.Null);
            Assert.That(result.Response.PostUrl, Is.Not.Null);

            // Send payment request with WebPaymentReference set
            var paymentWithCard = GetCardPaymentModel();
            paymentWithCard.WebPaymentReference = result.Response.Reference;

            // Set other fields to be identical for the authentication to be successful 
            paymentWithCard.Amount = request.Amount;
            paymentWithCard.YourConsumerReference = request.YourConsumerReference;
            paymentWithCard.YourPaymentReference = request.YourPaymentReference;

            var response = await JudoPayApiBase.Payments.Create(paymentWithCard);

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            // Can't check WebPaymentReference on receipt yet (until JR-4659 implemented)
        }

        [Test, TestCaseSource(typeof(WebPaymentsTestSource), nameof(WebPaymentsTestSource.ValidateFailureTestCases))]
        public void ValidateWithoutSuccess(WebPaymentRequestModel webPayment, JudoModelErrorCode expectedModelErrorCode)
        {
            var webPaymentResult = JudoPayApiBase.WebPayments.Payments.Create(webPayment).Result;

            Assert.That(webPaymentResult, Is.Not.Null);
            Assert.That(webPaymentResult.HasError, Is.True);
            Assert.That(webPaymentResult.Response, Is.Null);
            Assert.That(webPaymentResult.Error, Is.Not.Null);
            Assert.That((int)JudoApiError.General_Model_Error, Is.EqualTo(webPaymentResult.Error.Code));

            var fieldErrors = webPaymentResult.Error.ModelErrors;
            Assert.That(fieldErrors, Is.Not.Null);
            Assert.That(fieldErrors.Count >= 1, Is.True);
            Assert.That(fieldErrors.Any(x => x.Code == (int)expectedModelErrorCode), Is.True);
        }

        [Test]
        public async Task SampleCreationPaymentSessionFor3DS2()
        {
            var client = JudoPaymentsFactory.Create(
                        JudoEnvironment.Sandbox, "ApiToken", "ApiSecret");

            var paymentSessionRequestModel = new WebPaymentRequestModel
            {
                JudoId = "100100100",
                YourConsumerReference = "3f7064d3-43e4-45a9-8329-2c4b9dd4d9e0",
                // A guid will be generated for YourPaymentReference
                YourPaymentMetaData = new Dictionary<string, object>
                {
                    { "key1", "value1" },
                    { "key2", "value2" }
                },
                Amount = 1.01m,
                Currency = "GBP",
                ExpiryDate = DateTimeOffset.Now.AddHours(24),
                ThreeDSecure = new ThreeDSecureTwoModel
                {
                    AuthenticationSource = ThreeDSecureTwoAuthenticationSource.Browser,
                    ChallengeRequestIndicator = ThreeDSecureTwoChallengeRequestIndicator.ChallengeAsMandate
                }
                // PrimaryAccountDetails should also be set for MCC-6012 merchants
            };
            
            var webPaymentResult = await client.WebPayments.Payments.Create(paymentSessionRequestModel);

            if (webPaymentResult.HasError)
            {
                // HandleError
            }
            else
            {
                var paymentSessionReference = webPaymentResult.Response.Reference;
                var yourPaymentReference = paymentSessionRequestModel.YourPaymentReference;
                Assert.That(paymentSessionReference, Is.Not.Null);
                Assert.That(yourPaymentReference, Is.Not.Null);
            }
        }

        [Test]
        public void PaymentSessionCancel()
        {
            var request = GetWebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.Payments.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            var reference = result.Response.Reference;

            var cancelResult = JudoPayApiElevated.WebPayments.Payments.Cancel(reference).Result;

            Assert.That(cancelResult, Is.Not.Null);
            Assert.That(cancelResult.HasError, Is.False);
            Assert.That(cancelResult.Response.Status, Is.EqualTo(WebPaymentStatus.Cancelled));
            Assert.That(cancelResult.Response.Reference, Is.EqualTo(result.Response.Reference));
        }

        [Test]
        public void PreAuthSessionCancel()
        {
            var request = GetWebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.PreAuths.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            var reference = result.Response.Reference;

            var cancelResult = JudoPayApiElevated.WebPayments.PreAuths.Cancel(reference).Result;

            Assert.That(cancelResult, Is.Not.Null);
            Assert.That(cancelResult.HasError, Is.False);
            Assert.That(cancelResult.Response.Status, Is.EqualTo(WebPaymentStatus.Cancelled));
            Assert.That(cancelResult.Response.Reference, Is.EqualTo(result.Response.Reference));
        }

        [Test]
        public void CheckCardSessionCancel()
        {
            var request = GetWebPaymentRequestModel();

            var result = JudoPayApiElevated.WebPayments.CheckCards.Create(request).Result;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.HasError, Is.False);
            Assert.That(result.Response, Is.Not.Null);
            var reference = result.Response.Reference;

            var cancelResult = JudoPayApiElevated.WebPayments.CheckCards.Cancel(reference).Result;

            Assert.That(cancelResult, Is.Not.Null);
            Assert.That(cancelResult.HasError, Is.False);
            Assert.That(cancelResult.Response.Status, Is.EqualTo(WebPaymentStatus.Cancelled));
            Assert.That(cancelResult.Response.Reference, Is.EqualTo(result.Response.Reference));
        }

        [Test]
        public void GetShortReferenceFromWebPayment()
        {
            // Given a WebPayment session
            var yourConsumerReference = "432438862";
            var webPaymentRequest = new WebPaymentRequestModel
            {
                JudoId = Configuration.Judoid,
                YourConsumerReference = yourConsumerReference,
                Amount = 25
            };

            var webPaymentResult = JudoPayApiBase.WebPayments.Payments.Create(webPaymentRequest).Result;
            Assert.That(webPaymentResult, Is.Not.Null);
            Assert.That(webPaymentResult.HasError, Is.False);

            var webPaymentReference = webPaymentResult.Response.Reference;
            Assert.That(webPaymentReference, Is.Not.Null);

            var shortUrl = webPaymentResult.Response.ShortUrl;

            // When session is retrieved by reference
            var paymentSession = JudoPayApiBase.WebPayments.Transactions.Get(
                webPaymentReference).Result;

            Assert.That(paymentSession, Is.Not.Null);
            Assert.That(paymentSession.HasError, Is.False);

            // Then shortReference on payment session matches end of shortUrl from response
            Assert.That(paymentSession.Response.ShortReference, Is.Not.Null);
            var shortRef = shortUrl?.Substring(shortUrl.LastIndexOf('/') + 1);
            Assert.That(shortRef, Is.EqualTo(paymentSession.Response.ShortReference));
        }

        [Test]
        public void GetReceiptFromCompletedWebPayment()
        {
            // Given a WebPayment session
            var yourConsumerReference = "432438862";
            var webPaymentRequest = new WebPaymentRequestModel
            {
                JudoId = Configuration.Judoid,
                YourConsumerReference = yourConsumerReference,
                Amount = 25
            };

            var webPaymentResult = JudoPayApiBase.WebPayments.Payments.Create(webPaymentRequest).Result;
            Assert.That(webPaymentResult, Is.Not.Null);
            Assert.That(webPaymentResult.HasError, Is.False);

            var webPaymentReference = webPaymentResult.Response.Reference;
            Assert.That(webPaymentReference, Is.Not.Null);

            // And an associated payment (passing webPaymentReference)
            var paymentWithCard = GetCardPaymentModel();
            paymentWithCard.WebPaymentReference = webPaymentReference;

            // Set other fields to be identical for the authentication to be successful 
            paymentWithCard.Amount = webPaymentRequest.Amount;
            paymentWithCard.YourConsumerReference = webPaymentRequest.YourConsumerReference;
            paymentWithCard.YourPaymentReference = webPaymentRequest.YourPaymentReference;

            var paymentResponse = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(paymentResponse, Is.Not.Null);
            Assert.That(paymentResponse.HasError, Is.False);
            Assert.That(paymentResponse.Response.Result, Is.EqualTo("Success"));

            // When session is retrieved by reference
            var paymentSession = JudoPayApiBase.WebPayments.Transactions.Get(
                webPaymentReference).Result;

            Assert.That(paymentSession, Is.Not.Null);
            Assert.That(paymentSession.HasError, Is.False);

            // Then receipt on payment session matches that of transaction
            Assert.That(paymentSession.Response.Receipt, Is.Not.Null);
            Assert.That(paymentResponse.Response.ReceiptId,
                Is.EqualTo(paymentSession.Response.Receipt.ReceiptId));
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void GetAllowIncrementFromWebPayment(bool? allowIncrement)
        {
            // Given a WebPayment session
            var yourConsumerReference = "432438862";
            var webPaymentRequest = new WebPaymentRequestModel
            {
                JudoId = Configuration.Judoid,
                YourConsumerReference = yourConsumerReference,
                Amount = 25,
                AllowIncrement = allowIncrement
            };

            // For a PreAuth
            var webPaymentResult = JudoPayApiBase.WebPayments.PreAuths.Create(webPaymentRequest).Result;
            Assert.That(webPaymentResult, Is.Not.Null);
            Assert.That(webPaymentResult.HasError, Is.False);
            var webPaymentReference = webPaymentResult.Response.Reference;
            Assert.That(webPaymentReference, Is.Not.Null);

            // When session is retrieved by reference
            var paymentSession = JudoPayApiBase.WebPayments.Transactions.Get(
                webPaymentReference).Result;

            Assert.That(paymentSession, Is.Not.Null);
            Assert.That(paymentSession.HasError, Is.False);

            // Then allowIncrement on response matches that on session
            Assert.That(allowIncrement, Is.EqualTo(paymentSession.Response.AllowIncrement));
        }

        [Test, Explicit("Requires API tokens using network tokens")]
        [TestCase(true, true)]
        [TestCase(false, false)]
        [TestCase(null, false)]
        public async Task GetDisableNetworkTokenisationFromWebPayment(bool? disableNetworkTokenisation, bool expectedDisableNetworkTokenisation)
        {
            // Given a WebPayment session
            var yourConsumerReference = "432438862";
            var merchantPaymentReference = Guid.NewGuid().ToString();
            var webPaymentRequest = new WebPaymentRequestModel
            {
                JudoId = Configuration.Judoid,
                YourConsumerReference = yourConsumerReference,
                YourPaymentReference = merchantPaymentReference,
                Amount = 25,
                DisableNetworkTokenisation = disableNetworkTokenisation
            };

            // For a PreAuth
            var webPaymentResult = JudoPayApiBase.WebPayments.PreAuths.Create(webPaymentRequest).Result;
            Assert.That(webPaymentResult, Is.Not.Null);
            Assert.That(webPaymentResult.HasError, Is.False);
            var webPaymentReference = webPaymentResult.Response.Reference;
            Assert.That(webPaymentReference, Is.Not.Null);

            // When session is retrieved by reference
            var paymentSession = JudoPayApiBase.WebPayments.Transactions.Get(
                webPaymentReference).Result;

            Assert.That(paymentSession, Is.Not.Null);
            Assert.That(paymentSession.HasError, Is.False);

            // Then disableNetworkTokenisation on payment session is always null
            Assert.That(paymentSession.Response.DisableNetworkTokenisation, Is.Null);

            // If if a preauth is made referencing this session, without specifying the
            // disableNetworkTokenisation attribute
            var paymentWithCard = GetCardPaymentModel(yourConsumerReference: webPaymentRequest.YourConsumerReference);
            paymentWithCard.YourPaymentReference = merchantPaymentReference;
            paymentWithCard.WebPaymentReference = webPaymentReference;
            var response = await JudoPayApiBase.Payments.Create(paymentWithCard);

            Assert.That(response, Is.Not.Null);
            var receipt = response.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);

            // Then DisableNetworkTokenisation attribute on the receipt is populated as expected
            Assert.That(expectedDisableNetworkTokenisation, Is.EqualTo(receipt.DisableNetworkTokenisation));
        }

        [Test]
        [TestCase(true, true)]
        [TestCase(false, false)]
        [TestCase(null, false)]
        public void GetMandateBillingAddressFromWebPayment(bool? mandateBillingAddress, bool expectedMandateBillingAddress)
        {
            // Given a WebPayment session
            var yourConsumerReference = "432438862";
            var webPaymentRequest = new WebPaymentRequestModel
            {
                JudoId = Configuration.Judoid,
                YourConsumerReference = yourConsumerReference,
                Amount = 25,
                MandateBillingAddress = mandateBillingAddress
            };

            // For a PreAuth
            var webPaymentResult = JudoPayApiBase.WebPayments.PreAuths.Create(webPaymentRequest).Result;
            Assert.That(webPaymentResult, Is.Not.Null);
            Assert.That(webPaymentResult.HasError, Is.False);
            var webPaymentReference = webPaymentResult.Response.Reference;
            Assert.That(webPaymentReference, Is.Not.Null);

            // When session is retrieved by reference
            var paymentSession = JudoPayApiBase.WebPayments.Transactions.Get(
                webPaymentReference).Result;

            Assert.That(paymentSession, Is.Not.Null);
            Assert.That(paymentSession.HasError, Is.False);

            // Then mandateBillingAddress on response matches that expected
            Assert.That(expectedMandateBillingAddress, Is.EqualTo(paymentSession.Response.MandateBillingAddress));
        }

        internal class WebPaymentsTestSource
        {
            public static IEnumerable ValidateFailureTestCases
            {
                get
                {
                    yield return new TestCaseData(new WebPaymentRequestModel
                    {
                        Amount = 1.20m,
                        JudoId = "Invalid",
                        YourConsumerReference = "User10"
                    }, JudoModelErrorCode.JudoId_Not_Valid_1).SetName("ValidateWebPaymentInvalidJudoId");
                    yield return new TestCaseData(new WebPaymentRequestModel
                    {
                        Amount = 1.20m,
                        JudoId = null,
                        YourConsumerReference = "User10"
                    }, JudoModelErrorCode.JudoId_Not_Supplied_1).SetName("ValidateWebPaymentMissingJudoId");
                    yield return new TestCaseData(new WebPaymentRequestModel
                    {
                        Amount = 1.20m,
                        JudoId = "100200302",
                        YourConsumerReference = null
                    }, JudoModelErrorCode.Consumer_Reference_Not_Supplied).SetName("ValidateWebPaymentMissingConsumerReference");
                    yield return new TestCaseData(new WebPaymentRequestModel
                    {
                        Amount = 1.20m,
                        JudoId = "100200302",
                        YourConsumerReference = ""
                    }, JudoModelErrorCode.Consumer_Reference_Not_Supplied).SetName("ValidateWebPaymentEmptyConsumerReference");
                    // Amount is not mandatory for WebPayments;
                    yield return new TestCaseData(new WebPaymentRequestModel
                    {
                        Amount = -1m,
                        JudoId = "100200302",
                        YourConsumerReference = "User10"
                    }, JudoModelErrorCode.Amount_Must_Be_Greater_Than_Or_Equal_To_0).SetName("ValidateWebPaymentNegativeAmount");
                }
            }
        }
    }
}