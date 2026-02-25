using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    public List<Produto> Produtos { get; set; }

    public void OnGet()
    {
        Produtos = new List<Produto>
        {
            new Produto { Nome = "Teclado", Preco = 120 },
            new Produto { Nome = "Mouse", Preco = 80 },
            new Produto { Nome = "Monitor", Preco = 950 }
        };
    }
}

public class Produto
{
    public string Nome { get; set; }
    public double Preco { get; set; }
}
