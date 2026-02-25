using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class AddProductModel : PageModel
{
    [BindProperty]
    public string Nome { get; set; }

    [BindProperty]
    public double Preco { get; set; }

    public bool Enviado { get; set; }

    public void OnPost()
    {
        Enviado = true;
    }
}
