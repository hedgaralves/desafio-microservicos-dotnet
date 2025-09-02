using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    [ApiController]
    [Route("api/proxy")]
    public class ProxyController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public ProxyController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("produtos")]
        [Authorize]
        public async Task<IActionResult> GetProdutos()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5001/api/produtos");
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, "application/json");
        }

        [HttpPost("produtos")]
        [Authorize]
        public async Task<IActionResult> PostProduto([FromBody] object body)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(body.ToString() ?? "", System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5001/api/produtos", content);
            var respContent = await response.Content.ReadAsStringAsync();
            return Content(respContent, "application/json");
        }

        [HttpPut("produtos/{id}")]
        [Authorize]
        public async Task<IActionResult> PutProduto(int id, [FromBody] object body)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(body.ToString() ?? "", System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"http://localhost:5001/api/produtos/{id}", content);
            var respContent = await response.Content.ReadAsStringAsync();
            return Content(respContent, "application/json");
        }

        [HttpDelete("produtos/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteProduto(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"http://localhost:5001/api/produtos/{id}");
            var respContent = await response.Content.ReadAsStringAsync();
            return Content(respContent, "application/json");
        }

        [HttpGet("pedidos")]
        [Authorize]
        public async Task<IActionResult> GetPedidos()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("http://localhost:5002/api/pedidos");
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, "application/json");
        }

        [HttpPost("pedidos")]
        [Authorize]
        public async Task<IActionResult> PostPedido([FromBody] object body)
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(body.ToString() ?? "", System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://localhost:5002/api/pedidos", content);
            var respContent = await response.Content.ReadAsStringAsync();
            return Content(respContent, "application/json");
        }
    }
}
