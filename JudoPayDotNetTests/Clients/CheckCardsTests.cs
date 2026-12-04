using System.Collections;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using JudoPayDotNet;
using JudoPayDotNet.Http;
using JudoPayDotNet.Models;
using JudoPayDotNet.Logging;
using NSubstitute;
using NUnit.Framework;

namespace JudoPayDotNetTests.Clients
{

    [TestFixture]
    public class CheckCardsTests
    {
        private const string DefaultCardExpiry = "12/30";

        //Test data
        private class CheckCardsTestSource
        {
            public static IEnumerable SuccessTestCases
            {
                get
                {
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardAddress = new CardAddressModel
                        {
                            Address1 = "Test Street",
                            PostCode = "W40 9AU",
                            Town = "Town"
                        },
                        CardNumber = "348417606737499",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "User10",
                        CV2 = "420",
                        JudoId = "100200300"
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
                            "134567").SetName("CheckCardWithSuccess");
                }
            }

            public static IEnumerable FailureTestCases
            {
                get
                {
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardAddress = new CardAddressModel
                        {
                            Address1 = "Test Street",
                            PostCode = "W40 9AU",
                            Town = "Town"
                        },
                        CardNumber = "348417606737499",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "User10",
                        JudoId = "100200300"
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
                            code : '1',
                            category : '0'
                        }",
                        1).SetName("CheckCardWithoutSuccess");
                }
            }

            public static IEnumerable ValidateSuccessTestCases
            {
                get
                {
                    yield return new TestCaseData(new CheckCardModel
                    {
                        CardAddress = new CardAddressModel
                        {
                            Address1 = "Test Street",
                            PostCode = "W40 9AU",
                            Town = "Town"
                        },
                        CardNumber = "348417606737499",
                        ExpiryDate = DefaultCardExpiry,
                        YourConsumerReference = "User10",
                    },
                        @"{
                        errorMessage : 'Your good to go!',
                        errorType : '20'
                    }",
                            20).SetName("ValidateSuccess");
                }
            }
        }


        [Test, TestCaseSource(typeof(CheckCardsTestSource), nameof(CheckCardsTestSource.SuccessTestCases))]
        public void CheckCardWithSuccess(CheckCardModel checkCard, string responseData, string receiptId)
        {
            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(
                httpClient,
                DotNetLoggerFactory.Create,
                "http://something.com")
            );

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            IResult<ITransactionResult> paymentReceiptResult = null;

            // ReSharper disable CanBeReplacedWithTryCastAndCheckForNull
            paymentReceiptResult = judo.CheckCards.Create(checkCard).Result;
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            Assert.That(paymentReceiptResult.Response.ReceiptId, Is.EqualTo("134567"));
        }

        [Test, TestCaseSource(typeof(CheckCardsTestSource), nameof(CheckCardsTestSource.SuccessTestCases))]
        public void ExtraHeadersAreSent(CheckCardModel payment, string responseData, string receiptId)
        {
            const string EXTRA_HEADER_NAME = "X-Extra-Request-Header";

            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseData) };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Is<HttpRequestMessage>(r => r.Headers.Contains(EXTRA_HEADER_NAME)))
                .Returns(responseTask.Task);

            var client = new Client(new Connection(
                httpClient,
                DotNetLoggerFactory.Create,
                "http://something.com")
            );

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            payment.HttpHeaders.Add(EXTRA_HEADER_NAME, "some random value");

            IResult<ITransactionResult> paymentReceiptResult = judo.CheckCards.Create(payment).Result;

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.False);
            Assert.That(paymentReceiptResult.Response, Is.Not.Null);
            Assert.That(paymentReceiptResult.Response.ReceiptId, Is.EqualTo("134567"));
        }

        [Test, TestCaseSource(typeof(CheckCardsTestSource), nameof(CheckCardsTestSource.FailureTestCases))]
        public void CheckCardWithError(CheckCardModel checkCard, string responseData, JudoApiError errorType)
        {
            var httpClient = Substitute.For<IHttpClient>();
            var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(responseData)
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var responseTask = new TaskCompletionSource<HttpResponseMessage>();
            responseTask.SetResult(response);

            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(responseTask.Task);

            var client = new Client(new Connection(
                httpClient,
                DotNetLoggerFactory.Create,
                "http://something.com")
            );

            var judo = new JudoPayApi(DotNetLoggerFactory.Create, client);

            IResult<ITransactionResult> paymentReceiptResult = null;

            // ReSharper disable CanBeReplacedWithTryCastAndCheckForNull
            paymentReceiptResult = judo.CheckCards.Create(checkCard).Result;
            // ReSharper restore CanBeReplacedWithTryCastAndCheckForNull

            Assert.That(paymentReceiptResult, Is.Not.Null);
            Assert.That(paymentReceiptResult.HasError, Is.True);
            Assert.That(paymentReceiptResult.Response, Is.Null);
            Assert.That(paymentReceiptResult.Error, Is.Not.Null);
            Assert.That((int)errorType, Is.EqualTo(paymentReceiptResult.Error.Code));
        }
    }
}


