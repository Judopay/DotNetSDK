using System.Net;
using JudoPayDotNet.Enums;
using JudoPayDotNet.Models;
using NUnit.Framework;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class ThreeDAuthorizationTests : IntegrationTestsBase
    {
        [Test]
        public void PaymentWithThreeDSecureTwoRequiresDeviceDetailsCheck()
        {
            var paymentModel = PrepareThreeDSecureTwoCardPayment();

            var paymentResponse = JudoPayApiThreeDSecure2.Payments.Create(paymentModel).Result;
            Assert.That(paymentResponse, Is.Not.Null);

            if (paymentResponse.HasError)
            {
                if (paymentResponse.Error.Code == (int)HttpStatusCode.Forbidden)
                {
                    // Failed to authenticate - check your ApiToken and Secret
                }
                else if (paymentResponse.Error.ModelErrors != null)
                {
                    // Validation failed on the request, chech each list entry for details
                }
                else
                {
                    // Refer to https://docs.judopay.com/Content/Developer%20Tools/Codes.htm#Errors
                    var errorCode = paymentResponse.Error.Code;
                }
            }
            else if (paymentResponse.Response is PaymentReceiptModel receipt)
            {
                // Transaction was processed at gateway, check receipt for details
                var receiptId = receipt.ReceiptId;
                var status = receipt.Result;
                if (receipt.Result == "Success")
                {
                    var cardToken = receipt.CardDetails.CardToken;
                }
            }
            else if (paymentResponse.Response is PaymentRequiresThreeDSecureTwoModel threeDSecureTwoResponseModel)
            {
                if (threeDSecureTwoResponseModel.MethodUrl != null)
                {
                    // Device details are required - POST md as threeDSMethodData to methodUrl 
                    var methodUrl = threeDSecureTwoResponseModel.MethodUrl;
                    var md = threeDSecureTwoResponseModel.Md;
                }
                else if (threeDSecureTwoResponseModel.ChallengeUrl != null)
                {
                    // Challenge is required - POST creq to challengeUrl 
                    var challengeUrl = threeDSecureTwoResponseModel.ChallengeUrl;
                    var creq = threeDSecureTwoResponseModel.CReq;
                }
            }
        }

        [Test]
        public void PaymentWithThreedSecureTwoResumeRequest()
        {
            var paymentRequest = PrepareThreeDSecureTwoCardPayment();
            var paymentResponse = JudoPayApiThreeDSecure2.Payments.Create(paymentRequest).Result;
            Assert.That(paymentResponse, Is.Not.Null);
            Assert.That(paymentResponse.HasError, Is.False);

            var paymentReceipt = paymentResponse.Response as PaymentRequiresThreeDSecureTwoModel;
            Assert.That(paymentReceipt, Is.Not.Null);
            Assert.That(paymentReceipt.Result, Is.EqualTo("Additional device data is needed for 3D Secure 2"));

            // Prepare the resume request once device details gathering happened 
            var resumeRequest = new ResumeThreeDSecureTwoModel
            {
                CV2 = "452",
                MethodCompletion = MethodCompletion.Yes
            };
            var resumeResponse = JudoPayApiThreeDSecure2.ThreeDs.Resume3DSecureTwo(
                paymentReceipt.ReceiptId, resumeRequest).Result;

            Assert.That(resumeResponse, Is.Not.Null);
            Assert.That(resumeResponse.HasError, Is.False);

            var resumeReceipt = resumeResponse.Response as PaymentRequiresThreeDSecureTwoModel;

            Assert.That(resumeReceipt, Is.Not.Null);
            Assert.That(resumeReceipt.Result, Is.EqualTo("Challenge completion is needed for 3D Secure 2"));
            Assert.That(resumeReceipt.Message, Is.EqualTo("Issuer ACS has responded with a Challenge URL"));
            Assert.That(resumeReceipt.ChallengeUrl, Is.Not.Null);
            Assert.That(resumeReceipt.Md, Is.Not.Null);
            Assert.That(resumeReceipt.Version, Is.Not.Null);
            Assert.That(resumeReceipt.CReq, Is.Not.Null);

            Assert.That(resumeReceipt.MethodUrl, Is.Null);
        }

        [Test]
        public void PaymentWithThreeDSecureTwoDirectChallengeRequest()
        {
            var paymentRequest = PrepareThreeDSecureTwoCardPayment();

            // Given a scenario that triggers a direct challenge without device details
            paymentRequest.CardHolderName = "FL-SUCCESS-NO-METHOD";

            // When the payment is created
            var paymentResponse = JudoPayApiThreeDSecure2.Payments.Create(paymentRequest).Result;
            Assert.That(paymentResponse, Is.Not.Null);
            Assert.That(paymentResponse.HasError, Is.False);

            // Then the challenge fields are present in the response
            var paymentReceipt = paymentResponse.Response as PaymentRequiresThreeDSecureTwoModel;

            Assert.That(paymentReceipt, Is.Not.Null);
            Assert.That(paymentReceipt.Result, Is.EqualTo("Challenge completion is needed for 3D Secure 2"));
            Assert.That(paymentReceipt.Message, Is.EqualTo("Issuer ACS has responded with a Challenge URL"));
            Assert.That(paymentReceipt.ChallengeUrl, Is.Not.Null);
            Assert.That(paymentReceipt.Version, Is.Not.Null);
            Assert.That(paymentReceipt.CReq, Is.Not.Null);

            Assert.That(paymentReceipt.MethodUrl, Is.Null);
        }

        [Test]
        public void FrictionlessPaymentWithThreeDSecureTwo()
        {
            var paymentRequest = PrepareThreeDSecureTwoCardPayment();

            // Given a scenario that triggers a direct challenge without device details 
            paymentRequest.CardHolderName = "FL-SUCCESSFUL-NO-METHOD";
            paymentRequest.ThreeDSecure.ChallengeRequestIndicator =
                ThreeDSecureTwoChallengeRequestIndicator.NoChallenge;

            // When the payment is created 
            var paymentResponse = JudoPayApiThreeDSecure2.Payments.Create(paymentRequest).Result;
            Assert.That(paymentResponse, Is.Not.Null);
            Assert.That(paymentResponse.HasError, Is.False);

            // Then no device details or challenge is requested and a payment receipt is returned
            var paymentReceipt = paymentResponse.Response as PaymentReceiptModel;
            Assert.That(paymentReceipt, Is.Not.Null);
            Assert.That(paymentReceipt.Result, Is.EqualTo("Success"));
            Assert.That(paymentReceipt.AuthCode, Is.Not.Null);
        }

        [Explicit("Requires manual interaction to complete challenge")]
        public void PaymentWithThreeDSecureTwoCompleteRequest()
        {
            var paymentRequest = PrepareThreeDSecureTwoCardPayment();
            var paymentResponse = JudoPayApiThreeDSecure2.Payments.Create(paymentRequest).Result;

            Assert.That(paymentResponse, Is.Not.Null);
            Assert.That(paymentResponse.HasError, Is.False);

            var paymentReceipt = paymentResponse.Response as PaymentRequiresThreeDSecureTwoModel;

            Assert.That(paymentReceipt, Is.Not.Null);
            Assert.That(paymentReceipt.Result, Is.EqualTo("Additional device data is needed for 3D Secure 2"));

            // Prepare the resume request once device details gathering happened 
            var resumeRequest = new ResumeThreeDSecureTwoModel
            {
                CV2 = "452",
                MethodCompletion = MethodCompletion.Yes
            };
            var resumeResponse = JudoPayApiThreeDSecure2.ThreeDs.Resume3DSecureTwo(
                paymentReceipt.ReceiptId, resumeRequest).Result;

            Assert.That(resumeResponse, Is.Not.Null);
            Assert.That(resumeResponse.HasError, Is.False);

            var resumeReceipt = resumeResponse.Response as PaymentRequiresThreeDSecureTwoModel;

            Assert.That(resumeReceipt, Is.Not.Null);
            Assert.That(resumeReceipt.Result, Is.EqualTo("Challenge completion is needed for 3D Secure 2"));

            // Perform the challenge on the web browser using the information from the Resume

            // Then prepare the Complete request 
            var completeRequest = new CompleteThreeDSecureTwoModel { CV2 = "452" };
            var completeResponse = JudoPayApiThreeDSecure2.ThreeDs.Complete3DSecureTwo(
                paymentReceipt.ReceiptId, completeRequest).Result;

            Assert.That(completeResponse, Is.Not.Null);
            Assert.That(completeResponse.HasError, Is.Not.Null);

            var completeReceipt = resumeResponse.Response as PaymentReceiptModel;
            Assert.That(completeReceipt, Is.Not.Null);
            Assert.That(completeReceipt.JudoId, Is.Not.Null);
            Assert.That(completeReceipt.Result, Is.EqualTo("Success"));
        }

        [Explicit("Requires manual interaction to complete challenge")]
        public void PaymentWithThreeDSecureTwoCompleteRequestWithAccountDetails()
        {
            var paymentRequest = PrepareThreeDSecureTwoCardPayment();
            var paymentResponse = JudoPayApiThreeDSecure2.Payments.Create(
                PrepareThreeDSecureTwoCardPayment()).Result;

            Assert.That(paymentResponse, Is.Not.Null);
            Assert.That(paymentResponse.HasError, Is.False);

            var paymentReceipt = paymentResponse.Response as PaymentRequiresThreeDSecureTwoModel;

            Assert.That(paymentReceipt, Is.Not.Null);
            Assert.That(paymentReceipt.Result, Is.EqualTo("Additional device data is needed for 3D Secure 2"));

            // Prepare account details so they can be sent for follow-up requests 
            var accountDetails = new PrimaryAccountDetailsModel()
            {
                AccountNumber = "123456",
                DateOfBirth = "1980-01-01",
                Name = "John Smith",
                PostCode = "EC2A 4DP"
            };

            // Prepare the resume request containing account details
            var resumeRequest = new ResumeThreeDSecureTwoModel
            {
                CV2 = "452",
                MethodCompletion = MethodCompletion.Yes,
                PrimaryAccountDetails = accountDetails
            };

            var resumeResponse = JudoPayApiThreeDSecure2.ThreeDs.Resume3DSecureTwo(
                paymentReceipt.ReceiptId, resumeRequest).Result;

            Assert.That(resumeResponse, Is.Not.Null);
            Assert.That(resumeResponse.HasError, Is.False);

            var resumeReceipt = resumeResponse.Response as PaymentRequiresThreeDSecureTwoModel;

            Assert.That(resumeReceipt, Is.Not.Null);
            Assert.That(resumeReceipt.Result, Is.EqualTo("Challenge completion is needed for 3D Secure 2"));

            // Perform the challenge on the web browser using the information from the Resume

            // Then prepare the Complete request containing account details
            var completeRequest = new CompleteThreeDSecureTwoModel
            {
                CV2 = "452",
                PrimaryAccountDetails = accountDetails
            };

            var completeResponse = JudoPayApiThreeDSecure2.ThreeDs.Complete3DSecureTwo(
                paymentReceipt.ReceiptId, completeRequest).Result;

            Assert.That(completeResponse, Is.Not.Null);
            Assert.That(completeResponse.HasError, Is.False);

            var completeReceipt = resumeResponse.Response as PaymentReceiptModel;
            Assert.That(completeReceipt, Is.Not.Null);
            Assert.That(completeReceipt.JudoId, Is.Not.Null);
            Assert.That(completeReceipt.Result, Is.EqualTo("Success"));
        }

        [Test]
        public void CheckCardWithThreeDSecureTwoRequiresDeviceDetailsCheck()
        {
            // Given a CheckCard request model
            var checkCardPayment = GetCheckCardModel();

            checkCardPayment.CardHolderName = "CHALLENGE";
            checkCardPayment.MobileNumber = "07999999999";
            checkCardPayment.PhoneCountryCode = "44";
            checkCardPayment.EmailAddress = "contact@judopay.com";

            checkCardPayment.ThreeDSecure = new ThreeDSecureTwoModel
            {
                AuthenticationSource = ThreeDSecureTwoAuthenticationSource.Browser,
                MethodNotificationUrl = "https://www.test.com",
                ChallengeNotificationUrl = "https://www.test.com",
                ChallengeRequestIndicator = ThreeDSecureTwoChallengeRequestIndicator.NoPreference
            };

            // When a request to the CheckCards endpoint is made with a CardHolderName
            // that requires a device details check
            var checkCardResponse = JudoPayApiThreeDSecure2.CheckCards.Create(
                checkCardPayment).Result;

            Assert.That(checkCardResponse, Is.Not.Null);
            Assert.That(checkCardResponse.HasError, Is.False);

            // Then a response indicating a 3DS2 device details check is required is received
            var deviceDetailsResponse = checkCardResponse.Response as PaymentRequiresThreeDSecureTwoModel;
            Assert.That(deviceDetailsResponse, Is.Not.Null);
            Assert.That(deviceDetailsResponse.ReceiptId, Is.Not.Null);
            Assert.That(deviceDetailsResponse.MethodUrl, Is.Not.Null);
            Assert.That(deviceDetailsResponse.Md, Is.Not.Null);
            Assert.That(deviceDetailsResponse.Version, Is.Not.Null);
            Assert.That(deviceDetailsResponse.Result, Is.EqualTo("Additional device data is needed for 3D Secure 2"));
            Assert.That(deviceDetailsResponse.Message, Is.EqualTo("Issuer ACS has requested additional device data gathering"));
        }
    }
}
