using GestionExpedientes.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GestionExpedientes.Controllers
{
    //controlador de la pagina principal
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        // la pagina de error si algo sale mal
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}