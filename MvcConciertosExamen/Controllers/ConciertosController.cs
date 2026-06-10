using Microsoft.AspNetCore.Mvc;
using MvcConciertosExamen.Models;
using MvcConciertosExamen.Services;

namespace MvcConciertosExamen.Controllers
{
    public class ConciertosController : Controller
    {
        private ServiceApiConciertos service;
        private string urlBucket;

        public ConciertosController(ServiceApiConciertos service, IConfiguration configuration)
        {
            this.service = service;
            this.urlBucket = configuration.GetValue<string>("ApiUrls:BucketS3");
        }

        public async Task<IActionResult> Index(int? idcategoria)
        {
            // Pasamos la URL del bucket y las categorías a la vista mediante ViewBag
            ViewBag.UrlBucket = this.urlBucket;
            ViewBag.Categorias = await this.service.GetCategoriasAsync();

            List<Evento> eventos;
            if (idcategoria != null)
            {
                eventos = await this.service.GetEventosByCategoriaAsync(idcategoria.Value);
            }
            else
            {
                eventos = await this.service.GetEventosAsync();
            }

            return View(eventos);
        }
    }
}
