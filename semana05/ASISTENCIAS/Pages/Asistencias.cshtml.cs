using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASISTENCIAS.Pages
{
    public class AsistenciasModel : PageModel
    {
        public string curso { get; set; } = "Programación Aplicada II";
        public void OnGet()
        {
        }
    }
}
