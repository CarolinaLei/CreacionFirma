using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using CreacionFirma.Services;

namespace CreacionFirma.Views
{
    public partial class FirmaPage : ContentPage
    {
        private readonly List<SKPoint> _puntos;
        private readonly ApiService _api;

        public FirmaPage()
        {
            InitializeComponent();
            _puntos = new List<SKPoint>();
            _api = new ApiService();
        }

        private void OnTouch(object sender, SKTouchEventArgs e)
        {
            switch (e.ActionType)
            {
                case SKTouchAction.Pressed:
                case SKTouchAction.Moved:
                    _puntos.Add(e.Location);
                    canvasFirma.InvalidateSurface();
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
            canvasFirma.InvalidateSurface();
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
                bool resultado = await _api.Guardar(txtNombre.Text, firmaBase64);

                if (resultado)
                {
                    await DisplayAlert("Éxito", "Firma guardada correctamente", "OK");
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo guardar la firma", "OK");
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

                
                float scaleX = 800f / (float)canvasFirma.Width;
                float scaleY = 400f / (float)canvasFirma.Height;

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