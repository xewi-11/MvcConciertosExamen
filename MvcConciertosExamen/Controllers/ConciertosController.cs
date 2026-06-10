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

        [HttpPost]
        public async Task<IActionResult> PreguntarIa([FromBody] PreguntaModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Pregunta))
            {
                return BadRequest("La pregunta es obligatoria.");
            }

            try
            {
                using (var httpClient = new HttpClient())
                {
                    var endpointUrl = "https://ab80ukxrk1.execute-api.us-east-1.amazonaws.com/preguntar";

                    // Serializamos manualmente para asegurar que envía "Pregunta" con mayúscula,
                    // ya que 'PostAsJsonAsync' por defecto convierte las propiedades a camelCase (pregunta).
                    var jsonPayload = System.Text.Json.JsonSerializer.Serialize(new { Pregunta = model.Pregunta });
                    var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(endpointUrl, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorBody = await response.Content.ReadAsStringAsync();
                        return StatusCode((int)response.StatusCode, $"Error en la respuesta del servidor de IA: {errorBody}");
                    }

                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }
    }

    public class PreguntaModel
    {
        public string Pregunta { get; set; }
    }
}
