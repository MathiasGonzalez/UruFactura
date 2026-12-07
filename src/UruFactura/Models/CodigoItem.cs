namespace UruFactura;

/// <summary>Código de un ítem (<c>CodItem</c>), por ejemplo GTIN o código interno.</summary>
public sealed record CodigoItem
{
    /// <summary>
    /// Tipo de código (hasta 10 caracteres, p. ej. "GTIN13", "INT1"). En los tipos "GTIN8", "GTIN12", "GTIN13" y
    /// "GTIN14" se valida el largo y el dígito verificador de <see cref="Codigo"/>.
    /// </summary>
    public string Tipo { get; init; } = string.Empty;

    /// <summary>Valor del código (hasta 35 caracteres).</summary>
    public string Codigo { get; init; } = string.Empty;
}
