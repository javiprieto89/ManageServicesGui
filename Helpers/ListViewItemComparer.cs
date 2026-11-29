// =============================================================================
// ManageServicesGui — Helpers/ListViewItemComparer.cs
//
// Responsabilidad única: comparar ítems de un ListView para ordenarlos.
//   • Se asigna a ListView.ListViewItemSorter al hacer clic en una columna.
//   • Soporta cualquier índice de columna y ambas direcciones (Asc/Desc).
//   • No conoce servicios, UI ni lógica de negocio.
// =============================================================================

using System.Collections;

namespace ManageServicesGui.Helpers
{
    /// <summary>
    /// Implementa <see cref="IComparer"/> para ordenar los ítems de un
    /// <see cref="ListView"/> por el texto de cualquiera de sus columnas,
    /// en orden ascendente o descendente sin distinguir mayúsculas/minúsculas.
    /// <para>
    /// Se asigna a <c>ListView.ListViewItemSorter</c> cada vez que el usuario
    /// hace clic en una cabecera de columna.
    /// </para>
    /// </summary>
    internal sealed class ListViewItemComparer : IComparer
    {
        private readonly int _columnIndex;
        private readonly SortOrder _order;

        /// <param name="columnIndex">Índice de columna por la que se ordena (0 = primera).</param>
        /// <param name="order">Dirección de ordenación.</param>
        internal ListViewItemComparer(int columnIndex, SortOrder order)
        {
            _columnIndex = columnIndex;
            _order       = order;
        }

        /// <inheritdoc/>
        public int Compare(object? x, object? y)
        {
            var lx = (ListViewItem)x!;
            var ly = (ListViewItem)y!;

            // La columna 0 corresponde a ListViewItem.Text; las demás a SubItems
            string sx = _columnIndex == 0 ? lx.Text : lx.SubItems[_columnIndex].Text;
            string sy = _columnIndex == 0 ? ly.Text : ly.SubItems[_columnIndex].Text;

            int result = string.Compare(sx, sy, StringComparison.OrdinalIgnoreCase);
            return _order == SortOrder.Descending ? -result : result;
        }
    }
}
