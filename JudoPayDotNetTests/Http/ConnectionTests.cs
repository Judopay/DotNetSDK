using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using JudoPayDotNet.Errors;
using JudoPayDotNet.Http;
using JudoPayDotNet.Logging;
using NSubstitute;
using NUnit.Framework;

namespace JudoPayDotNetTests.Http
{
    [TestFixture]
    public class ConnectionTests
    {
        [Test]
        public void HandleAn400()
        {
            var response = new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent("errorMessage") };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var httpClient = Substitute.For<IHttpClient>();
            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(Task.FromResult(response));
            var connection = new Connection(httpClient, DotNetLoggerFactory.Create, "http://test.com");
            var generatedException = false;

            try
            {
                connection.Send<string>(HttpMethod.Get, "/thisIsATest").Wait();
            }
            catch (AggregateException e)
            {
                var aggregatedException = e.Flatten();
                Assert.That(aggregatedException.InnerExceptions.Count, Is.EqualTo(1));
                var httpError = aggregatedException.InnerExceptions.FirstOrDefault();
                Assert.That(httpError, Is.InstanceOf<HttpError>());
                // ReSharper disable once PossibleNullReferenceException
                Assert.That(httpError.Message, Is.EqualTo("Status Code : BadRequest, with content: errorMessage"));
                generatedException = true;
            }

            if (!generatedException)
            {
                Assert.Fail("Send should have thrown an HttpError exception");
            }
        }

        [Test]
        public void HandleAnResponseWithDifferentContentType()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("errorMessage") };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/text");
            var httpClient = Substitute.For<IHttpClient>();
            httpClient.SendAsync(Arg.Any<HttpRequestMessage>()).Returns(Task.FromResult(response));
            var connection = new Connection(httpClient, DotNetLoggerFactory.Create, "http://test.com");
            var generatedException = false;

            try
            {
                connection.Send<string>(HttpMethod.Get, "/thisIsATest").Wait();
            }
            catch (AggregateException e)
            {
                var aggregatedException = e.Flatten();
                Assert.That(aggregatedException.InnerExceptions.Count, Is.EqualTo(1));
                var badResponseError = aggregatedException.InnerExceptions.FirstOrDefault();
                Assert.That(badResponseError, Is.InstanceOf<BadResponseError>());
                Assert.That(badResponseError, Is.Not.Null);
                Assert.That(badResponseError.Message, Is.EqualTo("Response format isn't valid it should have been application/json but was application/text"));
                generatedException = true;
            }

            if (!generatedException)
            {
                Assert.Fail("Send should have thrown an HttpError exception");
            }
        }

        [Test]
        public void HandleConnectionError()
        {
            var httpClient = Substitute.For<IHttpClient>();
            httpClient.When(x => x.SendAsync(Arg.Any<HttpRequestMessage>()))
                .Do(callInfo => { throw new HttpRequestException("A problem reaching destination", new Exception("Unreachable host")); });
            var connection = new Connection(httpClient, DotNetLoggerFactory.Create, "http://test.com");
            var generatedException = false;

            try
            {
                connection.Send<string>(HttpMethod.Get, "/thisIsATest").Wait();
            }
            catch (AggregateException e)
            {
                var aggregatedException = e.Flatten();
                Assert.That(aggregatedException.InnerExceptions.Count, Is.EqualTo(1));
                var connectionError = aggregatedException.InnerExceptions.FirstOrDefault();
                Assert.That(connectionError, Is.InstanceOf<ConnectionError>());
                Assert.That(connectionError, Is.Not.Null);
                Assert.That(connectionError.Message, Is.EqualTo("Unreachable host"));
                generatedException = true;
            }

            if (!generatedException)
            {
                Assert.Fail("Send should have thrown an HttpError exception");
            }
        }
    }
}
