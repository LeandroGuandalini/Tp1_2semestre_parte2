using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using a2.Models;
using System;

namespace a2.Pages
{
    public class AddEventModel : PageModel
    {
        public static Action<Event> OnEventCreated;

        [BindProperty]
        public Event NovoEvento { get; set; }

        public bool Enviado { get; set; }

        public void OnGet()
        {
            OnEventCreated += LogEvento;
        }

        public void OnPost()
        {
            Enviado = true;
            OnEventCreated?.Invoke(NovoEvento);
        }

        private void LogEvento(Event e)
        {
            Console.WriteLine(
                $"Evento criado: {e.Titulo} | {e.Data.ToShortDateString()} | {e.Local}"
            );
        }
    }
}
