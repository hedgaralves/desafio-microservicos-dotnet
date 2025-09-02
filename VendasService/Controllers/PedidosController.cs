
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendasService.Data;
using VendasService.Models;
using Infra.Messaging;
using System.Text.Json;

using Microsoft.AspNetCore.Authorization;

namespace VendasService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly VendasDbContext _context;
        private readonly RabbitMqPublisher _publisher;
        public PedidosController(VendasDbContext context)
        {
            _context = context;
            _publisher = new RabbitMqPublisher("localhost", "venda-realizada");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            return await _context.Pedidos.Include(p => p.Itens).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _context.Pedidos.Include(p => p.Itens).FirstOrDefaultAsync(p => p.Id == id);
            if (pedido == null) return NotFound();
            return pedido;
        }

        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
        {
            pedido.Status = "Pendente";
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            // Notifica o estoque para cada item do pedido
            foreach (var item in pedido.Itens)
            {
                var msg = JsonSerializer.Serialize(new { ProdutoId = item.ProdutoId, Quantidade = item.Quantidade });
                _publisher.Publish(msg);
            }

            return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedido);
        }
    }
}
