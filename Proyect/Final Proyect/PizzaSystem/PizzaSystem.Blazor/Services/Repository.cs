using System.Net.Http.Json;

namespace PizzaSystem.Blazor.Services
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly HttpClient _httpClient;

        public Repository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Obtener todos
        public async Task<List<T>?> GetAllAsync(string endpoint)
        {
            var response = await _httpClient.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<T>>();
            }
            return null;
        }

        // Insertar
        public async Task<bool> InsertAsync(string endpoint, T item)
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, item);
            return response.IsSuccessStatusCode;
        }

        // Actualizar
        public async Task<bool> UpdateAsync(string endpoint, int id, T item)
        {
            var response = await _httpClient.PutAsJsonAsync($"{endpoint}/{id}", item);
            return response.IsSuccessStatusCode;
        }

        // Eliminar
        public async Task<bool> DeleteAsync(string endpoint, int id)
        {
            var response = await _httpClient.DeleteAsync($"{endpoint}/{id}");
            return response.IsSuccessStatusCode;
        }

        public Task<T?> GetByIdAsync(string endpoint, int id)
        {
            throw new NotImplementedException();
        }
    }
}
