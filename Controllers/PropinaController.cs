using Microsoft.AspNetCore.Mvc;
using CalculadoraPropinas.Models;

namespace CalculadoraPropinas.Controllers
{
    public class PropinaController : Controller
    {
        // GET: /Propina/Index
        public IActionResult Index()
        {
            return View(new PropinaViewModel());
        }

        // POST: /Propina/Calcular
        [HttpPost]
        public IActionResult Calcular(PropinaViewModel model)
        {
            // Calcular la propina
            model.MontoPropina = model.MontoCuenta * model.PorcentajePropina / 100;

            // Calcular el total a pagar
            model.TotalPagar = model.MontoCuenta + model.MontoPropina;

            return View("Index", model);
        }
    }
}