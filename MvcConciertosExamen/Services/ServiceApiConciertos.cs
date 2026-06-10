using MvcConciertosExamen.Models;
using System.Net.Http.Headers;

namespace MvcConciertosExamen.Services
{
    public class ServiceApiConciertos
    {
        private string UrlApi;
        private MediaTypeWithQualityHeaderValue header;

        public ServiceApiConciertos(IConfiguration configuration)
        {
            this.UrlApi = configuration.GetValue<string>("ApiUrls:ApiConciertos");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
        }

        private async Task<T> CallApiAsync<T>(string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.UrlApi);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);

                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    T data = await response.Content.ReadFromJsonAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }

        public async Task<List<CategoriaEvento>> GetCategoriasAsync()
        {
            return await this.CallApiAsync<List<CategoriaEvento>>("api/Concierto/Categorias");
        }

        public async Task<List<Evento>> GetEventosAsync()
        {
            return await this.CallApiAsync<List<Evento>>("api/Concierto/Eventos");
        }

        public async Task<List<Evento>> GetEventosByCategoriaAsync(int idCategoria)
        {
            return await this.CallApiAsync<List<Evento>>($"api/Concierto/EventosPorCategoria/{idCategoria}");
        }
    }
}
