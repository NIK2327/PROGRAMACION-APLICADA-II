using System.ComponentModel.DataAnnotations;
using CronogramaPrestamos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CronogramaPrestamos.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Ingrese el nombre del cliente.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Cliente { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Ingrese el monto del préstamo.")]
        [Range(0.01, 100000000, ErrorMessage = "El monto debe ser mayor a 0.")]
        public decimal? Monto { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Ingrese la tasa de interés.")]
        [Range(0, 100, ErrorMessage = "La tasa debe estar entre 0 y 100.")]
        public decimal? TasaInteres { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Ingrese el número de cuotas.")]
        [Range(1, 360, ErrorMessage = "Las cuotas deben estar entre 1 y 360.")]
        public int? NumeroCuotas { get; set; }

        public List<Cuota> Cronograma { get; set; } = new();

        public decimal TotalCapital => Cronograma.Sum(c => c.CapitalPagado);
        public decimal TotalIntereses => Cronograma.Sum(c => c.Interes);
        public decimal TotalPagar => Cronograma.Sum(c => c.TotalCuota);

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            Cronograma = CalcularCronograma(Monto!.Value, TasaInteres!.Value, NumeroCuotas!.Value);
        }

        // Método francés: cuota fija, interés sobre saldo, tasa mensual.
        private static List<Cuota> CalcularCronograma(decimal monto, decimal tasaPorcentaje, int n)
        {
            var lista = new List<Cuota>();
            decimal i = tasaPorcentaje / 100m;
            decimal cuotaFija;

            if (i == 0)
            {
                cuotaFija = Math.Round(monto / n, 2);
            }
            else
            {
                double r = (double)i;
                cuotaFija = Math.Round((decimal)((double)monto * r / (1 - Math.Pow(1 + r, -n))), 2);
            }

            decimal saldo = monto;
            DateTime inicio = DateTime.Today;

            for (int k = 1; k <= n; k++)
            {
                decimal interes = Math.Round(saldo * i, 2);
                decimal total = cuotaFija;
                decimal capital = total - interes;

                // En la última cuota se ajusta el redondeo para que el saldo cierre en 0
                if (k == n)
                {
                    capital = saldo;
                    total = capital + interes;
                }

                saldo -= capital;

                lista.Add(new Cuota
                {
                    Numero = k,
                    CapitalPagado = capital,
                    Interes = interes,
                    TotalCuota = total,
                    CapitalPendiente = saldo,
                    Fecha = inicio.AddMonths(k)
                });
            }

            return lista;
        }
    }
}
