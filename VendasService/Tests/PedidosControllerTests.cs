using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using VendasService.Controllers;
using VendasService.Data;
using VendasService.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace VendasService.Tests
{
    public class PedidosControllerTests
    {
        private PedidosController GetControllerWithDb(out VendasDbContext context, string dbName)
        {
            var options = new DbContextOptionsBuilder<VendasDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            context = new VendasDbContext(options);
            return new PedidosController(context);
        }

        [Fact]
        public async Task GetPedidos_ReturnsAllPedidos()
        {
            // Arrange
            var controller = GetControllerWithDb(out var context, nameof(GetPedidos_ReturnsAllPedidos));
            context.Pedidos.Add(new Pedido { Cliente = "Cliente1", Status = "Pendente", Itens = new List<ItemPedido>() });
            context.Pedidos.Add(new Pedido { Cliente = "Cliente2", Status = "Pendente", Itens = new List<ItemPedido>() });
            await context.SaveChangesAsync();

            // Act
            var result = await controller.GetPedidos();

            // Assert
            var pedidos = Assert.IsType<List<Pedido>>(result.Value);
            Assert.Equal(2, pedidos.Count);
        }

        [Fact]
        public async Task PostPedido_CreatesPedido()
        {
            // Arrange
            var controller = GetControllerWithDb(out var context, nameof(PostPedido_CreatesPedido));
            var pedido = new Pedido
            {
                Cliente = "Cliente Teste",
                Itens = new List<ItemPedido> { new ItemPedido { ProdutoId = 1, Quantidade = 2 } }
            };

            // Act
            var result = await controller.PostPedido(pedido);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var pedidoCriado = Assert.IsType<Pedido>(created.Value);
            Assert.Equal("Cliente Teste", pedidoCriado.Cliente);
            Assert.Equal("Pendente", pedidoCriado.Status);
        }
    }
}
