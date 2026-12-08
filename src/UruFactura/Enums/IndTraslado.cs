namespace UruFactura;

/// <summary>
/// Motivo del traslado del e-Remito (181) y del e-Remito de exportación (124), y sus contingencias. En el XML se
/// informa el <c>TipoTraslado</c>: <see cref="TrasladoPorVenta"/> como 1 (venta) y el resto como 2 (traslado
/// interno).
/// </summary>
public enum IndTraslado
{
    /// <summary>Traslado propio (entre depósitos/locales del mismo emisor) — 1</summary>
    TrasladoPropio = 1,

    /// <summary>Traslado en comisión — 2</summary>
    TrasladoEnComision = 2,

    /// <summary>Devolución al proveedor — 3</summary>
    Devolucion = 3,

    /// <summary>Traslado por venta — 4</summary>
    TrasladoPorVenta = 4,

    /// <summary>Traslado en consignación — 5</summary>
    TrasladoEnConsignacion = 5,

    /// <summary>Traslado por exposición / feria — 6</summary>
    TrasladoPorExposicion = 6,
}
