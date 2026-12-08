namespace UruFactura;

/// <summary>
/// Tipo de traslado del e-Remito (181) y del e-Remito de exportación (124), y sus contingencias
/// (<c>TipoTraslado</c>). El valor es el código de la DGI.
/// </summary>
public enum IndTraslado
{
    /// <summary>Traslado por venta (1).</summary>
    Venta = 1,

    /// <summary>
    /// Traslado interno (2): entre locales o depósitos propios, en comisión, en consignación, por devolución o
    /// para una exposición.
    /// </summary>
    TrasladoInterno = 2,
}
