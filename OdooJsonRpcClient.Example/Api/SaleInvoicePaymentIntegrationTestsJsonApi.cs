using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Flows most asked about on Odoo forum / Stack Overflow, on Odoo 19 (docker/odoo19) with the JSON API:
    /// invoice from a sale order and invoice payment. Both use wizards opened with <c>active_model</c> / <c>active_ids</c> in context.
    /// </summary>
    public class SaleInvoicePaymentIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Invoice_can_be_created_from_sale_order_with_wizard()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);
            var productRepository = new OdooRepository<IntegrationServiceProductOdooModel>(JsonApiTestConfig);
            var orderRepository = new OdooRepository<IntegrationSaleOrderOdooModel>(JsonApiTestConfig);
            var wizardRepository = new OdooRepository<IntegrationAdvancePaymentWizardOdooModel>(JsonApiTestConfig);
            var invoiceRepository = new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig);

            var partner = await partnerRepository.Query().Where(x => x.Name == "Test Partner PL").FirstAsync();

            partner.Succeed.Should().BeTrue(partner.Message);

            // invoiced from ordered quantity (since Odoo 18 goods are invoiced after delivery by default)
            var product = OdooDictionaryModel.Create(() => new IntegrationServiceProductOdooModel
            {
                Name = "Test Invoiced Service",
                Type = "service",
                InvoicePolicy = "order"
            });
            var productId = await productRepository.CreateAsync(product);

            productId.Succeed.Should().BeTrue(productId.Message);

            var line = OdooDictionaryModel.Create(() => new IntegrationSaleOrderLineOdooModel
            {
                ProductId = productId.Value,
                Quantity = 2,
                PriceUnit = 50
            });
            var order = OdooDictionaryModel.Create(() => new IntegrationSaleOrderOdooModel
            {
                PartnerId = partner.Value.Id
            }).Add(x => x.OrderLineIds, OdooCommand.Create(line));
            var orderId = await orderRepository.CreateAsync(order);

            orderId.Succeed.Should().BeTrue(orderId.Message);

            long[] invoiceIds = null;
            try
            {
                var confirm = await orderRepository.ActionAsync<object>("action_confirm", orderId.Value);

                confirm.Succeed.Should().BeTrue(confirm.Message);

                var wizardContext = new OdooContext
                {
                    ["active_model"] = "sale.order",
                    ["active_ids"] = new[] { orderId.Value },
                    ["active_id"] = orderId.Value
                };
                var wizard = OdooDictionaryModel.Create(() => new IntegrationAdvancePaymentWizardOdooModel
                {
                    AdvancePaymentMethod = "delivered"
                });
                var wizardId = await wizardRepository.CreateAsync(wizard, wizardContext);

                wizardId.Succeed.Should().BeTrue(wizardId.Message);

                var createInvoices = await wizardRepository.ActionAsync<object>("create_invoices", wizardId.Value, wizardContext);

                createInvoices.Succeed.Should().BeTrue(createInvoices.Message);

                var savedOrder = await orderRepository.Query().ById(orderId.Value).FirstAsync();

                savedOrder.Succeed.Should().BeTrue(savedOrder.Message);

                invoiceIds = savedOrder.Value.InvoiceIds;
                var invoices = await invoiceRepository.Query()
                    .Where(x => invoiceIds.Contains(x.Id))
                    .Select(x => new { x.State, x.MoveType, x.AmountTotal })
                    .ToListAsync();

                invoices.Succeed.Should().BeTrue(invoices.Message);

                var invoice = invoices.Value.Single();

                invoice.State.Should().Be("draft");
                invoice.MoveType.Should().Be("out_invoice");
                invoice.AmountTotal.Should().Be(savedOrder.Value.AmountTotal);
            }
            finally
            {
                if (invoiceIds?.Length > 0)
                    await invoiceRepository.DeleteRangeAsync(invoiceIds.Select(id => new IntegrationInvoiceOdooModel { Id = id }).ToArray());
                await orderRepository.ActionAsync<object>("action_cancel", orderId.Value);
                await orderRepository.DeleteAsync(orderId.Value);
                await productRepository.DeleteAsync(productId.Value);
            }
        }

        [Fact]
        public async Task Invoice_can_be_paid_with_register_payment_wizard()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);
            var invoiceRepository = new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig);
            var wizardRepository = new OdooRepository<IntegrationPaymentRegisterOdooModel>(JsonApiTestConfig);
            var paymentRepository = new OdooRepository<IntegrationPaymentOdooModel>(JsonApiTestConfig);

            var partner = await partnerRepository.Query().Where(x => x.Name == "Test Partner PL").FirstAsync();

            partner.Succeed.Should().BeTrue(partner.Message);

            var line = OdooDictionaryModel.Create(() => new IntegrationMoveLineOdooModel
            {
                Name = "Paid line",
                Quantity = 1,
                PriceUnit = 25
            });
            var invoice = OdooDictionaryModel.Create(() => new IntegrationInvoiceOdooModel
            {
                MoveType = "out_invoice",
                PartnerId = partner.Value.Id
            }).Add(x => x.InvoiceLineIds, OdooCommand.Create(line));
            var invoiceId = await invoiceRepository.CreateAsync(invoice);

            invoiceId.Succeed.Should().BeTrue(invoiceId.Message);

            long? paymentId = null;
            try
            {
                var post = await invoiceRepository.ActionAsync<object>("action_post", invoiceId.Value);

                post.Succeed.Should().BeTrue(post.Message);

                var wizardContext = new OdooContext
                {
                    ["active_model"] = "account.move",
                    ["active_ids"] = new[] { invoiceId.Value }
                };
                // amount and journal are filled by Odoo from the invoices in context
                var wizard = new OdooDictionaryModel();
                var wizardId = await wizardRepository.CreateAsync(wizard, wizardContext);

                wizardId.Succeed.Should().BeTrue(wizardId.Message);

                var pay = await wizardRepository.ActionAsync<object>("action_create_payments", wizardId.Value, wizardContext);

                pay.Succeed.Should().BeTrue(pay.Message);

                // the wizard returns the action opening the created payment
                var action = (Dictionary<string, object>)pay.Value;
                paymentId = Convert.ToInt64(action["res_id"]);

                var payment = await paymentRepository.Query().ById(paymentId.Value).FirstAsync();
                var paidInvoice = await invoiceRepository.Query().ById(invoiceId.Value).FirstAsync();

                payment.Succeed.Should().BeTrue(payment.Message);
                paidInvoice.Succeed.Should().BeTrue(paidInvoice.Message);

                payment.Value.Amount.Should().Be(25);
                payment.Value.PartnerId.Should().Be(partner.Value.Id);
                paidInvoice.Value.PaymentState.Should().BeOneOf("paid", "in_payment");
                paidInvoice.Value.AmountResidual.Should().Be(0);
            }
            finally
            {
                if (paymentId != null)
                {
                    await paymentRepository.ActionAsync<object>("action_draft", paymentId.Value);
                    await paymentRepository.DeleteAsync(paymentId.Value);
                }
                await invoiceRepository.ActionAsync<object>("button_draft", invoiceId.Value);
                await invoiceRepository.DeleteAsync(invoiceId.Value);
            }
        }
    }
}
