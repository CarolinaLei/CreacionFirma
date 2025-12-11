using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using CreacionFirma.Models;

namespace CreacionFirma.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

       
        private string BaseUrl
        {
            get
            {
                return "http://192.168.101.8/api_firmas/";

            }
        }

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<List<Persona>> Listar()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Llamando a: {BaseUrl}/listar.php");

                var response = await _httpClient.GetStringAsync($"{BaseUrl}/listar.php");
                System.Diagnostics.Debug.WriteLine($"Response Listar: {response}");

                // Verificar si la respuesta contiene un error
                if (response.Contains("error"))
                {
                    System.Diagnostics.Debug.WriteLine($"Error en respuesta: {response}");
                    return new List<Persona>();
                }

                var personas = JsonConvert.DeserializeObject<List<Persona>>(response);

                // Asegurarse de que no sea null
                if (personas == null)
                {
                    System.Diagnostics.Debug.WriteLine("La respuesta fue null");
                    return new List<Persona>();
                }

                System.Diagnostics.Debug.WriteLine($"Personas cargadas: {personas.Count}");
                foreach (var p in personas)
                {
                    System.Diagnostics.Debug.WriteLine($"ID: {p.Id}, Nombre: {p.Nombre}, FirmaLength: {p.FirmaBase64?.Length ?? 0}");
                }

                return personas;
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error HTTP al listar: {httpEx.Message}");
                System.Diagnostics.Debug.WriteLine($"¿Está corriendo el servidor? Verifica: {BaseUrl}/listar.php");
                return new List<Persona>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al listar: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return new List<Persona>();
            }
        }

        public async Task<bool> Guardar(string nombre, string firmaBase64)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Guardando: {nombre}");
                System.Diagnostics.Debug.WriteLine($"Firma Base64 length: {firmaBase64?.Length ?? 0}");

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("nombre", nombre),
                    new KeyValuePair<string, string>("firma", firmaBase64)
                });

                var response = await _httpClient.PostAsync($"{BaseUrl}/guardar.php", content);
                var result = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"Response Guardar: {result}");
                System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");

                return result.Trim().Contains("OK");
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error HTTP al guardar: {httpEx.Message}");
                System.Diagnostics.Debug.WriteLine($"¿Está corriendo el servidor? Verifica: {BaseUrl}/guardar.php");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al guardar: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> Editar(int id, string nombre, string firmaBase64)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Editando ID: {id}, Nombre: {nombre}");
                System.Diagnostics.Debug.WriteLine($"Firma Base64 length: {firmaBase64?.Length ?? 0}");

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("id", id.ToString()),
                    new KeyValuePair<string, string>("nombre", nombre),
                    new KeyValuePair<string, string>("firma", firmaBase64)
                });

                var response = await _httpClient.PostAsync($"{BaseUrl}/editar.php", content);
                var result = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"Response Editar: {result}");
                System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");

                return result.Trim().Contains("OK");
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error HTTP al editar: {httpEx.Message}");
                System.Diagnostics.Debug.WriteLine($"¿Está corriendo el servidor? Verifica: {BaseUrl}/editar.php");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al editar: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Eliminando ID: {id}");

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("id", id.ToString())
                });

                var response = await _httpClient.PostAsync($"{BaseUrl}/eliminar.php", content);
                var result = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"Response Eliminar: {result}");
                System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");

                return result.Trim().Contains("OK");
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error HTTP al eliminar: {httpEx.Message}");
                System.Diagnostics.Debug.WriteLine($"¿Está corriendo el servidor? Verifica: {BaseUrl}/eliminar.php");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al eliminar: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        
        public async Task<bool> TestConexion()
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"{BaseUrl}/listar.php");
                System.Diagnostics.Debug.WriteLine($"Test conexión exitoso: {response}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Test conexión falló: {ex.Message}");
                return false;
            }
        }
    }
}