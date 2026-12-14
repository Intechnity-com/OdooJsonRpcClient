using System;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Product image on Odoo 19 (docker/odoo19) with the JSON API. Common forum problem: the image must be sent
    /// as a base64 string (not bytes) to <c>image_1920</c>; Odoo creates the smaller sizes (<c>image_128</c>...) itself.
    /// </summary>
    public class ProductImageIntegrationTestsJsonApi : RequestTestBase
    {
        // 1x1 PNG
        private const string Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=";

        [Fact]
        public async Task Product_image_can_be_uploaded_and_read()
        {
            var productRepository = new OdooRepository<ProductImageOdooModel>(JsonApiTestConfig);

            var product = OdooDictionaryModel.Create(() => new ProductImageOdooModel
            {
                Name = "Test Product With Image",
                Image1920 = Png
            });
            var productId = await productRepository.CreateAsync(product);

            productId.Succeed.Should().BeTrue(productId.Message);

            try
            {
                var savedProduct = await productRepository.Query().ById(productId.Value).FirstAsync();

                savedProduct.Succeed.Should().BeTrue(savedProduct.Message);

                var image = Convert.FromBase64String(savedProduct.Value.Image1920);
                var thumbnail = Convert.FromBase64String(savedProduct.Value.Image128);

                image.Should().StartWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, "PNG header");
                thumbnail.Should().NotBeEmpty();
            }
            finally
            {
                await productRepository.DeleteAsync(productId.Value);
            }
        }

        [Fact]
        public async Task Product_image_can_be_removed()
        {
            var productRepository = new OdooRepository<ProductImageOdooModel>(JsonApiTestConfig);

            var product = OdooDictionaryModel.Create(() => new ProductImageOdooModel
            {
                Name = "Test Product Without Image",
                Image1920 = Png
            });
            var productId = await productRepository.CreateAsync(product);

            productId.Succeed.Should().BeTrue(productId.Message);

            try
            {
                var noImage = OdooDictionaryModel.Create(() => new ProductImageOdooModel { Image1920 = null });
                var update = await productRepository.UpdateAsync(noImage, productId.Value);

                update.Succeed.Should().BeTrue(update.Message);

                var savedProduct = await productRepository.Query().ById(productId.Value).FirstAsync();

                savedProduct.Succeed.Should().BeTrue(savedProduct.Message);

                savedProduct.Value.Image1920.Should().BeNull();
                savedProduct.Value.Image128.Should().BeNull();
            }
            finally
            {
                await productRepository.DeleteAsync(productId.Value);
            }
        }
    }

    [OdooTable("product.template")]
    public class ProductImageOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        /// <summary>Base64 image; Odoo resizes it to max 1920 px.</summary>
        [OdooProperty("image_1920")]
        public string Image1920 { get; set; }

        /// <summary>Base64 thumbnail created by Odoo.</summary>
        [OdooProperty("image_128")]
        public string Image128 { get; set; }
    }
}
