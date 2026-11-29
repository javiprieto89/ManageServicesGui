// =============================================================================
// ManageServicesGui — Helpers/BitmapHelper.cs
//
// Responsabilidad única: crear bitmaps de pequeño tamaño para la UI.
//   • Genera los círculos de color que representan el estado del servicio
//     en el ImageList del ListView (verde=corriendo, rojo=detenido, etc.).
//   • No conoce servicios ni lógica de negocio.
//   • Si en el futuro se necesitan más íconos generados en código, van aquí.
// =============================================================================

namespace ManageServicesGui.Helpers
{
    /// <summary>
    /// Utilidades para crear imágenes de pequeño tamaño usadas en controles de la UI
    /// (p. ej. íconos para el <see cref="System.Windows.Forms.ImageList"/> del ListView).
    /// </summary>
    internal static class BitmapHelper
    {
        /// <summary>
        /// Crea un bitmap de 14×14 px con un círculo de color sólido sobre fondo
        /// transparente, con suavizado de bordes (antialiasing).
        /// </summary>
        /// <param name="color">Color de relleno del círculo.</param>
        /// <returns>
        /// Un <see cref="Bitmap"/> nuevo. El llamador es responsable de liberarlo
        /// cuando el control que lo utiliza sea desechado.
        /// </returns>
        internal static Bitmap CreateCircle(Color color)
        {
            var bmp = new Bitmap(14, 14);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var brush = new SolidBrush(color);
            // Margen de 1 px en cada lado para que el círculo no quede recortado
            g.FillEllipse(brush, 1, 1, 11, 11);
            return bmp;
        }
    }
}
