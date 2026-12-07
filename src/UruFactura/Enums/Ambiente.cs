namespace UruFactura;

/// <summary>
/// Ambiente de operación DGI.
/// </summary>
public enum Ambiente
{
    /// <summary>Homologación (ambiente de pruebas de la DGI).</summary>
    Homologacion,

    /// <summary>Producción: los comprobantes tienen validez fiscal.</summary>
    Produccion,
}
