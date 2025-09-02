
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ApiGateway.Tests
{
    public class ProxyControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

    public ProxyControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetProdutos_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/proxy/produtos");
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetPedidos_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/proxy/pedidos");
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task PostProduto_ReturnsUnauthorizedOrSuccess()
        {
            var content = new StringContent("{}", Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/proxy/produtos", content);
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task PostPedido_ReturnsUnauthorizedOrSuccess()
        {
            var content = new StringContent("{}", Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/proxy/pedidos", content);
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Unauthorized);
        }
    }
}
