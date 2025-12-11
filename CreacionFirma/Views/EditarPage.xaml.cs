
using CreacionFirma.Models;
using CreacionFirma.Services;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;


namespace CreacionFirma.Views
{
    public partial class EditarPage : ContentPage
    {
        private readonly Persona _persona;
        private readonly List<SKPoint> _puntos;
        private readonly ApiService _api;

        public EditarPage(Persona persona)
        {
            InitializeComponent();

            _persona = persona;
            _puntos = new List<SKPoint>();
            _api = new ApiService();

            
            txtNombre.Text = _persona.Nombre;
            CargarFirmaDesdeBase64(_persona.FirmaBase64);
        }

        private void CargarFirmaDesdeBase64(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                return;

            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64);
                using var stream = new MemoryStream(imageBytes);
                using var bitmap = SKBitmap.Decode(stream);

                if (bitmap == null)
                    return;

               
                float scaleX = 300f / bitmap.Width;
                float scaleY = 250f / bitmap.Height;

                for (int y = 0; y < bitmap.Height; y += 2) 
                {
                    for (int x = 0; x < bitmap.Width; x += 2)
                    {
                        var pixel = bitmap.GetPixel(x, y);
                       
                        if (pixel.Red < 128 && pixel.Green < 128 && pixel.Blue < 128)
                        {
                            _puntos.Add(new SKPoint(x * scaleX, y * scaleY));
                        }
                    }
                }

                canvasEditar.InvalidateSurface();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar firma: {ex.Message}");
            }
        }

        private void OnTouch(object sender, SKTouchEventArgs e)
        {
            switch (e.ActionType)
            {
                case SKTouchAction.Pressed:
                case SKTouchAction.Moved:
                    _puntos.Add(e.Location);
                    canvasEditar.InvalidateSurface();
                    break;
            }
            e.Handled = true;
        }

        private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
        {
            var surface = e.Surface;
            var canvas = surface.Canvas;

            canvas.Clear(SKColors.White);

            if (_puntos.Count < 2)
                return;

            using var paint = new SKPaint
            {
                Color = SKColors.Black,
                StrokeWidth = 4,
                IsStroke = true,
                StrokeCap = SKStrokeCap.Round,
                StrokeJoin = SKStrokeJoin.Round,
                IsAntialias = true
            };

            for (int i = 1; i < _puntos.Count; i++)
            {
                canvas.DrawLine(_puntos[i - 1], _puntos[i], paint);
            }
        }

        private void Limpiar_Clicked(object sender, EventArgs e)
        {
            _puntos.Clear();
            canvasEditar.InvalidateSurface();
        }

        private async void Guardar_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                await DisplayAlert("Advertencia", "Por favor ingrese un nombre", "OK");
                return;
            }

            if (_puntos.Count < 2)
            {
                await DisplayAlert("Advertencia", "Por favor dibuje una firma", "OK");
                return;
            }

            try
            {
                string firmaBase64 = await ConvertirFirmaABase64();
                bool resultado = await _api.Editar(_persona.Id, txtNombre.Text, firmaBase64);

                if (resultado)
                {
                    await DisplayAlert("Éxito", "Datos actualizados correctamente", "OK");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo actualizar los datos", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
            }
        }

        private async Task<string> ConvertirFirmaABase64()
        {
            return await Task.Run(() =>
            {
                using var bitmap = new SKBitmap(800, 400);
                using var canvas = new SKCanvas(bitmap);

                canvas.Clear(SKColors.White);

                using var paint = new SKPaint
                {
                    Color = SKColors.Black,
                    StrokeWidth = 5,
                    IsStroke = true,
                    StrokeCap = SKStrokeCap.Round,
                    StrokeJoin = SKStrokeJoin.Round,
                    IsAntialias = true
                };

                
                float scaleX = 800f / (float)canvasEditar.Width;
                float scaleY = 400f / (float)canvasEditar.Height;

                for (int i = 1; i < _puntos.Count; i++)
                {
                    var p1 = new SKPoint(_puntos[i - 1].X * scaleX, _puntos[i - 1].Y * scaleY);
                    var p2 = new SKPoint(_puntos[i].X * scaleX, _puntos[i].Y * scaleY);
                    canvas.DrawLine(p1, p2, paint);
                }

                using var image = SKImage.FromBitmap(bitmap);
                using var data = image.Encode(SKEncodedImageFormat.Png, 90);
                return Convert.ToBase64String(data.ToArray());
            });
        }
    }
}