using System;
using System.Linq;
using Microsoft.Maui.Controls;
using CreacionFirma.Services;
using CreacionFirma.Models;

namespace CreacionFirma.Views
{
    public partial class ListaPage : ContentPage
    {
        private readonly ApiService _api;

        public ListaPage()
        {
            InitializeComponent();
            _api = new ApiService();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarDatos();
        }

        private async void CargarDatos()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== INICIANDO CARGA DE DATOS ===");

                var personas = await _api.Listar();

                System.Diagnostics.Debug.WriteLine($"Total personas cargadas: {personas.Count}");

                foreach (var persona in personas)
                {
                    System.Diagnostics.Debug.WriteLine($"ID: {persona.Id}");
                    System.Diagnostics.Debug.WriteLine($"Nombre: {persona.Nombre}");
                    System.Diagnostics.Debug.WriteLine($"FirmaBase64 Length: {persona.FirmaBase64?.Length ?? 0}");
                    System.Diagnostics.Debug.WriteLine($"FirmaImage: {(persona.FirmaImage != null ? "OK" : "NULL")}");
                    System.Diagnostics.Debug.WriteLine("---");
                }

                lista.ItemsSource = personas;

                System.Diagnostics.Debug.WriteLine("=== DATOS CARGADOS EN LA LISTA ===");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en CargarDatos: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                await DisplayAlert("Error", $"No se pudieron cargar los datos: {ex.Message}", "OK");
            }
        }

        private async void Nuevo_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (Navigation == null)
                {
                    await DisplayAlert("Error", "Navigation es null", "OK");
                    return;
                }

                await Navigation.PushAsync(new FirmaPage());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en Nuevo_Clicked: {ex.Message}");
                await DisplayAlert("Error", $"No se pudo abrir la página: {ex.Message}", "OK");
            }
        }

        private async void Editar_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (sender is Button button && button.CommandParameter is Persona persona)
                {
                    if (Navigation == null)
                    {
                        await DisplayAlert("Error", "Navigation es null", "OK");
                        return;
                    }

                    await Navigation.PushAsync(new EditarPage(persona));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en Editar_Clicked: {ex.Message}");
                await DisplayAlert("Error", $"No se pudo editar: {ex.Message}", "OK");
            }
        }

        private async void Eliminar_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (sender is Button button && button.CommandParameter is Persona persona)
                {
                    bool confirmar = await DisplayAlert(
                        "Confirmar",
                        $"¿Desea eliminar a {persona.Nombre}?",
                        "Sí",
                        "No");

                    if (confirmar)
                    {
                        bool resultado = await _api.Eliminar(persona.Id);
                        if (resultado)
                        {
                            await DisplayAlert("Éxito", "Persona eliminada correctamente", "OK");
                            CargarDatos();
                        }
                        else
                        {
                            await DisplayAlert("Error", "No se pudo eliminar la persona", "OK");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en Eliminar_Clicked: {ex.Message}");
                await DisplayAlert("Error", $"No se pudo eliminar: {ex.Message}", "OK");
            }
        }
    }
}
