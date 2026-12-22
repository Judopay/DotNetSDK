using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using JudoPayDotNet;
using JudoPayDotNet.Http;
using JudoPayDotNet.Models;
using JudoPayDotNet.Logging;
using Newtonsoft.Json.Linq;
using NSubstitute;
using NUnit.Framework;

namespace JudoPayDotNetTests.Clients
{
    [TestFixture]
    public class PaymentTests
    {
        private const string DefaultCardExpiry = "12/30";

        // Test data
        private class PaymentsTestSource
        {
            public static IEnumerable CreateSuccessTestCases
            {
                get
                {
                    yield return
                        new TestCaseData(new CardPaymentModel
                                             {
                                                 Amount = 2.0m,
                                                 CardAddress = new CardAddressModel { Address1 = "Test Street", PostCode = "W40 9AU", Town = "Town" },
                                                 CardNumber = "348417606737499",
                                                 CV2 = "420",
                                                 EmailAddress = "testaccount@judo.com",
                                                 ExpiryDate = DefaultCardExpiry,
                                                 JudoId = "100200300",
                                                 MobileNumber = "07999999999",
                                                 PhoneCountryCode = "44",
                                                 YourConsumerReference = "User10"
                                             },
                            @"{
                            receiptId : '134567',
                            type : 'Create',
                            judoId : '12456',
                            originalAmount : 20,
                            amount : 20,
                            netAmount : 20,
                            cardDetails :
                                {
                                    cardLastfour : '1345',
                                    endDate : '1214',
                                    cardToken : 'ASb345AE',
                                    cardType : 'VISA'
                                },
                            currency : 'GBP',
                            consumer : 
                                {
                                    yourConsumerReference : 'Consumer1'
                                }
                            }",
                            "134567").SetName("PayWithCardWithSuccess");
                    yield return
                        new TestCaseData(new CardPaymentModel
                            {
                                Amount = 2.0m,
                                CardAddress = new CardAddressModel {Address1 = "Test Street", PostCode = "W40 9AU", Town = "Town"},
                                CardNumber = "348417606737499",
                                CV2 = "420",
                                EmailAddress = "testaccount@judo.com",
                                ExpiryDate = DefaultCardExpiry,
                                JudoId = "100200300",
                                MobileNumber = "07999999999",
                                PhoneCountryCode = "44",
                                YourConsumerReference = "User10",
                                WebPaymentReference = "5QcAAAMAAAACAAAADgAAAK20e_PSuGkRJQHBok_3cBGzcRlxWeUlZz70Y_f-bPqOUDimvg"
                        },
                            @"{
                            receiptId : '134567',
                            type : 'Create',
                            judoId : '12456',
                            originalAmount : 20,
                            amount : 20,
                            netAmount : 20,
                            cardDetails :
                                {
                                    cardLastfour : '1345',
                                    endDate : '1214',
                                    cardToken : 'ASb345AE',
                                    cardType : 'VISA'
                                },
                            currency : 'GBP',
                            consumer :
                                {
                                    yourConsumerReference : 'Consumer1'
                                }
                            }",
                            "134567").SetName("PayWithCardWithWebPaymentReferenceSuccess");
                    yield return
                        new TestCaseData(new TokenPaymentModel
                                             {
                                                 Amount = 2.0m,
                                                 CV2 = "420",
                                                 CardToken = "A24BS2",
                                                 EmailAddress = "testaccount@judo.com",
                                                 JudoId = "100200300",
                                                 MobileNumber = "07999999999",
                                                 PhoneCountryCode = "44",
                                                 YourConsumerReference = "User10"
                                             },
                            @"{
                            receiptId : '134567',
                            type : 'Create',
                            judoId : '12456',
                            originalAmount : 20,
                            amount : 20,
                            netAmount : 20,
                            cardDetails :
                                {
                                    cardLastfour : '1345',
                                    endDate : '1214',
                                    cardToken : 'ASb345AE',
                                    cardType : 'VISA'
                                },
                            currency : 'GBP',
                            consumer : 
                                {
                                    yourConsumerReference : 'Consumer1'
                                }
                            }",
                            "134567").SetName("PayWithTokenWithSuccess");
                    yield return
                        new TestCaseData(new ApplePayPaymentModel()
                            {
                                Amount = 2.0m,
                                JudoId = "100200300",
                                YourConsumerReference = "User10",
                                PkPayment = new PKPaymentInnerModel
                                {
                                    Token = new ApplePayTokenModel
                                    {
                                        PaymentData = new JObject
                                        {
                                            { "data", "value" },
                                            { "signature", "value" },
                                            { "header", new JObject
                                                {
                                                    { "publicKeyHash", "value" },
                                                    { "ephemeralPublicKey", "value" },
                                                    { "transactionId", "value" }
                                                }
                                            },
                                            { "version", "EC_v1" }
                                        },
                                        PaymentMethod = new ApplePayPaymentMethodModel
                                        {
                                            DisplayName = "Visa 1234",
                                            Network = "Visa",
                                            Type = "debit"
                                        }
                                    },
                                    BillingContact = new ApplePayCardAddressModel
                                    {
                                        AddressLines = new List<string>{ "Line1", "Line2", "Line3"},
                                        PostalCode = "AB1 2CD",
                                        CountryCode = "uk",
                                        Locality = "GeorgeTown",
                                        AdministrativeArea = "ON",
                                    }
                                }
                            },
                            @"{
                            receiptId : '134567',
                            type : 'Create',
                            judoId : '12456',
                            originalAmount : 20,
                            amount : 20,
                            netAmount : 20,
                            cardDetails :
                                {
                                    cardLastfour : '1345',
                                    endDate : '1214',
                                    cardToken : 'ASb345AE',
                                    cardType : 'VISA'
                                },
                            currency : 'GBP',
                            consumer : 
                                {
                                    yourConsumerReference : 'Consumer1'
                                }
                            }",
                            "134567").SetName("PayWithApplePayWithSuccess");
                    yield return
                        new TestCaseData(new GooglePayPaymentModel
                        {
                            Amount = 2.0m,
                            JudoId = "100200300",
                            YourConsumerReference = "User10",
                            GooglePayWallet = new GooglePayWalletModel
                            {
                                Token = "value",
                                CardNetwork = "Visa",
                                CardDetails = "1234"
                            }
                        },
                        @"{
                            receiptId : '134567',
                            type : 'Create',
                            judoId : '12456',
                            originalAmount : 20,
                            amount : 20,
                            netAmount : 20,
                            cardDetails :
                                {
                                    cardLastfour : '1345',
                                    endDate : '1214',
                                    cardToken : 'ASb345AE',
                                    cardType : 'VISA'
                                },
                            currency : 'GBP',
                            consumer : 
                                {
                                    yourConsumerReference : 'Consumer1'
                                }
                        }",
                        "134567").SetName("PayWithGoogPayWithSuccess");
                }
            }

            public static IEnumerable CreateFailureTestCases
            {
                get
                {
                    yield return
                        new TestCaseData(new CardPaymentModel
                                             {
                                                 Amount = 2.0m,
                                                 CardAddress = new CardAddressModel { Address1 = "Test Street", PostCode = "W40 9AU", Town = "Town" },
                                                 CardNumber = "348417606737499",
                                                 CV2 = "420",
                                                 EmailAddress = "testaccount@judo.com",
                                                 ExpiryDate = DefaultCardExpiry,
                                                 JudoId = "100200300",
                                                 MobileNumber = "07999999999",
                                                 PhoneCountryCode = "44",
                                                 YourConsumerReference = "User10"
                                             },
                            @"    
                        {
                            message : 'Payment not made',
                            modelErrors : [{
                                            fieldName : 'receiptId',
                                            message : 'To large',
                                            detail : 'This field has to be at most 20 characters',
                                            code : '0'
                                          }],
                            code : '200',
                            category : '0'
                        }",
                            200).SetName("PayWithCardWithoutSuccess");
                    yield return
                        new TestCaseData(new TokenPaymentModel
                                             {
                                                 Amount = 2.0m,
                                                 CV2 = "420",
                                                 CardToken = "A24BS2",
                                                 EmailAddress = "testaccount@judo.com",
                                                 JudoId = "100200300",
                                                 MobileNumber = "07999999999",
                                                 PhoneCountryCode = "44",
                                                 YourConsumerReference = "User10"
                                             },
                            @"    
                        {
                            message : 'Payment not made',
                            modelErrors : [{
                                            fieldName : 'receiptId',
                                            message : 'To large',
                                            detail : 'This field has to be at most 20 characters',
                                            code : '0'
                                          }],
                            code : '200',
                            category : '0'
                        }",
                            200).SetName("PayWithTokenWithoutSuccess");
                }
            }

            public static IEnumerable ValidateFailureTestCases
            {
                get
                {
                    yield return
                        new TestCaseData(new CardPaymentModel
                            {
                                Amount = 2.0m,
                                CardAddress = new CardAddressModel { Address1 = "Test Street", PostCode = "W40 9AU", Town = "Town" },
                                CardNumber = "348417606737499",
                                CV2 = "420",
                                EmailAddress = "testaccount@judo.com",
                                ExpiryDate = DefaultCardExpiry,
                                JudoId = "100200300",
                                MobileNumber = "07999999999",
                                PhoneCountryCode = "44",
                                YourConsumerReference = "User10"
                            },
                            @"    
                        {
                            message : 'Payment not made',
                            modelErrors : [{
                                            fieldName : 'receiptId',
                                            message : 'To large',
                                            detail : 'This field has to be at most 20 characters',
                                            code : '0'
                                          }],
                            code : '12',
                            category : '0'
                        }",
                            JudoApiError.Payment_Failed).SetName("ValidateCardPaymentWithoutSuccess");
                    new TestCaseData(new TokenPaymentModel
                        {
                            Amount = 2.0m,
                            CardToken = "",
                            CV2 = "420",
                            EmailAddress = "testaccount@judo.com",
                            JudoId = "100200300",
                            MobileNumber = "07999999999",
                            YourConsumerReference = "User10"
                        },
                        @"
                        {
                            message : 'Sorry, we're unable to process your request. Please check your details and try again.',
                            modelErrors : [{
                                            fieldName : 'CardToken',
                                            message : 'Sorry, but for this transaction a card token must be supplied. Please check your details and try again.',
                                            detail : 'Sorry, we are unable to process your request at this time.',
                                            code : '52'
                                          }],
                            code : '1',
                            category : '2'
                        }",
                        JudoApiError.Payment_Failed).SetName("ValidateCardTokenWithoutSuccess");
                }
            }
        }

        [Test, TestCaseSource(typeof(PaymentsTestSource), "CreateSuccessTestCases")]
        public void PayWithSuccess(PaymentModel payment, string responseData, string receiptId)
        {
            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            IResult<ITransactionResult> paymentReceiptResult = null;

            // ReSharper disable CanBeReplacedWithTryCastAndCheckForNull
            if (payment is CardPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((CardPaymentModel)payment).Result;
            }
            else if (payment is TokenPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((TokenPaymentModel)payment).Result;
            }
            else if (payment is ApplePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((ApplePayPaymentModel)payment).Result;
            }
            else if (payment is GooglePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((GooglePayPaymentModel)payment).Result;
            }
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            Assert.That(paymentReceiptResult.Response.ReceiptId, Is.EqualTo("134567"));
        }

        [Test, TestCaseSource(typeof(PaymentsTestSource), "CreateSuccessTestCases")]
        public void ExtraHeadersAreSent(PaymentModel payment, string responseData, string receiptId)
        {
            const string EXTRA_HEADER_NAME = "X-Extra-Request-Header";

            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Is<HttpRequestMessage>(r => r.Headers.Contains(EXTRA_HEADER_NAME))).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            IResult<ITransactionResult> paymentReceiptResult = null;

            payment.HttpHeaders.Add(EXTRA_HEADER_NAME, "some random value");

            // ReSharper disable CanBeReplacedWithTryCastAndCheckForNull
            if (payment is CardPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((CardPaymentModel)payment).Result;
            }
            else if (payment is TokenPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((TokenPaymentModel)payment).Result;
            }
            else if (payment is ApplePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((ApplePayPaymentModel)payment).Result;
            }
            else if (payment is GooglePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((GooglePayPaymentModel)payment).Result;
            }
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            Assert.That(paymentReceiptResult.Response.ReceiptId, Is.EqualTo("134567"));
        }

        [Test, TestCaseSource(typeof(PaymentsTestSource), "CreateFailureTestCases")]
        public void PayWithError(PaymentModel payment, string responseData, JudoApiError errorType)
        {
            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            IResult<ITransactionResult> paymentReceiptResult = null;

            // ReSharper disable CanBeReplacedWithTryCastAndCheckForNull
            if (payment is CardPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((CardPaymentModel)payment).Result;
            }
            else if (payment is TokenPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((TokenPaymentModel)payment).Result;
            }
            else if (payment is ApplePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((ApplePayPaymentModel)payment).Result;
            }
            else if (payment is GooglePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((GooglePayPaymentModel)payment).Result;
            }
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.True);
            Assert.That(paymentReceiptResult.Response, Is.Null);
            Assert.That(paymentReceiptResult.Error, Is.Not.Null);
            Assert.That((int)errorType, Is.EqualTo(paymentReceiptResult.Error.Code));
        }

        [Test, TestCaseSource(typeof(PaymentsTestSource), "ValidateFailureTestCases")]
        public void ValidateWithoutSuccess(PaymentModel payment, string responseData, JudoApiError errorType)
        {
            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            IResult<ITransactionResult> paymentReceiptResult = null;

            // ReSharper disable CanBeReplacedWithTryCastAndCheckForNull
            if (payment is CardPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((CardPaymentModel)payment).Result;
            }
            else if (payment is TokenPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((TokenPaymentModel)payment).Result;
            }
            else if (payment is ApplePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((ApplePayPaymentModel)payment).Result;
            }
            else if (payment is GooglePayPaymentModel)
            {
                paymentReceiptResult = judo.Payments.Create((GooglePayPaymentModel)payment).Result;
            }
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.True);
            Assert.That(paymentReceiptResult.Response, Is.Null);
            Assert.That(paymentReceiptResult.Error, Is.Not.Null);
            Assert.That((int)errorType, Is.EqualTo(paymentReceiptResult.Error.Code));
        }

        [Test]
        public void TestPaymentWithWebPaymentReference()
        {
            var webPaymentReference = "5QcAAAMAAAACAAAADgAAAK20e_PSuGkRJQHBok_3cBGzcRlxWeUlZz70Y_f-bPqOUDimvg";
            var paymentModel = new CardPaymentModel
            {
                Amount = 2.0m,
                CardAddress = new CardAddressModel {Address1 = "Test Street", PostCode = "W40 9AU", Town = "Town"},
                CardNumber = "348417606737499",
                CV2 = "420",
                EmailAddress = "testaccount@judo.com",
                ExpiryDate = DefaultCardExpiry,
                JudoId = "100200300",
                MobileNumber = "07999999999",
                PhoneCountryCode = "44",
                YourConsumerReference = "User10",
                WebPaymentReference = webPaymentReference
            };
            Assert.That(paymentModel.WebPaymentReference, Is.EqualTo(webPaymentReference));
        }

        [Test]
        public void ThreeDSecureResponse()
        {
            // Given an API response with the threeDSecure attributes set on the response
            var responseData = @"{
                            receiptId : '134567',
                            judoId : '12456',
                            originalAmount : 20,
                            amount : 20,
                            netAmount : 20,
                            cardDetails :
                                {
                                    cardLastfour : '1345',
                                    endDate : '1214',
                                    cardToken : 'ASb345AE',
                                    cardType : 'VISA'
                                },
                            currency : 'GBP',
                            consumer : 
                                {
                                    yourConsumerReference : 'Consumer1'
                                },
                            threeDSecure : 
                                {
                                    attempted : true,
                                    challengeCompleted : true,
                                    result : 'PASSED',
                                    eci : '05'
                                }
                            }";

            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            var paymentReceiptResult = judo.Payments.Create(new CardPaymentModel()).Result;
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            // These are mapped to the expected response properties on the PaymentReceiptModel
            var receipt = paymentReceiptResult.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.ThreeDSecure, Is.Not.Null);
            Assert.That(receipt.ThreeDSecure.Attempted, Is.True);
            Assert.That(receipt.ThreeDSecure.ChallengeCompleted, Is.Not.Null);
            Assert.That(receipt.ThreeDSecure.ChallengeCompleted, Is.True);
            Assert.That(receipt.ThreeDSecure.Result, Is.EqualTo("PASSED"));
            Assert.That(receipt.ThreeDSecure.Eci, Is.EqualTo("05"));
        }

        [Test]
        public void NetworkTokenisationDetailsResponse()
        {
            // Given an API response with the networkTokenisationDetails attributes set on the response
            var responseData = @"{
                            receiptId : '134567',
                            judoId : '12456',
                            originalAmount : 20,
                            amount : 20,
                            netAmount : 20,
                            cardDetails :
                                {
                                    cardLastfour : '1345',
                                    endDate : '1214',
                                    cardToken : 'ASb345AE',
                                    cardType : 'VISA'
                                },
                            currency : 'GBP',
                            consumer : 
                                {
                                    yourConsumerReference : 'Consumer1'
                                },
                            networkTokenisationDetails : 
                                {
                                    networkTokenProvisioned : true,
                                    networkTokenUsed : true,
                                    accountDetailsUpdated : true,
                                    virtualPan : 
                                        {
                                            lastFour : '1234',
                                            expiryDate : '1235'  
                                        }
                                }
                            }";

            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            var paymentReceiptResult = judo.Payments.Create(new CardPaymentModel()).Result;
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            // These are mapped to the expected response properties on the PaymentReceiptModel
            var receipt = paymentReceiptResult.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.NetworkTokenisationDetails, Is.Not.Null);
            Assert.That(receipt.NetworkTokenisationDetails.NetworkTokenProvisioned, Is.True);
            Assert.That(receipt.NetworkTokenisationDetails.NetworkTokenUsed, Is.True);
            Assert.That(receipt.NetworkTokenisationDetails.AccountDetailsUpdated, Is.Not.Null);
            Assert.That(receipt.NetworkTokenisationDetails.AccountDetailsUpdated, Is.True);
            Assert.That(receipt.NetworkTokenisationDetails.VirtualPan, Is.Not.Null);
            Assert.That(receipt.NetworkTokenisationDetails.VirtualPan.LastFour, Is.EqualTo("1234"));
            Assert.That(receipt.NetworkTokenisationDetails.VirtualPan.ExpiryDate, Is.EqualTo("1235"));
        }

        [Test]
        public void TransactionLinkIdResponse()
        {
            // Given an API response with the transactionLinkId attributes set on the response
            var responseData = """
                                {
                                    receiptId : '134567',
                                    judoId : '12456',
                                    originalAmount : 20,
                                    amount : 20,
                                    netAmount : 20,
                                    cardDetails :
                                        {
                                            cardLastfour : '1345',
                                            endDate : '1214',
                                            cardToken : 'ASb345AE',
                                            cardType : 'VISA'
                                        },
                                    currency : 'GBP',
                                    consumer : 
                                        {
                                            yourConsumerReference : 'Consumer1'
                                        },
                                    transactionLinkId : 'TX123456'
                                    }
                                """;

            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            var paymentReceiptResult = judo.Payments.Create(new CardPaymentModel()).Result;
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            // These are mapped to the expected response properties on the PaymentReceiptModel
            var receipt = paymentReceiptResult.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.TransactionLinkId, Is.EqualTo("TX123456"));
        }

        [Test]
        public void AcquirerConsumerReferenceResponse()
        {
            // Given an API response with the acquirerConsumerReference attributes set on the response
            var responseData = """
                                {
                                    receiptId : '134567',
                                    judoId : '12456',
                                    originalAmount : 20,
                                    amount : 20,
                                    netAmount : 20,
                                    cardDetails :
                                        {
                                            cardLastfour : '1345',
                                            endDate : '1214',
                                            cardToken : 'ASb345AE',
                                            cardType : 'VISA'
                                        },
                                    currency : 'GBP',
                                    consumer :
                                        {
                                            yourConsumerReference : 'Consumer1',
                                            acquirerConsumerReference : 'AcquirerConsumerRef'
                                        }
                                    }
                                """;

            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(httpClient, DotNetLoggerFactory.Create, "http://something.com"));

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            var paymentReceiptResult = judo.Payments.Create(new CardPaymentModel()).Result;
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            // These are mapped to the expected response properties on the PaymentReceiptModel
            var receipt = paymentReceiptResult.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.Consumer, Is.Not.Null);
            Assert.That(receipt.Consumer.AcquirerConsumerReference, Is.EqualTo("AcquirerConsumerRef"));
        }
    }
}