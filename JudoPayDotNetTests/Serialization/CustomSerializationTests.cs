using JudoPayDotNet.Errors;
using JudoPayDotNet.Models.CustomDeserializers;
using Newtonsoft.Json;
using NUnit.Framework;

namespace JudoPayDotNetTests.Serialization
{
    [TestFixture]
    public class CustomSerializationTests
    {
        private const string TestRequestId = "9b1a0c47931bc858a7701541c468f986";

        [Test]
        public void DeSerializeApiVersion6ModelError()
        {
            const string errorMessage = "Unable to process transaction. Card authentication failed with 3DS Server.";
            const int errorCode = 165;
            const int errorCategory = 4;

            const string fieldErrorFieldName = "PostCode";
            const string fieldErrorMessage = "Please supply the postcode";
            const int fieldErrorCode = 50;
            var serializedMessage = @"
                        {
                            message : '" + errorMessage + @"',
                            code : " + errorCode + @",
                            category : " + errorCategory + @",
                            details : [{
                                            fieldName : '" + fieldErrorFieldName + @"',
                                            message : '" + fieldErrorMessage + @"',
                                            code : " + fieldErrorCode + @",
                                          }],
                            requestId : '" + TestRequestId + @"'
                        }";

            var settings = new JsonSerializerSettings();
            settings.Converters.Add(new JudoApiErrorModelConverter());

            var errorModel = JsonConvert.DeserializeObject<ModelError>(serializedMessage, settings);

            Assert.That(errorModel, Is.Not.Null);
            Assert.That(errorModel.Message, Is.EqualTo(errorMessage));
            Assert.That(errorModel.Code, Is.EqualTo(errorCode));
            Assert.That(errorModel.Category, Is.EqualTo(errorCategory.ToString()));
            Assert.That(errorModel.RequestId, Is.EqualTo(TestRequestId));
            var fieldErrors = errorModel.ModelErrors;
            Assert.That(fieldErrors, Is.Not.Null);
            Assert.That(fieldErrors.Count, Is.EqualTo(1));
            var fieldError = errorModel.ModelErrors[0];
            Assert.That(fieldError, Is.Not.Null);
            Assert.That(fieldError.Code, Is.EqualTo(fieldErrorCode));
            Assert.That(fieldError.FieldName, Is.EqualTo(fieldErrorFieldName));
            Assert.That(fieldError.Message, Is.EqualTo(fieldErrorMessage));
        }

        [Test]
        public void DeSerializeApiVersion6ModelErrorWithoutFieldErrorList()
        {
            const string errorMessage = "Unable to process transaction. Card authentication failed with 3DS Server.";
            const int errorCode = 165;
            const int errorCategory = 4;
            var serializedMessage = @"
                        {
                            message : '" + errorMessage + @"',
                            code : " + errorCode + @",
                            category : " + errorCategory + @",
                            requestId : '" + TestRequestId + @"'
                        }";

            var settings = new JsonSerializerSettings();
            settings.Converters.Add(new JudoApiErrorModelConverter());

            var errorModel = JsonConvert.DeserializeObject<ModelError>(serializedMessage, settings);

            Assert.That(errorModel, Is.Not.Null);
            Assert.That(errorModel.Message, Is.EqualTo(errorMessage));
            Assert.That(errorModel.Code, Is.EqualTo(errorCode));
            Assert.That(errorModel.Category, Is.EqualTo(errorCategory.ToString()));
            Assert.That(errorModel.RequestId, Is.EqualTo(TestRequestId));
        }

        [Test]
        public void DeSerializeUnexpectedError()
        {
            var serializedMessage = @"
                        {
                            unexpectedAttribute : 'unexpectedValue'
                        }";

            var settings = new JsonSerializerSettings();
            settings.Converters.Add(new JudoApiErrorModelConverter());

            var errorModel = JsonConvert.DeserializeObject<ModelError>(serializedMessage, settings);

            Assert.That(errorModel, Is.Not.Null);
            Assert.That(errorModel.Message, Is.EqualTo("Unknown Return type"));
            Assert.That(errorModel.Code, Is.EqualTo(0));
        }
    }
}