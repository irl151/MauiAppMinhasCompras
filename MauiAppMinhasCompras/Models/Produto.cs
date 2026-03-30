using SQLite;

namespace MauiAppMinhasCompras.Models
{
    public class Produto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Descricao { get; set; }
        public double Quantidade { get; set; }
        public double Preco { get; set; }

        // Propriedade que calcula o total automaticamente para o seu Grid e para a Soma
        public double Total => Quantidade * Preco;
    }
}