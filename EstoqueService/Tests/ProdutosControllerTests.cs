using EstoqueService.Controllers;
using EstoqueService.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Microsoft.EntityFrameworkCore;
using EstoqueService.Data;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace EstoqueService.Tests
{
    public class ProdutosControllerTests
    {
        private ProdutosController GetControllerWithDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<EstoqueDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            var context = new EstoqueDbContext(options);
            return new ProdutosController(context);
        }

        [Fact]
        public async Task PostProduto_DeveAdicionarProduto()
        {
            var controller = GetControllerWithDbContext("AddProduto");
            var produto = new Produto { Nome = "Teste", Preco = 10, Quantidade = 5 };
            var result = await controller.PostProduto(produto);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var retorno = Assert.IsType<Produto>(created.Value);
            Assert.Equal("Teste", retorno.Nome);
        }

        [Fact]
        public async Task GetProdutos_DeveRetornarLista()
        {
            var controller = GetControllerWithDbContext("GetProdutos");
            await controller.PostProduto(new Produto { Nome = "A", Preco = 1, Quantidade = 1 });
            await controller.PostProduto(new Produto { Nome = "B", Preco = 2, Quantidade = 2 });
            var result = await controller.GetProdutos();
            var lista = Assert.IsType<List<Produto>>(result.Value);
            Assert.Equal(2, lista.Count);
        }
    }
}
