using System;
using System.Drawing;
using System.Drawing.Printing;

namespace Parking.Client
{
    public class TicketPrinter
    {
        private readonly string _texto;
        private int _lineIndex = 0;
        private readonly string[] _lineas;

        public TicketPrinter(string texto)
        {
            _texto = texto.Replace("\r\n", "\n");
            _lineas = _texto.Split('\n');
        }

        public void Imprimir(string? nombreImpresora = null, int anchoMm = 58)
        {
            var doc = new PrintDocument();

            // Selección de impresora (si no se pasa, usa la predeterminada)
            if (!string.IsNullOrWhiteSpace(nombreImpresora))
                doc.PrinterSettings.PrinterName = nombreImpresora;

            int width = anchoMm >= 80 ? 315 : 280;
            doc.DefaultPageSettings.PaperSize = new PaperSize($"Ticket{anchoMm}", width, 1000);
            doc.DefaultPageSettings.Margins = new Margins(5, 5, 5, 5);

            doc.PrintPage += PrintPage;
            doc.Print();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            using var font = new Font("Consolas", 9);
            float y = e.MarginBounds.Top;
            if (e.Graphics == null)
                return;
     
            float lineHeight = font.GetHeight(e.Graphics);

            while (_lineIndex < _lineas.Length)
            {
                e.Graphics.DrawString(
                    _lineas[_lineIndex],
                    font,
                    Brushes.Black,
                    e.MarginBounds.Left,
                    y
                );

                y += lineHeight;
                _lineIndex++;

                if (y + lineHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
            _lineIndex = 0;
        }
    }
}
