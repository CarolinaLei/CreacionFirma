using Microsoft.Maui.Controls;
using System.IO;
using Newtonsoft.Json;

namespace CreacionFirma.Models
{
    public class Persona
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("nombre")]
        public string Nombre { get; set; }

        [JsonProperty("firma")]
        public string FirmaBase64 { get; set; }

        
        [JsonIgnore]
        public ImageSource FirmaImage
        {
            get
            {
                if (string.IsNullOrEmpty(FirmaBase64))
                {
                    System.Diagnostics.Debug.WriteLine($"FirmaBase64 está vacío para {Nombre}");
                    return null;
                }

                try
                {
                    System.Diagnostics.Debug.WriteLine($"Convirtiendo firma para {Nombre}, Length: {FirmaBase64.Length}");
                    var bytes = System.Convert.FromBase64String(FirmaBase64);
                    return ImageSource.FromStream(() => new MemoryStream(bytes));
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al convertir firma para {Nombre}: {ex.Message}");
                    return null;
                }
            }
        }
    }
}

