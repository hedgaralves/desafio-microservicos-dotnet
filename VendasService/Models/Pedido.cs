using System.ComponentModel.DataAnnotations;

namespace VendasService.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime Data { get; set; } = DateTime.UtcNow;
        [Required]
        public string Cliente { get; set; } = string.Empty;
        public List<ItemPedido> Itens { get; set; } = new();
        public string Status { get; set; } = "Pendente";
    }

    public class ItemPedido
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int ProdutoId { get; set; }
        [Required]
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
