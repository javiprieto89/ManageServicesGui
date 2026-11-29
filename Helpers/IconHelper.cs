// =============================================================================
// ManageServicesGui — Helpers/IconHelper.cs
//
// Responsabilidad única: generar en tiempo de ejecución los iconos pequeños
// (20 × 20 px) de la barra de herramientas principal.
//
//   • Todos los métodos devuelven Bitmap nuevos; el llamador es responsable
//     de asignarlos a la propiedad Image del ToolStripButton correspondiente.
//   • No conoce la UI ni los servicios.
//   • Se dibuja con Graphics + GraphicsPath para bordes antialiased a 20 × 20.
//   • No usa archivos .resx ni recursos embebidos.
// =============================================================================

using System.Drawing.Drawing2D;

namespace ManageServicesGui.Helpers
{
    /// <summary>
    /// Fábrica de iconos para los controles de la interfaz.
    /// Todos los bitmaps son 20 × 20 píxeles, fondo transparente.
    /// </summary>
    internal static class IconHelper
    {
        private const int S = 20; // tamaño del lienzo

        // ── Helpers internos ──────────────────────────────────────────────────

        /// <summary>Crea un bitmap 20×20 con fondo transparente y gráficos antialiased.</summary>
        private static (Bitmap bmp, Graphics g) CreateCanvas()
        {
            var bmp = new Bitmap(S, S);
            var g   = Graphics.FromImage(bmp);
            g.SmoothingMode    = SmoothingMode.AntiAlias;
            g.PixelOffsetMode  = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);
            return (bmp, g);
        }

        // ── Iconos públicos ───────────────────────────────────────────────────

        /// <summary>
        /// Ícono de Actualizar: dos flechas curvas formando un círculo (↺↻).
        /// Color azul acero.
        /// </summary>
        internal static Bitmap CreateRefreshIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var pen = new Pen(Color.SteelBlue, 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.ArrowAnchor };

            // Arco superior (↻)
            g.DrawArc(pen, 3, 3, 14, 14, 200f, 250f);
            // Arco inferior (↺)
            g.DrawArc(pen, 3, 3, 14, 14, 20f, 250f);

            // Punta de flecha arco superior
            using var arrowPen = new Pen(Color.SteelBlue, 2f);
            g.DrawLine(arrowPen, 4f, 7f, 2f, 4f);
            g.DrawLine(arrowPen, 4f, 7f, 7f, 5f);

            // Punta de flecha arco inferior
            g.DrawLine(arrowPen, 16f, 13f, 18f, 16f);
            g.DrawLine(arrowPen, 16f, 13f, 13f, 15f);

            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Iniciar: triángulo sólido apuntando a la derecha (▶).
        /// Color verde.
        /// </summary>
        internal static Bitmap CreateStartIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var brush = new SolidBrush(Color.ForestGreen);

            PointF[] triangle = [new(5f, 3f), new(17f, 10f), new(5f, 17f)];
            g.FillPolygon(brush, triangle);

            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Detener: cuadrado sólido (■).
        /// Color rojo.
        /// </summary>
        internal static Bitmap CreateStopIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var brush = new SolidBrush(Color.Crimson);
            g.FillRectangle(brush, 4, 4, 12, 12);
            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Reiniciar: flecha circular con triángulo pequeño (↺+▶).
        /// Color naranja oscuro.
        /// </summary>
        internal static Bitmap CreateRestartIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var pen = new Pen(Color.DarkOrange, 2.5f);

            // Arco casi completo
            g.DrawArc(pen, 3, 3, 14, 14, 120f, 280f);

            // Punta de flecha al final del arco
            using var brush = new SolidBrush(Color.DarkOrange);
            PointF[] arrow = [new(4f, 4f), new(9f, 2f), new(7f, 7f)];
            g.FillPolygon(brush, arrow);

            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Eliminar: círculo con una X dentro.
        /// Color rojo oscuro.
        /// </summary>
        internal static Bitmap CreateDeleteIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var pen    = new Pen(Color.DarkRed, 2f);
            using var penX   = new Pen(Color.DarkRed, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            g.DrawEllipse(pen, 2, 2, 16, 16);
            g.DrawLine(penX, 6f, 6f, 14f, 14f);
            g.DrawLine(penX, 14f, 6f, 6f, 14f);

            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Elevar / Administrador: escudo estilo UAC.
        /// Mitad izquierda azul, mitad derecha dorada.
        /// </summary>
        internal static Bitmap CreateAdminShieldIcon()
        {
            var (bmp, g) = CreateCanvas();

            // Contorno del escudo
            var shieldPath = new GraphicsPath();
            shieldPath.AddLines(new PointF[]
            {
                new(10f, 2f), new(17f, 5f), new(17f, 11f),
                new(10f, 18f), new(3f, 11f), new(3f, 5f), new(10f, 2f)
            });
            shieldPath.CloseFigure();

            // Mitad izquierda (azul UAC)
            var leftClip = new Region(new Rectangle(0, 0, 10, 20));
            g.Clip = leftClip;
            g.FillPath(new SolidBrush(Color.RoyalBlue), shieldPath);

            // Mitad derecha (dorado)
            var rightClip = new Region(new Rectangle(10, 0, 10, 20));
            g.Clip = rightClip;
            g.FillPath(new SolidBrush(Color.Gold), shieldPath);

            // Borde completo
            g.ResetClip();
            g.DrawPath(new Pen(Color.FromArgb(180, 50, 50, 120), 1f), shieldPath);

            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Acerca de: círculo con letra "i" en blanco.
        /// Color azul acero.
        /// </summary>
        internal static Bitmap CreateAboutIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var brush = new SolidBrush(Color.SteelBlue);
            g.FillEllipse(brush, 1, 1, 18, 18);

            using var sf  = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var fnt = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Pixel);
            g.DrawString("i", fnt, Brushes.White, new RectangleF(0, 1, 20, 20), sf);

            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Ayuda: círculo con signo "?" en blanco.
        /// Color gris azulado.
        /// </summary>
        internal static Bitmap CreateHelpIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var brush = new SolidBrush(Color.SlateGray);
            g.FillEllipse(brush, 1, 1, 18, 18);

            using var sf  = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var fnt = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Pixel);
            g.DrawString("?", fnt, Brushes.White, new RectangleF(0, 0, 20, 20), sf);

            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Pausar: dos barras verticales (⏸).
        /// Color naranja.
        /// </summary>
        internal static Bitmap CreatePauseIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var brush = new SolidBrush(Color.DarkOrange);
            g.FillRectangle(brush, 4, 3, 4, 14);
            g.FillRectangle(brush, 12, 3, 4, 14);
            g.Dispose();
            return bmp;
        }

        /// <summary>
        /// Ícono de Reanudar: triángulo doble (⏭ simplificado).
        /// Color verde.
        /// </summary>
        internal static Bitmap CreateResumeIcon()
        {
            var (bmp, g) = CreateCanvas();
            using var brush = new SolidBrush(Color.ForestGreen);
            PointF[] t1 = [new(3f, 3f), new(11f, 10f), new(3f, 17f)];
            PointF[] t2 = [new(10f, 3f), new(18f, 10f), new(10f, 17f)];
            g.FillPolygon(brush, t1);
            g.FillPolygon(brush, t2);
            g.Dispose();
            return bmp;
        }
    }
}
