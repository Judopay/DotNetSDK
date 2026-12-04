using System;
using System.Linq;
using JudoPayDotNet.Models;
using NUnit.Framework;

namespace JudoPayDotNetIntegrationTests
{
    [TestFixture]
    public class TransactionTest : IntegrationTestsBase
    {
        [Test]
        public void GetTransaction()
        {
            var paymentWithCard = GetCardPaymentModel("432438862");

            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            var transaction = JudoPayApiBase.Transactions.Get(response.Response.ReceiptId).Result;

            Assert.That(transaction, Is.Not.Null);
            Assert.That(transaction.HasError, Is.False);
            Assert.That(transaction.Response.Result, Is.EqualTo("Success"));
            Assert.That(transaction.Response.ReceiptId, Is.EqualTo(response.Response.ReceiptId));

            var receipt = transaction.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);
            Assert.That(receipt.Acquirer, Is.Not.Null);
            Assert.That(receipt.AuthCode, Does.Match("\\d{6}"), $"AuthCode on receipt not in correct format xxxxxx. Was {receipt.AuthCode}");
        }

        [Test]
        // For JR-4723
        public void GetTransactionFromWebPayment()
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

            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            // When receiptId of payment is retrieved
            var transaction = JudoPayApiBase.Transactions.Get(response.Response.ReceiptId).Result;

            Assert.That(transaction, Is.Not.Null);
            Assert.That(transaction.HasError, Is.False);
            Assert.That(transaction.Response.Result, Is.EqualTo("Success"));
            Assert.That(transaction.Response.ReceiptId, Is.EqualTo(response.Response.ReceiptId));

            var receipt = transaction.Response as PaymentReceiptModel;
            Assert.That(receipt, Is.Not.Null);

            // Then original WebPaymentReference is shown
            Assert.That(receipt.WebPaymentReference, Is.EqualTo(webPaymentReference));
            // And AuthCode and Acquirer are also set
            Assert.That(receipt.AuthCode, Does.Match("\\d{6}"), $"AuthCode on receipt not in correct format xxxxxx. Was {receipt.AuthCode}");
            Assert.That(receipt.Acquirer, Is.Not.Null);

        }

        [Test]
        public void GetTransactionAfterPreAuthAndTwoCollections()
        {
            var paymentWithCard = GetCardPaymentModel();

            var response = JudoPayApiBase.PreAuths.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));

            var collection = new CollectionModel()
            {
                Amount = 5,
                ReceiptId = response.Response.ReceiptId
            };
            var collection2 = new CollectionModel()
            {
                Amount = 5,
                ReceiptId = response.Response.ReceiptId
            };
            var collectionResult = JudoPayApiBase.Collections.Create(collection).Result;
            collectionResult = JudoPayApiBase.Collections.Create(collection2).Result;

            var transaction = JudoPayApiBase.Transactions.Get(response.Response.ReceiptId).Result;

            var payment = transaction.Response as PaymentReceiptModel;

            Assert.That(transaction, Is.Not.Null);
            Assert.That(transaction.HasError, Is.False);
            Assert.That(transaction.Response.Result, Is.EqualTo("Success"));
            Assert.That(transaction.Response.ReceiptId, Is.EqualTo(response.Response.ReceiptId));
            Assert.That(payment.AmountCollected, Is.EqualTo(10));
        }


        [Test]
        public void GetAllTransaction()
        {
            var paymentWithCard = GetCardPaymentModel("66666666");

            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));
            System.Threading.Thread.Sleep(10000);
            var transaction = JudoPayApiBase.Transactions.Get().Result;

            Assert.That(transaction, Is.Not.Null);
            Assert.That(transaction.HasError, Is.False);
            Assert.That(transaction.Response.Results, Is.Not.Null);
            Assert.That(transaction.Response.Results.Any(t => t.ReceiptId == response.Response.ReceiptId), Is.True);
        }

        [Test]
        public void GetPaymentTransactions()
        {
            var paymentWithCard = GetCardPaymentModel("432438862");

            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));
            System.Threading.Thread.Sleep(10000);
            var transaction = JudoPayApiBase.Transactions.Get(TransactionType.PAYMENT).Result;

            Assert.That(transaction, Is.Not.Null);
            Assert.That(transaction.HasError, Is.False);
            Assert.That(transaction.Response.Results, Is.Not.Null);
            Assert.That(transaction.Response.Results.First().Result, Is.EqualTo("Success"));
            Assert.That(transaction.Response.Results.Any(t => t.ReceiptId == response.Response.ReceiptId), Is.True);
        }

        [Test]
        public void GetTransactionWithPaymentReference()
        {
            var paymentWithCard = GetCardPaymentModel();
            var merchantPaymentRef = Guid.NewGuid().ToString();
            paymentWithCard.YourPaymentReference = merchantPaymentRef;

            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));
            System.Threading.Thread.Sleep(10000);
            var transaction = JudoPayApiBase.Transactions.Get(yourPaymentReference: merchantPaymentRef).Result;

            Assert.That(transaction, Is.Not.Null);
            Assert.That(transaction.HasError, Is.False);
            Assert.That(transaction.Response.Results, Is.Not.Null);
            Assert.That(transaction.Response.Results.Count(), Is.EqualTo(1));
            Assert.That(transaction.Response.Results.First().YourPaymentReference, Is.EqualTo(merchantPaymentRef));
        }

        [Test]
        public void GetTransactionWithConsumerReference()
        {
            var merchantConsumerRef = Guid.NewGuid().ToString();
            var paymentWithCard = GetCardPaymentModel(merchantConsumerRef);

            var response = JudoPayApiBase.Payments.Create(paymentWithCard).Result;

            Assert.That(response, Is.Not.Null);
            Assert.That(response.HasError, Is.False);
            Assert.That(response.Response.Result, Is.EqualTo("Success"));
            System.Threading.Thread.Sleep(10000);
            var transaction = JudoPayApiBase.Transactions.Get(yourConsumerReference: merchantConsumerRef).Result;

            Assert.That(transaction, Is.Not.Null);
            Assert.That(transaction.HasError, Is.False);
            Assert.That(transaction.Response.Results, Is.Not.Null);
            Assert.That(transaction.Response.Results.Count(), Is.EqualTo(1));
            Assert.That(transaction.Response.Results.First().Consumer.YourConsumerReference, Is.EqualTo(merchantConsumerRef));
        }

        [Test]
        public void GetTransactionWithFromDateInFuture()
        {
            var fromString = DateTimeOffset.Now.AddDays(1).ToString("dd/MM/yyyy");

            System.Threading.Thread.Sleep(1000);
            var transactionList = JudoPayApiBase.Transactions.Get(from: fromString).Result;

            Assert.That(transactionList, Is.Not.Null);
            Assert.That(transactionList.HasError, Is.False);
            Assert.That(transactionList.Response.Results, Is.Empty);
        }
    }
}
